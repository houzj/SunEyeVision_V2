using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using SunEyeVision.SourceCommon.PlatformSDKCS;

namespace SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

/// <summary>
/// 进程内托管平台内核：承接原厂 <c>iMVS-6000PlatformSDK.dll</c> 的导出面。
/// </summary>
/// <remarks>
/// 原厂内核是客户端薄壳：校验参数后拼命令串发给服务端 <c>PlatformManager.dll</c>。
/// 本类在进程内保存句柄与模块数据，导出函数签名与原厂一致，调用方零改动。
/// 本文件内的函数均按反编译证据实现；其余导出见 <c>PlatformKernel.Stubs.cs</c>，调用即抛
/// <see cref="KernelNotSupportedException"/>。证据表见 <c>docs/collaboration/CURRENT_TASK.md</c> 的"内核重写 K1 设计"。
/// </remarks>
public static partial class PlatformKernel
{
	/// <summary>原厂内核成功返回码。</summary>
	private const int IMVS_OK = 0;

	private sealed class HandleEntry
	{
		public delegateOutputCallBack OutputCallBack;

		public IntPtr OutputUser;
	}

	private sealed class KernelModule
	{
		public readonly Dictionary<string, string> StringParams = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		public readonly Dictionary<string, byte[]> BinaryParams = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

		public string DisplayName = string.Empty;

		public ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST InputIoInfo;

		public ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST OutputIoInfo;

		public Func<string, byte[], int> BinaryParamHandler;

		public Func<string, string, int> StringParamHandler;
	}

	private static readonly object Sync = new object();

	private static readonly Dictionary<long, HandleEntry> Handles = new Dictionary<long, HandleEntry>();

	private static readonly Dictionary<uint, KernelModule> Modules = new Dictionary<uint, KernelModule>();

	private static readonly Dictionary<uint, IntPtr> ErrorMessageBuffers = new Dictionary<uint, IntPtr>();

	private static long nextHandleValue = 0x10000L;

	/// <summary>
	/// 登记一个模块，使其可以读写参数。重复登记同一 ID 直接报错。
	/// </summary>
	/// <param name="moduleId">模块 ID。</param>
	/// <param name="binaryParamHandler">
	/// 可选的二进制参数处理器：模块收到 <c>IMVS_SetBinaryData</c> 时先交给它，返回 0 表示已处理。
	/// 对应原厂模块插件（如 <c>GlobalVariableModule.dll</c>）对导入/导出命令的处理。
	/// </param>
	/// <param name="stringParamHandler">
	/// 可选的字符串参数处理器：模块收到 <c>IMVS_SetParamValue</c> 时先交给它，返回 0 表示已处理。
	/// 处理器为 null 时按通用参数表保存。
	/// </param>
	public static void RegisterModule(uint moduleId, Func<string, byte[], int> binaryParamHandler = null, Func<string, string, int> stringParamHandler = null)
	{
		lock (Sync)
		{
			if (Modules.ContainsKey(moduleId))
			{
				throw new InvalidOperationException($"模块 {moduleId} 已在托管内核登记，不能重复登记。");
			}
			Modules[moduleId] = new KernelModule { BinaryParamHandler = binaryParamHandler, StringParamHandler = stringParamHandler };
		}
	}

	/// <summary>注销模块并丢弃其参数、显示名与端口信息。</summary>
	public static void UnregisterModule(uint moduleId)
	{
		lock (Sync)
		{
			if (!Modules.Remove(moduleId))
			{
				throw new InvalidOperationException($"模块 {moduleId} 未在托管内核登记，无法注销。");
			}
		}
	}

	/// <summary>模块是否已登记。</summary>
	public static bool IsModuleRegistered(uint moduleId)
	{
		lock (Sync)
		{
			return Modules.ContainsKey(moduleId);
		}
	}

	/// <summary>
	/// 模块插件写自己的字符串参数（对应原厂服务端内模块插件直接更新参数表，不经命令串）。
	/// </summary>
	public static void SetModuleStringParam(uint moduleId, string name, string value)
	{
		if (!TryGetModule(moduleId, out KernelModule module))
		{
			throw new InvalidOperationException($"模块 {moduleId} 未在托管内核登记，不能写参数 \"{name}\"。");
		}
		lock (Sync)
		{
			module.StringParams[name] = value;
		}
	}

	/// <summary>模块插件写自己的二进制参数；失败抛异常而不是返回错误码。</summary>
	public static void SetModuleBinaryParam(uint moduleId, string name, byte[] value)
	{
		if (!TryGetModule(moduleId, out KernelModule module))
		{
			throw new InvalidOperationException($"模块 {moduleId} 未在托管内核登记，不能写二进制参数 \"{name}\"。");
		}
		lock (Sync)
		{
			module.BinaryParams[name] = value == null ? Array.Empty<byte>() : (byte[])value.Clone();
		}
	}

	/// <summary>清空全部句柄、模块与错误消息缓冲（方案关闭、进程退出时调用）。</summary>
	public static void Reset()
	{
		lock (Sync)
		{
			Handles.Clear();
			Modules.Clear();
			foreach (KeyValuePair<uint, IntPtr> pair in ErrorMessageBuffers)
			{
				Marshal.FreeHGlobal(pair.Value);
			}
			ErrorMessageBuffers.Clear();
		}
	}

	private static bool HandleExists(IntPtr handle)
	{
		if (handle == IntPtr.Zero)
		{
			return false;
		}
		lock (Sync)
		{
			return Handles.ContainsKey(handle.ToInt64());
		}
	}

	private static bool TryGetModule(uint moduleId, out KernelModule module)
	{
		if (moduleId >= 0x80000000u)
		{
			module = null;
			return false;
		}
		return Modules.TryGetValue(moduleId, out module);
	}

	private static string ReadFixedString(byte[] bytes)
	{
		if (bytes == null)
		{
			return string.Empty;
		}
		int end = Array.IndexOf(bytes, (byte)0);
		int length = end < 0 ? bytes.Length : end;
		return Encoding.UTF8.GetString(bytes, 0, length);
	}

	// ---- 句柄生命周期（IMVS_CreateHandle @180645480 / IMVS_DestroyHandle @180645600）----

	/// <summary>
	/// 创建平台句柄。进程内内核无服务端可连，直接登记一个新句柄。
	/// </summary>
	public static int IMVS_PF_CreateHandle(ref IntPtr handle, string strServerPath)
	{
		if (!string.IsNullOrEmpty(strServerPath))
		{
			throw KernelNotSupportedException.Because(nameof(IMVS_PF_CreateHandle), "进程内托管内核不启动外部服务端，不支持指定服务端路径。");
		}
		handle = new IntPtr(CreateHandleEntry());
		return IMVS_OK;
	}

	/// <summary>
	/// 按地址连接服务端创建句柄。进程内内核没有网络服务端，该入口显式不支持。
	/// </summary>
	public static int IMVS_CreateHandle(ref IntPtr handle, ref ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO pstPlatformBasicInfo)
	{
		throw KernelNotSupportedException.Because(nameof(IMVS_CreateHandle), "进程内托管内核没有网络服务端，不支持按地址连接。");
	}

	/// <summary>销毁句柄，从注册表移除并丢弃其回调。</summary>
	public static int IMVS_DestroyHandle(IntPtr handle, uint nTakeoverType)
	{
		lock (Sync)
		{
			if (!HandleExists(handle))
			{
				return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
			}
			Handles.Remove(handle.ToInt64());
		}
		return IMVS_OK;
	}

	/// <summary>销毁句柄（PF 入口），与 <see cref="IMVS_DestroyHandle"/> 同义。</summary>
	public static int IMVS_PF_DestroyHandle(IntPtr handle)
	{
		return IMVS_DestroyHandle(handle, 0u);
	}

	/// <summary>登记输出平台信息回调；进程内内核不主动上报，只保存登记。</summary>
	public static int IMVS_RegisterOutputPlatformInfoCallBack(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr user)
	{
		lock (Sync)
		{
			if (!Handles.TryGetValue(handle.ToInt64(), out HandleEntry entry))
			{
				return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
			}
			entry.OutputCallBack = pOutputCallBack;
			entry.OutputUser = user;
		}
		return IMVS_OK;
	}

	// ---- 错误消息（IMVS_PF_GetErrorMsg @180641080）----

	/// <summary>
	/// 返回错误码文本的 ANSI 指针。原厂返回静态串指针、调用方不释放；这里按码缓存，生命周期同进程。
	/// </summary>
	public static IntPtr IMVS_PF_GetErrorMsg(uint nErrorCode)
	{
		lock (Sync)
		{
			if (ErrorMessageBuffers.TryGetValue(nErrorCode, out IntPtr cached))
			{
				return cached;
			}
			string text = ErrorMessages.TryGetValue(nErrorCode, out string known)
				? known
				: $"{unchecked((int)nErrorCode)}:No such error!";
			byte[] bytes = Encoding.ASCII.GetBytes(text + "\0");
			IntPtr buffer = Marshal.AllocHGlobal(bytes.Length);
			Marshal.Copy(bytes, 0, buffer, bytes.Length);
			ErrorMessageBuffers[nErrorCode] = buffer;
			return buffer;
		}
	}

	// ---- 参数读写（SM_SetParamValue @180667770 / SM_GetParamValue @1806679c0）----

	/// <summary>设置模块字符串参数。</summary>
	public static int IMVS_SetParamValue(IntPtr handle, uint nModuleID, string strName, string strValue)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (strName == null || strValue == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		lock (Sync)
		{
			if (module.StringParamHandler != null)
			{
				return module.StringParamHandler(strName, strValue);
			}
			// 原厂经 1024 字节命令串转发、超长被截断；进程内直接保存完整值，不丢数据。
			module.StringParams[strName] = strValue;
		}
		return IMVS_OK;
	}

	/// <summary>读取模块字符串参数到调用方缓冲（UTF-8，带结束符）。</summary>
	public static int IMVS_GetParamValue(IntPtr handle, uint nModuleID, string strName, uint nStrValueSize, IntPtr strValue)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (strName == null || strValue == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (nStrValueSize == 0)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM_BUF_LEN;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		lock (Sync)
		{
			if (!module.StringParams.TryGetValue(strName, out string value))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			if (bytes.Length >= nStrValueSize)
			{
				return ImvsSdkDefine.IMVS_EC_PARAM_BUF_LEN;
			}
			Marshal.Copy(bytes, 0, strValue, bytes.Length);
			Marshal.WriteByte(strValue, bytes.Length, 0);
		}
		return IMVS_OK;
	}

	// ---- 二进制参数（SM_SetBinaryData @18066f150 / SM_GetBinaryData @18066f6b0）----

	/// <summary>查询二进制参数长度。</summary>
	public static int IMVS_GetBinaryLength(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO strValue, uint nRecvWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (nModuleID >= 0x80000000u)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		string name = ReadFixedString(strValue.strName);
		lock (Sync)
		{
			if (!module.BinaryParams.TryGetValue(name, out byte[] stored))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
			}
			strValue.nBinaryLength = (uint)stored.Length;
		}
		return IMVS_OK;
	}

	/// <summary>读取二进制参数到调用方缓冲。</summary>
	public static int IMVS_GetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		string name = ReadFixedString(strValue.strName);
		lock (Sync)
		{
			if (!module.BinaryParams.TryGetValue(name, out byte[] stored))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
			}
			if (strValue.pBinaryData == IntPtr.Zero || stored.Length > strValue.nBinaryDataMallocSize)
			{
				return ImvsSdkDefine.IMVS_EC_PARAM_BUF_LEN;
			}
			Marshal.Copy(stored, 0, strValue.pBinaryData, stored.Length);
			strValue.nBinaryLength = (uint)stored.Length;
		}
		return IMVS_OK;
	}

	/// <summary>写入二进制参数；模块登记了处理器时先交给处理器。</summary>
	public static int IMVS_SetBinaryData(IntPtr handle, uint nModuleID, ref ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO strValue, uint nRecvWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (nModuleID >= 0x80000000u)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		string name = ReadFixedString(strValue.strName);
		byte[] payload = new byte[strValue.nBinaryLenth];
		if (payload.Length > 0)
		{
			Marshal.Copy(strValue.pBinaryData, payload, 0, payload.Length);
		}
		lock (Sync)
		{
			if (module.BinaryParamHandler != null)
			{
				return module.BinaryParamHandler(name, payload);
			}
			module.BinaryParams[name] = payload;
		}
		return IMVS_OK;
	}

	// ---- 模块属性 ----

	/// <summary>设置模块显示名。</summary>
	public static int IMVS_SetModuDisplayName(IntPtr handle, uint nModuleID, string strDisplayName)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		lock (Sync)
		{
			module.DisplayName = strDisplayName;
		}
		return IMVS_OK;
	}

	/// <summary>取模块输入端口信息；未提交过时返回 0 且指针为空（与原厂模型层的空指针分支一致）。</summary>
	public static int IMVS_GetModuInputIOInfo(IntPtr handle, uint nModuId, ref IntPtr pstModuIOInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (!TryGetModule(nModuId, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		lock (Sync)
		{
			if (module.InputIoInfo != null)
			{
				pstModuIOInfo = MarshalStructure(module.InputIoInfo);
			}
		}
		return IMVS_OK;
	}

	/// <summary>取模块输出端口信息；未提交过时返回 0 且指针为空。</summary>
	public static int IMVS_GetModuOutputIOInfo(IntPtr handle, uint nModuId, uint nDataType, ref IntPtr pstModuIOInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (!TryGetModule(nModuId, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		lock (Sync)
		{
			if (module.OutputIoInfo != null)
			{
				pstModuIOInfo = MarshalStructure(module.OutputIoInfo);
			}
		}
		return IMVS_OK;
	}

	/// <summary>提交模块输入端口信息。</summary>
	public static int IMVS_SetModuInputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo)
	{
		return StoreIoInfo(handle, nObjectId, pstModuInfo, isInput: true);
	}

	/// <summary>提交模块输出端口信息。</summary>
	public static int IMVS_SetModuOutputIOInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo)
	{
		return StoreIoInfo(handle, nObjectId, pstModuInfo, isInput: false);
	}

	// ---- 进程列表 ----

	/// <summary>
	/// 取全部进程。进程内内核没有内核级进程；按原厂无进程时的返回码告知，
	/// 原厂模型层（<c>SolutionManager.GetAllProcessList</c>）对该码容错为空表。
	/// </summary>
	public static int IMVS_GetAllProcessList(IntPtr handle, IntPtr pstProcessInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstProcessInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
	}

	private static long CreateHandleEntry()
	{
		lock (Sync)
		{
			long value = nextHandleValue++;
			Handles[value] = new HandleEntry();
			return value;
		}
	}

	private static IntPtr MarshalStructure(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST info)
	{
		// 调用方（原厂模型层）用 Marshal.FreeHGlobal 释放，所以这里必须用 AllocHGlobal
		IntPtr buffer = Marshal.AllocHGlobal(Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST>());
		Marshal.StructureToPtr(info, buffer, false);
		return buffer;
	}

	private static int StoreIoInfo(IntPtr handle, uint nObjectId, IntPtr pstModuInfo, bool isInput)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pstModuInfo == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_NULL_PTR;
		}
		if (!TryGetModule(nObjectId, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST info = Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST>(pstModuInfo);
		lock (Sync)
		{
			if (isInput)
			{
				module.InputIoInfo = info;
			}
			else
			{
				module.OutputIoInfo = info;
			}
		}
		return IMVS_OK;
	}
}
