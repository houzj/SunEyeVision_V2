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

		public Func<int> SelfExecuteHandler;

		public string ModuleDllName = string.Empty;

		public uint ParentNodeId;

		/// <summary>所属流程 ID（原厂 <c>IMVS_MODULE_INFO.nProcessID</c>）。</summary>
		public uint ProcessId;

		/// <summary>模块启用状态（原厂 <c>IMVS_EnableModule</c>/<c>IMVS_GetModuleState</c>，新建默认启用）。</summary>
		public bool Enabled = true;

		/// <summary>上游模块 ID（连接图的反向边，供流程执行拓扑排序）。</summary>
		public readonly List<uint> PredecessorIds = new List<uint>();

		/// <summary>输入端口值（按端口名归一化后保存；图像为像素字节，宽高格式为 int 字节）。</summary>
		public readonly Dictionary<string, byte[]> InputValues = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

		/// <summary>图像源模块登记的图像路径列表（<c>IMVS_SetParamValueForImageSource</c> 命令的副作用）。</summary>
		public readonly List<string> ImageSourcePaths = new List<string>();

		/// <summary>图像源当前选中的图像路径（未选中时为空）。</summary>
		public string SelectedImagePath = string.Empty;

		/// <summary>Group 模块的输入输出声明（<c>ModuleManager.SetGroupIO</c> → <c>IMVS_SetGroupIO</c>）。</summary>
		public ImvsSdkDefine.IMVS_GROUP_IO_INFO_LIST GroupIo;

		/// <summary>是否已上报 Group IO。</summary>
		public bool HasGroupIo;

		/// <summary>容器与关联模块的绑定（<c>IMVS_AddContainerRelateModule</c>/<c>IMVS_GetContainerRelateModuleInfo</c>）。</summary>
		public ImvsSdkDefine.IMVS_CONTAINER_RELATE_MODULE_INFO ContainerRelate;

		/// <summary>是否已设置容器关联。</summary>
		public bool HasContainerRelate;

		public string ModuleGuid = string.Empty;

		public int ExecuteCount;

		public readonly List<KernelModuleResult> Results = new List<KernelModuleResult>();

		public byte[] PendingResultPayload;

		public int PendingResultCount;
	}

	/// <summary>一代执行结果（原厂由服务端保存，进程内内核按执行顺序保留）。</summary>
	private sealed class KernelModuleResult
	{
		public uint Status;

		public uint ErrorCode;

		public uint CycleId;

		public uint ExecuteCount;

		public uint IsSelfExecute;

		public float ModuleTime;

		public float AlgorithmTime;

		public byte[] Payload;

		public int ResultCount;
	}

	private static readonly object Sync = new object();

	private static readonly Dictionary<long, HandleEntry> Handles = new Dictionary<long, HandleEntry>();

	private static readonly Dictionary<uint, KernelModule> Modules = new Dictionary<uint, KernelModule>();

	private static readonly Dictionary<uint, IntPtr> ErrorMessageBuffers = new Dictionary<uint, IntPtr>();

	/// <summary>
	/// 原厂 <see cref="ImvsSdkDefine.IMVS_UIPARAM_INFO_EX"/> 的值数组指针字段是私有的，
	/// 由内核在组装 <c>IMVS_FuzzyQueryUIParamValue</c> 结果时写入。
	/// </summary>
	private static readonly System.Reflection.FieldInfo ParamValuePtrField =
		typeof(ImvsSdkDefine.IMVS_UIPARAM_INFO_EX).GetField("pastParamValPtr", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
		?? throw new InvalidOperationException("原厂结构 IMVS_UIPARAM_INFO_EX 缺少 pastParamValPtr 字段，无法组装 UI 参数查询结果。");

	private static long nextHandleValue = 0x10000L;

	private static uint nextNodeId = 1000u;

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
	/// <param name="selfExecuteHandler">
	/// 可选的“运行一次”处理器：内核收到 <c>IMVS_SelfExecuteOneModule</c> 时调用它，返回原厂错误码（0 成功）。
	/// 对应原厂由模块插件/服务端执行的算法。
	/// </param>
	public static void RegisterModule(uint moduleId, Func<string, byte[], int> binaryParamHandler = null, Func<string, string, int> stringParamHandler = null, Func<int> selfExecuteHandler = null)
	{
		lock (Sync)
		{
			if (Modules.TryGetValue(moduleId, out KernelModule existing))
			{
				// 模块条目可能已由 IMVS_AddOneModule 建立；此时只补充执行体/参数处理器，
				// 对应原厂“模块实现随 DLL 加载后接管已创建的模块条目”。
				if (selfExecuteHandler != null)
				{
					if (existing.SelfExecuteHandler != null)
					{
						throw new InvalidOperationException($"模块 {moduleId} 已绑定执行体，不能重复绑定。");
					}
					existing.SelfExecuteHandler = selfExecuteHandler;
				}
				if (binaryParamHandler != null)
				{
					existing.BinaryParamHandler = existing.BinaryParamHandler == null
						? binaryParamHandler
						: throw new InvalidOperationException($"模块 {moduleId} 已绑定二进制参数处理器，不能重复绑定。");
				}
				if (stringParamHandler != null)
				{
					existing.StringParamHandler = existing.StringParamHandler == null
						? stringParamHandler
						: throw new InvalidOperationException($"模块 {moduleId} 已绑定字符串参数处理器，不能重复绑定。");
				}
				return;
			}
			Modules[moduleId] = new KernelModule { BinaryParamHandler = binaryParamHandler, StringParamHandler = stringParamHandler, SelfExecuteHandler = selfExecuteHandler };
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
		DetachModuleFromProcess(moduleId);
	}

	/// <summary>
	/// 关闭并注销一个模块（原厂 <c>IMVS_CloseOneModule</c>，<c>ModuleManager.cs:171-179</c>）。
	/// 模块不存在时返回 <c>IMVS_EC_MODULE_NOT_FOUND</c>。
	/// </summary>
	public static int IMVS_CloseOneModule(IntPtr handle, uint nModuleId)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		lock (Sync)
		{
			if (!Modules.Remove(nModuleId))
			{
				return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
			}
		}
		DetachModuleFromProcess(nModuleId);
		return IMVS_OK;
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

	/// <summary>
	/// 读取模块字符串参数（供托管模块执行体读原厂参数名对应的值；
	/// 对应原厂执行体在服务端读参数表的动作）。
	/// </summary>
	public static bool TryGetModuleStringParam(uint moduleId, string name, out string value)
	{
		value = null;
		if (name == null || !TryGetModule(moduleId, out KernelModule module))
		{
			return false;
		}
		lock (Sync)
		{
			return module.StringParams.TryGetValue(name, out value);
		}
	}

	/// <summary>模块插件写自己的二进制参数；失败抛异常而不是返回错误码。</summary>
	public static void SetModuleBinaryParam(uint moduleId, string name, byte[] value)
	{		if (!TryGetModule(moduleId, out KernelModule module))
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

	/// <summary>
	/// 设置模块启用状态（原厂 <c>ModuleManager.EnableModule</c>，<c>ModuleManager.cs:364-372</c>）。
	/// <paramref name="nEnableFlag"/> 非 0 为启用、0 为禁用。
	/// </summary>
	public static int IMVS_EnableModule(IntPtr handle, uint nModuleID, uint nEnableFlag = 0u)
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
			module.Enabled = nEnableFlag != 0u;
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 取模块启用状态（原厂 <c>ModuleManager.GetModuleState</c>，<c>ModuleManager.cs:374-382</c>）。
	/// 客户端把 0 视为“模块不可执行”并抛 <c>IMVS_EC_NOT_SUPPORT</c>
	/// （<c>ModuleManager.SyncSelfRun:312-316</c>），因此这里回填 1=启用、0=禁用。
	/// </summary>
	public static int IMVS_GetModuleState(IntPtr handle, uint nModuleID, ref uint nModuleState)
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
			nModuleState = module.Enabled ? 1u : 0u;
		}
		return IMVS_OK;
	}

	// ---- 模块创建（IMVS_AddOneModule / IMVS_AddOneModuleWithProcId）----

	/// <summary>
	/// 创建一个模块节点。原厂按 <c>strModuleDllName</c> 加载模块实现并分配节点号；
	/// 进程内内核分配节点号、建立参数表条目并回填 <see cref="ImvsSdkDefine.IMVS_MODULE_INFO"/>。
	/// 模块名取 DLL 文件名（去扩展名）、流程 ID 取父节点 ID，属推断项，待原厂实机校准。
	/// </summary>
	public static int IMVS_AddOneModule(IntPtr handle, ref ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO pstSyncAddModuInput, ref ImvsSdkDefine.IMVS_MODULE_INFO pstModuleInfo)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		string dllName = ReadFixedString(pstSyncAddModuInput.strModuleDllName);
		if (string.IsNullOrEmpty(dllName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		string displayName = ReadFixedString(pstSyncAddModuInput.strDisplayName);
		string moduleName = System.IO.Path.GetFileNameWithoutExtension(dllName);
		string guid = Guid.NewGuid().ToString("D");
		uint nodeId;
		uint processId;
		lock (Sync)
		{
			nodeId = nextNodeId++;
			if (!Modules.TryGetValue(nodeId, out KernelModule created))
			{
				created = new KernelModule();
				Modules[nodeId] = created;
			}
			created.ModuleDllName = dllName;
			created.DisplayName = displayName;
			created.ParentNodeId = pstSyncAddModuInput.nParentNodeID;
			created.ModuleGuid = guid;
			// 原厂 CreateToModuleSet 传 nParentNodeType：1=流程、20=Group（VmModule.cs:1679/1684）。
			// 流程下模块的流程 ID 即父节点 ID；Group 下模块继承 Group 的流程 ID。
			processId = 0u;
			if (pstSyncAddModuInput.nParentNodeType == 1u && Processes.ContainsKey(pstSyncAddModuInput.nParentNodeID))
			{
				processId = pstSyncAddModuInput.nParentNodeID;
			}
			else if (pstSyncAddModuInput.nParentNodeType == 20u && Modules.TryGetValue(pstSyncAddModuInput.nParentNodeID, out KernelModule groupModule))
			{
				processId = groupModule.ProcessId;
			}
			created.ProcessId = processId;
		}
		if (processId != 0u)
		{
			AttachModuleToProcess(processId, nodeId);
		}
		pstModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO
		{
			nNodeID = nodeId,
			strDisplayName = StringUtil.UTF8GetFixLenBytes(displayName, 256),
			strModuleName = StringUtil.UTF8GetFixLenBytes(moduleName, 64),
			nProcessID = processId,
			strModuleGUID = StringUtil.UTF8GetFixLenBytes(guid, 256),
			nReserved = new uint[4]
		};
		return IMVS_OK;
	}

	/// <summary>按“模块 DLL 名 + 流程 ID”创建模块，语义同 <see cref="IMVS_AddOneModule"/>。</summary>
	public static int IMVS_AddOneModuleWithProcId(IntPtr handle, string strModuleName, uint nProcessID)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrEmpty(strModuleName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input = new ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO
		{
			nParentNodeID = nProcessID,
			strModuleDllName = StringUtil.UTF8GetFixLenBytes(strModuleName, 64),
			strDisplayName = StringUtil.UTF8GetFixLenBytes(strModuleName, 256),
			nReserved = new uint[4]
		};
		ImvsSdkDefine.IMVS_MODULE_INFO info = default;
		return IMVS_AddOneModule(handle, ref input, ref info);
	}

	// ---- UI 参数（IMVS_CheckUIParamExist）----

	/// <summary>
	/// 查询模块是否存在某个 UI 参数（原厂 <c>VmModule.UserData</c>，如 <c>GUID</c>）。
	/// 进程内内核把 UI 参数落在模块的字符串/二进制参数表里；存在返回 0。
	/// </summary>
	public static int IMVS_CheckUIParamExist(IntPtr handle, uint nObjectID, string strParamName)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrEmpty(strParamName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nObjectID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		lock (Sync)
		{
			if (module.StringParams.ContainsKey(strParamName) || module.BinaryParams.ContainsKey(strParamName))
			{
				return IMVS_OK;
			}
		}
		return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
	}

	// ---- UI 参数读写（IMVS_GetUIParamValueByKey / IMVS_SetUIParamValue）----

	/// <summary>
	/// 读取 UI 参数（原厂 <c>VmModule.UserData</c>）。客户端拿到指针后按
	/// <c>IMVS_ReleaseDynamicMemory(RELEASE_MEMORY_BASE_ARRAY)</c> 释放；参数不存在返回
	/// <c>IMVS_EC_PARAM</c>，客户端据此得到 null。
	/// </summary>
	public static int IMVS_GetUIParamValueByKey(IntPtr handle, uint nObjectID, string strParamName, ref IntPtr pData, ref uint nDataLen, uint nRecvWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrEmpty(strParamName))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nObjectID, out KernelModule module))
		{
			// 客户端只把 IMVS_EC_PARAM 当作“没有该参数”，其它码会抛 VmException。
			// 界面在方案重载期间可能短暂持有已注销模块的引用，这里按“参数不存在”返回，避免抛异常。
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		byte[] payload;
		lock (Sync)
		{
			if (module.BinaryParams.TryGetValue(strParamName, out byte[] stored))
			{
				payload = stored;
			}
			else if (module.StringParams.TryGetValue(strParamName, out string text))
			{
				payload = Encoding.UTF8.GetBytes(text);
			}
			else
			{
				return ImvsSdkDefine.IMVS_EC_PARAM;
			}
		}
		IntPtr buffer = Marshal.AllocHGlobal(Math.Max(payload.Length, 1));
		if (payload.Length > 0)
		{
			Marshal.Copy(payload, 0, buffer, payload.Length);
		}
		pData = buffer;
		nDataLen = (uint)payload.Length;
		return IMVS_OK;
	}

	/// <summary>写入 UI 参数（原厂 <c>VmModule.UserData</c>），落在模块二进制参数表。</summary>
	public static int IMVS_SetUIParamValue(IntPtr handle, uint nObjectID, string strParamName, IntPtr pData, uint nDataLen, uint nRecvWaitTime)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrEmpty(strParamName) || (pData == IntPtr.Zero && nDataLen > 0))
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nObjectID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		byte[] payload = new byte[nDataLen];
		if (nDataLen > 0)
		{
			Marshal.Copy(pData, payload, 0, (int)nDataLen);
		}
		lock (Sync)
		{
			module.BinaryParams[strParamName] = payload;
		}
		return IMVS_OK;
	}

	/// <summary>
	/// 按参数名模糊/精确查询多个模块的 UI 参数（原厂 <c>ModuleManager.FuzzyQueryUIParamValue</c>，
	/// <c>ModuleManager.cs:1722-1750</c>）。客户端用它读回连线
	/// （<c>VmModuleSet.LoadConnections:494,519</c> 查 <c>SourceIndex</c>/<c>TargetIndex</c>）
	/// 与节点位置（`:536` 精确查 <c>Position</c>）。
	/// </summary>
	/// <remarks>
	/// 返回块布局：<see cref="ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX"/> 头（含
	/// <c>astUiParamInfo</c> 内联数组）+ 各模块的 <see cref="ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX"/> 数组
	/// + 各值数据；客户端只释放块首指针。没有匹配时返回 <c>IMVS_EC_PARAM</c>，客户端按空表处理
	/// （同文件 <c>case -536870911: return result;</c>）。
	/// </remarks>
	public static int IMVS_FuzzyQueryUIParamValue(IntPtr handle, ref ImvsSdkDefine.IMVS_MODULE_ID_LIST pastModuleId, string strParamName, bool bIsFuzzyQuery, ref IntPtr pUiParamInfoList)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (string.IsNullOrEmpty(strParamName) || pastModuleId.nNum <= 0 || pastModuleId.anModuleId == null)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		var matched = new List<(uint ObjectId, List<KeyValuePair<string, byte[]>> Values)>();
		lock (Sync)
		{
			int moduleCount = Math.Min(pastModuleId.nNum, pastModuleId.anModuleId.Length);
			for (int i = 0; i < moduleCount; i++)
			{
				uint objectId = pastModuleId.anModuleId[i];
				if (!Modules.TryGetValue(objectId, out KernelModule module))
				{
					continue;
				}
				var values = new List<KeyValuePair<string, byte[]>>();
				foreach (KeyValuePair<string, byte[]> pair in module.BinaryParams)
				{
					bool hit = bIsFuzzyQuery
						? pair.Key.IndexOf(strParamName, StringComparison.OrdinalIgnoreCase) >= 0
						: string.Equals(pair.Key, strParamName, StringComparison.OrdinalIgnoreCase);
					if (hit)
					{
						values.Add(pair);
					}
				}
				if (values.Count > 0)
				{
					matched.Add((objectId, values));
				}
			}
		}
		if (matched.Count == 0)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		int headerSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX));
		int infoSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_UIPARAM_INFO_EX));
		int valueSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX));
		long total = headerSize;
		foreach ((uint ObjectId, List<KeyValuePair<string, byte[]>> Values) item in matched)
		{
			total += (long)item.Values.Count * valueSize;
			foreach (KeyValuePair<string, byte[]> pair in item.Values)
			{
				total += pair.Value?.Length ?? 0;
			}
		}
		IntPtr block = Marshal.AllocHGlobal((IntPtr)total);
		// 先写表头（astUiParamInfo 是内联数组，写表头会覆盖整段，因此必须先清零再逐项填）。
		var header = new ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX
		{
			nNum = matched.Count,
			astUiParamInfo = new ImvsSdkDefine.IMVS_UIPARAM_INFO_EX[2064],
			nReserved = new uint[4]
		};
		Marshal.StructureToPtr(header, block, false);
		long itemsBase = (long)block + Marshal.OffsetOf(typeof(ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX), nameof(ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX.astUiParamInfo)).ToInt64();
		long cursor = (long)block + headerSize;
		for (int i = 0; i < matched.Count; i++)
		{
			(uint ObjectId, List<KeyValuePair<string, byte[]>> Values) item = matched[i];
			long valuesBase = cursor;
			cursor += (long)item.Values.Count * valueSize;
			for (int k = 0; k < item.Values.Count; k++)
			{
				byte[] data = item.Values[k].Value;
				long dataAddress = cursor;
				if (data != null && data.Length > 0)
				{
					Marshal.Copy(data, 0, (IntPtr)cursor, data.Length);
					cursor += data.Length;
				}
				var value = new ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX
				{
					strParamName = StringUtil.UTF8GetFixLenBytes(item.Values[k].Key, 128),
					pData = data != null && data.Length > 0 ? (IntPtr)dataAddress : IntPtr.Zero,
					nLen = (uint)(data?.Length ?? 0)
				};
				Marshal.StructureToPtr(value, (IntPtr)(valuesBase + (long)k * valueSize), false);
			}
			var info = new ImvsSdkDefine.IMVS_UIPARAM_INFO_EX
			{
				nObjectId = (int)item.ObjectId,
				nValNum = item.Values.Count
			};
			// pastParamValPtr 是原厂结构里的私有字段：必须改装箱副本再拆箱封送，
			// 直接对局部值类型调用 SetValue 只会改箱子，原变量仍是空指针。
			object boxed = info;
			ParamValuePtrField.SetValue(boxed, (IntPtr)valuesBase);
			Marshal.StructureToPtr((ImvsSdkDefine.IMVS_UIPARAM_INFO_EX)boxed, (IntPtr)(itemsBase + (long)i * infoSize), false);
		}
		pUiParamInfoList = block;
		return IMVS_OK;
	}

	/// <summary>释放内核分配并交给客户端的动态内存（原厂 <c>IMVS_ReleaseDynamicMemory</c>）。</summary>
	public static int IMVS_ReleaseDynamicMemory(IntPtr handle, ImvsSdkDefine.IMVS_RELEASE_MEMORY_TYPE eMemType, IntPtr pData)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (pData != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(pData);
		}
		return IMVS_OK;
	}

	// ---- 模块执行（IMVS_SelfExecuteOneModule）----

	/// <summary>
	/// 运行一次指定模块。原厂由服务端模块执行算法；进程内内核把执行交给登记时挂的处理器
	/// （托管工具模块即在此调用工具算法）。未登记执行处理器的模块按“无执行过程”返回
	/// <c>IMVS_EC_MODULE_PROCEDURE_NOT_FOUND</c>，不返回成功、也不返回假结果。
	/// </summary>
	public static int IMVS_SelfExecuteOneModule(IntPtr handle, uint nModuleId)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (!TryGetModule(nModuleId, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		Func<int> handler;
		uint executeCount;
		lock (Sync)
		{
			handler = module.SelfExecuteHandler;
		}
		if (handler == null)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
		}
		int code = handler();
		lock (Sync)
		{
			executeCount = (uint)(++module.ExecuteCount);
			byte[] payload = module.PendingResultPayload;
			int resultCount = module.PendingResultCount;
			module.PendingResultPayload = null;
			module.PendingResultCount = 0;
			module.Results.Add(new KernelModuleResult
			{
				// 原厂 nStatus=0 表示本次执行成功；失败按错误码记录，由结果视图读取。
				Status = code == 0 ? 0u : 1u,
				ErrorCode = (uint)code,
				ExecuteCount = executeCount,
				IsSelfExecute = 1u,
				Payload = payload,
				ResultCount = resultCount
			});
			if (module.Results.Count > 100)
			{
				module.Results.RemoveAt(0);
			}
		}
		NotifyModuleStatus(nModuleId, code == 0, 0f);
		return code;
	}

	/// <summary>
	/// 发布本次执行的模块结果。原厂由服务端保存结果结构（<c>IMVS_MODULE_RESULT_INFO_EX[]</c>）；
	/// 进程内内核只做存储与转发，结果结构由模块实现按原厂布局自行组包（<paramref name="payload"/>）。
	/// 只有在“运行一次”期间调用才会被记录到该次结果里。
	/// </summary>
	public static void PublishModuleResult(uint moduleId, byte[] payload, int resultCount)
	{
		if (!TryGetModule(moduleId, out KernelModule module))
		{
			throw new InvalidOperationException($"模块 {moduleId} 未在托管内核登记，不能发布结果。");
		}
		lock (Sync)
		{
			module.PendingResultPayload = payload == null ? Array.Empty<byte>() : (byte[])payload.Clone();
			module.PendingResultCount = Math.Max(resultCount, 0);
		}
	}

	/// <summary>
	/// 同步运行一次。原厂 <c>ImageSourceModuleTool.Run()</c> 等工具类调 <c>ModuleManager.SyncSelfRun</c>，
	/// 最终走本导出；进程内执行体本身就是同步的，因此与 <see cref="IMVS_SelfExecuteOneModule"/> 同一路径。
	/// </summary>
	public static int IMVS_SyncSelfExecuteOneModule(IntPtr handle, uint nModuleId)
	{
		return IMVS_SelfExecuteOneModule(handle, nModuleId);
	}

	// ---- 模块结果（IMVS_QueryModuleHistoryResult）----

	/// <summary>
	/// 查询模块历史结果。原厂由服务端保存每代结果；进程内内核在“运行一次”出口记录一条结果，
	/// 按最新优先分页返回。列表头与结果数组分配在同一块非托管内存里，客户端只释放列表指针即可。
	/// 结果负载（<c>nResultNum</c>/<c>pInfo</c>/<c>pstResultReservedInfo</c>）暂不携带，属未实现范围。
	/// </summary>
	public static int IMVS_QueryModuleHistoryResult(IntPtr handle, uint nModuleID, int nIndex, uint nRequestNum, ref IntPtr pQueryModuResInfoList, bool bResBuffFirst, bool bNeedImage, bool bUseResStructMap, bool bQueryByRunCount, uint nRunCount)
	{
		if (!HandleExists(handle))
		{
			return ImvsSdkDefine.IMVS_EC_INVALID_HANDLE;
		}
		if (nIndex < 0 || nRequestNum == 0)
		{
			return ImvsSdkDefine.IMVS_EC_PARAM;
		}
		if (!TryGetModule(nModuleID, out KernelModule module))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		List<KernelModuleResult> page;
		uint total;
		lock (Sync)
		{
			total = (uint)module.Results.Count;
			// 最新优先：客户端 nIndex=0 取最近一代。
			page = new List<KernelModuleResult>();
			for (int i = module.Results.Count - 1 - nIndex; i >= 0 && page.Count < (int)nRequestNum; i--)
			{
				page.Add(module.Results[i]);
			}
		}
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX));
		int headerSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST));
		int payloadSize = 0;
		for (int i = 0; i < page.Count; i++)
		{
			payloadSize += page[i].Payload == null ? 0 : page[i].Payload.Length;
		}
		IntPtr block = Marshal.AllocHGlobal(headerSize + itemSize * page.Count + payloadSize);
		long itemsAddress = (long)block + headerSize;
		long payloadAddress = itemsAddress + (long)itemSize * page.Count;
		for (int i = 0; i < page.Count; i++)
		{
			KernelModuleResult record = page[i];
			byte[] payload = record.Payload;
			long entryPayload = 0;
			if (payload != null && payload.Length > 0)
			{
				entryPayload = payloadAddress;
				Marshal.Copy(payload, 0, (IntPtr)payloadAddress, payload.Length);
				RelocateResultPointers(payloadAddress, record.ResultCount);
				payloadAddress += payload.Length;
			}
			var entry = new ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_LIST_EX
			{
				nStatus = record.Status,
				nErrorCode = record.ErrorCode,
				nCycleID = record.CycleId,
				nModuleID = nModuleID,
				fModuleTime = record.ModuleTime,
				fAlgorithmTime = record.AlgorithmTime,
				bInCycle = 0u,
				pstrModuleName = IntPtr.Zero,
				pstrDisplayName = IntPtr.Zero,
				pstResultReservedInfo = IntPtr.Zero,
				pReserved = new IntPtr[7],
				strPubAddress = string.Empty,
				bIsSelfExecute = record.IsSelfExecute,
				nExecuteCount = record.ExecuteCount,
				nReserved = new uint[1],
				nResultNum = record.ResultCount,
				pInfo = (IntPtr)entryPayload,
				strReCommand = new byte[16],
				nReservedEx = new uint[4]
			};
			Marshal.StructureToPtr(entry, (IntPtr)(itemsAddress + (long)i * itemSize), false);
		}
		var header = new ImvsSdkDefine.IMVS_QUERY_MODULE_RES_INFO_LIST
		{
			nNum = page.Count,
			pPbResultList = (IntPtr)itemsAddress,
			nTotalNum = (int)total,
			nReserved = new uint[4]
		};
		Marshal.StructureToPtr(header, block, false);
		pQueryModuResInfoList = block;
		return IMVS_OK;
	}

	/// <summary>
	/// 结果项里的值指针在载荷中按“相对载荷起点的偏移”表示；写出到客户端内存时改成绝对地址。
	/// 原厂由服务端持有真实指针，进程内内核没有跨调用有效的地址，因此必须在拷贝时重定位。
	/// </summary>
	private static void RelocateResultPointers(long payloadAddress, int count)
	{
		int itemSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
		int chunkSize = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX));
		for (int i = 0; i < count; i++)
		{
			IntPtr entryPtr = (IntPtr)(payloadAddress + (long)i * itemSize);
			var entry = (ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX)Marshal.PtrToStructure(entryPtr, typeof(ImvsSdkDefine.IMVS_MODULE_RESULT_INFO_EX));
			entry.pIntValue = RelocatePointer(entry.pIntValue, payloadAddress);
			entry.pFloatValue = RelocatePointer(entry.pFloatValue, payloadAddress);
			entry.pStringValue = RelocatePointer(entry.pStringValue, payloadAddress);
			entry.pImageValue = RelocatePointer(entry.pImageValue, payloadAddress);
			entry.pChunkValue = RelocatePointer(entry.pChunkValue, payloadAddress);
			entry.pByteValue = RelocatePointer(entry.pByteValue, payloadAddress);
			// chunk 数组里的 pData 同样是“相对载荷起点的偏移”，必须一并重定位，
			// 否则客户端 ModuleManager.LargeObject 会把它当绝对地址读取（访问冲突）。
			if (entry.nParamType == 4 && entry.pImageValue != IntPtr.Zero && entry.nValueNum > 0)
			{
				for (int k = 0; k < entry.nValueNum; k++)
				{
					IntPtr chunkPtr = (IntPtr)(entry.pImageValue.ToInt64() + (long)k * chunkSize);
					var chunk = (ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX)Marshal.PtrToStructure(chunkPtr, typeof(ImvsSdkDefine.IMVS_MODULE_CHUNK_VALUE_EX));
					if (chunk.pData != IntPtr.Zero)
					{
						chunk.pData = RelocatePointer(chunk.pData, payloadAddress);
						Marshal.StructureToPtr(chunk, chunkPtr, false);
					}
				}
			}
			Marshal.StructureToPtr(entry, entryPtr, false);
		}
	}

	private static IntPtr RelocatePointer(IntPtr offset, long baseAddress)
	{
		return offset == IntPtr.Zero ? IntPtr.Zero : (IntPtr)(baseAddress + offset.ToInt64());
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
		uint count;
		lock (Sync)
		{
			var list = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST
			{
				astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[1000],
				nReserved = new uint[4]
			};
			int index = 0;
			foreach (KernelProcess process in Processes.Values)
			{
				if (index >= list.astProcessInfo.Length)
				{
					break;
				}
				list.astProcessInfo[index] = new ImvsSdkDefine.IMVS_PROCESS_INFO
				{
					nProcID = process.ProcessId,
					strProcName = StringUtil.UTF8GetFixLenBytes(process.Name ?? string.Empty, 64),
					nModuleType = process.ModuleType,
					strProcGUID = StringUtil.UTF8GetFixLenBytes(process.Guid ?? string.Empty, 256),
					nInitErrorCode = 0,
					nReserved = new uint[4]
				};
				index++;
			}
			list.nNum = (uint)index;
			count = list.nNum;
			Marshal.StructureToPtr(list, pstProcessInfoList, false);
		}
		// 原厂对“无流程”返回 -536870122；SolutionManager.GetAllProcessList 对该码容错为空表。
		return count == 0u ? ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND : IMVS_OK;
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
