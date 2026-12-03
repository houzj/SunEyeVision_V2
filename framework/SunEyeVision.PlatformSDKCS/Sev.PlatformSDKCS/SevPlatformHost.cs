using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 平台宿主 seam 的托管实现（进程内）。
///
/// 原厂 <c>iMVS-6000PlatformSDK.dll</c> 是平台宿主的原生实现，负责句柄、流程/模块注册、
/// 接管状态与回调；本产品不链接该原生库，改为在本程序集内提供等价能力。
/// 当前只落地启动链所需的最小面：句柄、流程注册、接管状态、平台信息、全局脚本触发。
/// 后续接入独立 Server 进程时，只替换本类内部实现，上层 <see cref="NativeMethods"/> 签名不变。
/// </summary>
internal static class SevPlatformHost
{
	internal const int Ok = 0;

	/// <summary>
	/// 0xE000000D：原厂码表原文「正在加载方案」。调用方对它的处理是「可重试」——
	/// <c>SevSolution.GetSolutionTakeState</c> 不把它当成失败终止；本产品在「上游暂时给不出结果」时返回该码。
	/// </summary>
	internal const int Retryable = -536870899;

	/// <summary>
	/// 模块数量上限。原厂由服务端按授权给出并经 IMVS_GetObjectLimits 返回；
	/// 本产品不接狗，上限即内核对象图容量（SevSolution.MaxModuleCount 启动时取本值）。
	/// </summary>
	internal static int MaxModuleCount = 2048;

	/// <summary>平台侧自动加载上次方案的开关与路径（IMVS_SetAutoLoadSolution 记录）。</summary>
	internal static uint AutoLoadSolutionState;

	/// <summary>自动加载方案路径。</summary>
	internal static string AutoLoadSolutionPath = string.Empty;

	private static readonly object SyncRoot = new object();

	private static readonly Dictionary<uint, string> Processes = new Dictionary<uint, string>();

	private static readonly Dictionary<int, IntPtr> ErrorMessages = new Dictionary<int, IntPtr>();

	// 流程 ID 从 10000 起：调用方 ProcessManager.SyncExecuteOnce 用 (nProcessID - 10000) 索引
	// 1000 槽的运行标志表，即流程 ID 合法区间为 10000..10999。
	private static uint _nextProcessId = 10000;

	private static uint _nextModuleId = 1;

	/// <summary>
	/// 原厂服务端为通信管理模块保留的固定 ID（<c>ImvsSdkDefine.IMVS_COMMU_CONTROL_MODULE</c>）。
	/// 界面按 ID 11000 查找该模块：原件 <c>TitleMenueItemData.cs:797</c>、<c>GlobalCommunication.xaml.cs:604</c>、
	/// <c>GlobalTriggerConfig.cs:287</c>；服务端把 ID 分给模块后，界面才能取到它并打开通信管理窗口。
	/// </summary>
	private const uint CommunicationModuleId = 11000u;

	/// <summary>按模块包名取服务端保留 ID；非保留模块返回 0。</summary>
	private static uint GetReservedModuleId(string moduleName)
	{
		return moduleName == "CommManagerModule" ? CommunicationModuleId : 0u;
	}

	private static IntPtr _handle = IntPtr.Zero;

	internal static IntPtr Handle
	{
		get
		{
			lock (SyncRoot)
			{
				return _handle;
			}
		}
	}

	internal static int CreateHandle(out IntPtr handle)
	{
		lock (SyncRoot)
		{
			if (_handle == IntPtr.Zero)
			{
				_handle = (IntPtr)0x53455631;
			}
			handle = _handle;
			return Ok;
		}
	}

	internal static int DestroyHandle()
	{
		lock (SyncRoot)
		{
			_handle = IntPtr.Zero;
			Processes.Clear();
			return Ok;
		}
	}

	/// <summary>
	/// 注册一个流程并分配流程 ID。原厂由原生侧分配，这里用递增计数保持唯一。
	/// </summary>
	internal static int AddProcess(string displayName, ref ImvsSdkDefine.IMVS_PROCESS_INFO processInfo)
	{
		lock (SyncRoot)
		{
			uint id = _nextProcessId++;
			Processes[id] = displayName ?? string.Empty;
			processInfo.nProcID = id;
			processInfo.strProcName = Fill(displayName, 64);
			processInfo.strProcGUID = Fill(Guid.NewGuid().ToString("N"), 256);
			processInfo.nInitErrorCode = 0;
			processInfo.nReserved = new uint[4];
			return Ok;
		}
	}

	internal static int RemoveProcess(uint processId)
	{
		lock (SyncRoot)
		{
			Processes.Remove(processId);
			return Ok;
		}
	}

	internal static int NextModuleId(out uint moduleId)
	{
		lock (SyncRoot)
		{
			// 保留 ID 已由固定模块占用，顺序分配必须跳过，避免与通信管理撞号。
			do
			{
				moduleId = _nextModuleId++;
			}
			while (moduleId == CommunicationModuleId);
			return Ok;
		}
	}

	/// <summary>
	/// 创建模块：原厂由服务端分配模块 ID 并把模块登记到父对象下。
	/// 本产品的模块对象就是当前托管实例，登记由 <c>SevModule.AddModuleTo</c> 完成，
	/// 这里只负责分配 ID 并回填平台侧模块信息（名称/类型/GUID），供上层 <c>SevModule.Init</c> 使用。
	/// </summary>
	internal static int AddModule(ref ImvsSdkDefine.IMVS_SYNC_ADD_ONE_MODULE_INFO input, ref ImvsSdkDefine.IMVS_MODULE_INFO info)
	{
		string moduleName = Encoding.UTF8.GetString(CopyFixed(input.strModuleDllName, 64)).TrimEnd('\0');
		uint id = GetReservedModuleId(moduleName);
		if (id == 0u)
		{
			NextModuleId(out id);
		}
		info.nNodeID = id;
		info.strDisplayName = CopyFixed(input.strDisplayName, 256);
		info.strModuleName = CopyFixed(input.strModuleDllName, 64);
		info.nIsFatherLoop = 0u;
		info.nAlgorithmInitResult = 0u;
		// 父节点是流程时可直接确定为所属流程；父节点是组时由上层按 Parent 链解析，这里不臆造。
		info.nProcessID = input.nParentNodeType == 1u ? input.nParentNodeID : 0u;
		// 普通工具模块的类型值（流程=1、组=20、局部变量=25 均已被消费方单独判定，普通模块为默认 0）。
		info.nModuleType = 0u;
		info.strModuleGUID = Fill(Guid.NewGuid().ToString("N"), 256);
		info.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>界面参数不存在（原厂用该码让调用方返回 null，而不是当成错误）。</summary>
	internal const int ParamNotExist = -536870911;

	/// <summary>界面参数是否存在；存在返回 <see cref="Ok"/>。</summary>
	internal static int CheckUIParamExist(uint moduleId, string key)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryGetUIParam(moduleId, key, out _) ? Ok : ParamNotExist;
	}

	/// <summary>读界面参数：成功时在非托管堆上分配字节块并写回指针，由调用方经 ReleaseDynamicMemory 释放。</summary>
	internal static int GetUIParamValue(uint moduleId, string key, ref IntPtr pData, ref uint nDataLen)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		pData = IntPtr.Zero;
		nDataLen = 0u;
		byte[] value;
		if (!backend.TryGetUIParam(moduleId, key, out value) || value == null)
		{
			return ParamNotExist;
		}
		IntPtr buffer = Marshal.AllocHGlobal(value.Length);
		Marshal.Copy(value, 0, buffer, value.Length);
		pData = buffer;
		nDataLen = (uint)value.Length;
		return Ok;
	}

	internal static int SetUIParamValue(uint moduleId, string key, IntPtr pData, uint nDataLen)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		byte[] value = new byte[nDataLen];
		if (nDataLen != 0 && pData != IntPtr.Zero)
		{
			Marshal.Copy(pData, value, 0, (int)nDataLen);
		}
		return backend.SetUIParam(moduleId, key, value) ? Ok : Retryable;
	}

	internal static int DeleteUIParam(uint moduleId, string key, uint nBlurDelete)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		if (nBlurDelete != 0)
		{
			// 原厂该参数表示「模糊删除」，但当前代码库没有任何调用方使用非 0 值，
			// 也没有可核对的原厂行为证据；按报错优先处理，不猜匹配规则。
			throw new NotSupportedException("界面参数模糊删除尚未实现（缺少原厂证据）");
		}
		return backend.DeleteUIParam(moduleId, key) ? Ok : Retryable;
	}

	internal static int ClearUIParams(uint moduleId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.ClearUIParams(moduleId) ? Ok : Retryable;
	}

	/// <summary>
	/// 读模块运行参数：把值以 UTF8 写入调用方提供的缓冲（原厂语义），参数不存在时返回
	/// <see cref="ParamNotExist"/>，由调用方决定是否抛出。
	/// </summary>
	internal static int GetParamValue(uint moduleId, string name, uint bufferSize, IntPtr buffer)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		string value;
		if (!backend.TryGetParamValue(moduleId, name, out value) || value == null)
		{
			return ParamNotExist;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		// 空值（如相机模块的 ConnectIP 默认值为空）也必须写入终止符：调用方按 C 字符串读取缓冲区，
		// 不写终止符会把未初始化的堆内容当成参数值（实测读出 'i;?N'，布尔参数解析直接抛 FormatException）。
		if (buffer != IntPtr.Zero && bufferSize > 0)
		{
			int copy = Math.Min(bytes.Length, (int)bufferSize - 1);
			if (copy > 0)
			{
				Marshal.Copy(bytes, 0, buffer, copy);
			}
			Marshal.WriteByte(buffer, copy, 0);
		}
		return Ok;
	}

	internal static int SetParamValue(uint moduleId, string name, string value)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.SetParamValue(moduleId, name, value) ? Ok : Retryable;
	}

	internal static int SetBinaryParam(uint moduleId, ref ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO info)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		string name = ReadFixedName(info.strName);
		byte[] data = new byte[info.nBinaryLenth];
		if (info.nBinaryLenth != 0 && info.pBinaryData != IntPtr.Zero)
		{
			Marshal.Copy(info.pBinaryData, data, 0, (int)info.nBinaryLenth);
		}
		return backend.SetBinaryParam(moduleId, name, data) ? Ok : Retryable;
	}

	/// <summary>
	/// 写整型输入清单（原厂 <c>IMVS_SetInputInt</c>）。清单每一项是「端口名 + 若干值」，
	/// 逐项写到目标模块的对应输入端口；任一项失败即返回该错误码，调用方随之抛出。
	/// </summary>
	internal static int SetInputInt(uint moduleId, ref ImvsSdkDefine.IMVS_INPUT_INT_LIST_INFO list)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		int count = Math.Max(list.nNum, 0);
		if (count == 0 || list.pstIntValueList == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_INPUT_INT_INFO>();
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_INPUT_INT_INFO item =
				Marshal.PtrToStructure<ImvsSdkDefine.IMVS_INPUT_INT_INFO>(list.pstIntValueList + i * size);
			string name = ReadFixedName(item.strParamName);
			int valueCount = Math.Max(item.nValueNum, 0);
			int[] values = new int[valueCount];
			if (valueCount != 0 && item.pIntValue != IntPtr.Zero)
			{
				Marshal.Copy(item.pIntValue, values, 0, valueCount);
			}
			int result = backend.SetInputInt(moduleId, name, values);
			if (result != Ok)
			{
				return result;
			}
		}
		return Ok;
	}

	/// <summary>写浮点输入清单（原厂 <c>IMVS_SetInputFloat</c>），语义同 <see cref="SetInputInt"/>。</summary>
	internal static int SetInputFloat(uint moduleId, ref ImvsSdkDefine.IMVS_INPUT_FLOAT_LIST_INFO list)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		int count = Math.Max(list.nNum, 0);
		if (count == 0 || list.pstFloatValueList == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO>();
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO item =
				Marshal.PtrToStructure<ImvsSdkDefine.IMVS_INPUT_FLOAT_INFO>(list.pstFloatValueList + i * size);
			string name = ReadFixedName(item.strParamName);
			int valueCount = Math.Max(item.nValueNum, 0);
			float[] values = new float[valueCount];
			if (valueCount != 0 && item.pFloatValue != IntPtr.Zero)
			{
				Marshal.Copy(item.pFloatValue, values, 0, valueCount);
			}
			int result = backend.SetInputFloat(moduleId, name, values);
			if (result != Ok)
			{
				return result;
			}
		}
		return Ok;
	}

	/// <summary>写字符串输入清单（原厂 <c>IMVS_SetInputString</c>），语义同 <see cref="SetInputInt"/>。</summary>
	internal static int SetInputString(uint moduleId, ref ImvsSdkDefine.IMVS_INPUT_STRING_LIST_INFO list)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		int count = Math.Max(list.nNum, 0);
		if (count == 0 || list.pstStringValueList == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_INPUT_STRING_INFO>();
		int dataSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_STRING_DATA_INFO>();
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_INPUT_STRING_INFO item =
				Marshal.PtrToStructure<ImvsSdkDefine.IMVS_INPUT_STRING_INFO>(list.pstStringValueList + i * size);
			string name = ReadFixedName(item.strParamName);
			int valueCount = Math.Max(item.nValueNum, 0);
			string[] values = new string[valueCount];
			for (int v = 0; v < valueCount; v++)
			{
				if (item.pstStringValue == IntPtr.Zero)
				{
					break;
				}
				ImvsSdkDefine.IMVS_STRING_DATA_INFO data =
					Marshal.PtrToStructure<ImvsSdkDefine.IMVS_STRING_DATA_INFO>(item.pstStringValue + v * dataSize);
				values[v] = ReadFixedName(data.strValue);
			}
			int result = backend.SetInputString(moduleId, name, values);
			if (result != Ok)
			{
				return result;
			}
		}
		return Ok;
	}

	/// <summary>写图像输入的数据块（原厂 <c>IMVS_SetInputImage</c>；尺寸与像素格式已由同前缀整型端口写入）。</summary>
	internal static int SetInputImage(uint moduleId, ref ImvsSdkDefine.IMVS_MODULE_INPUT_DATA_INFO info)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		string name = ReadFixedName(info.strParamName);
		byte[] data = new byte[info.nDataLen];
		if (info.nDataLen != 0 && info.pData != IntPtr.Zero)
		{
			Marshal.Copy(info.pData, data, 0, (int)info.nDataLen);
		}
		return backend.SetInputImage(moduleId, name, data);
	}

	/// <summary>复制模块的全部参数（原厂 <c>IMVS_CopyModuleParam</c>）。</summary>
	internal static int CopyModuleParams(uint sourceId, uint targetId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.CopyModuleParams(sourceId, targetId, includeUiParams: true);
	}

	/// <summary>复制模块的算法参数（原厂 <c>IMVS_CopyModuleAlgParam</c>，不含界面参数）。</summary>
	internal static int CopyModuleAlgParams(uint sourceId, uint targetId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.CopyModuleParams(sourceId, targetId, includeUiParams: false);
	}

	/// <summary>把模块算法参数恢复成默认（原厂 <c>IMVS_SetDefaultParamList</c>）。</summary>
	internal static int ResetModuleParams(uint moduleId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.ResetModuleParams(moduleId);
	}

	/// <summary>非托管 IMVS_UIPARAM_INFO_EX 的托管镜像（原类型指针字段为 private）。</summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct UIParamInfoHeader
	{
		public int nObjectId;
		public int nValNum;
		public IntPtr pValues;
	}

	private const int PayloadAlign = 8;

	private static int AlignPayload(int size)
	{
		return (size + (PayloadAlign - 1)) & ~(PayloadAlign - 1);
	}

	/// <summary>
	/// 读对象的全部界面参数（原厂 <c>IMVS_GetUIParamValueByObject</c>）。
	///
	/// 返回的是<b>一块</b>非托管内存：头部 + 参数项数组 + 各参数数据，数据指针指在同一块内，
	/// 因此调用方按原厂约定调用一次 <c>IMVS_ReleaseDynamicMemory</c> 就能整块释放（原实现只释放首指针）。
	/// </summary>
	internal static int GetUIParamValueByObject(uint objectId, ref IntPtr list)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		IList<KeyValuePair<string, byte[]>> values;
		if (!backend.TryGetAllUIParams(objectId, out values))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		int count = values == null ? 0 : values.Count;
		int headerSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex>();
		int itemSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_Ex>();
		int payloadSize = 0;
		for (int i = 0; i < count; i++)
		{
			byte[] data = values[i].Value;
			payloadSize += AlignPayload(data == null ? 0 : data.Length);
		}
		long total = (long)headerSize + (long)itemSize * count + payloadSize;
		IntPtr block = Marshal.AllocHGlobal(new IntPtr(total));
		Marshal.Copy(new byte[headerSize], 0, block, headerSize);
		IntPtr items = block + headerSize;
		IntPtr payload = items + itemSize * count;
		for (int i = 0; i < count; i++)
		{
			byte[] data = values[i].Value ?? Array.Empty<byte>();
			WriteUIParamInfo(items + itemSize * i, data, values[i].Key, payload);
			if (data.Length != 0)
			{
				Marshal.Copy(data, 0, payload, data.Length);
			}
			payload += AlignPayload(data.Length);
		}
		ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex header =
			new ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_LIST_Ex
			{
				nParamNum = count,
				pUIObjParamInfo = count == 0 ? IntPtr.Zero : items,
				nReserved = new uint[4]
			};
		Marshal.StructureToPtr(header, block, false);
		list = block;
		return Ok;
	}

	/// <summary>写一项 IMVS_UI_OBJECT_PARAM_INFO_Ex：128 字节名称 + 数据指针 + 数据长度。</summary>
	private static void WriteUIParamInfo(IntPtr destination, byte[] data, string name, IntPtr dataPointer)
	{
		ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_Ex item = new ImvsSdkDefine.IMVS_UI_OBJECT_PARAM_INFO_Ex
		{
			strParamName = StringUtil.UTF8GetFixLenBytes(name ?? string.Empty, 128),
			pData = data.Length == 0 ? IntPtr.Zero : dataPointer,
			nDataLen = (uint)data.Length
		};
		Marshal.StructureToPtr(item, destination, false);
	}

	/// <summary>
	/// 按名或前缀跨对象查界面参数（原厂 <c>IMVS_FuzzyQueryUIParamValue</c>）。
	///
	/// 返回一块非托管内存（头部 + 每个对象一项信息 + 各值数组 + 数据），一次释放即可。
	/// 每个请求的对象按请求顺序占一项，取值的集合是该对象上名称以 <paramref name="key"/> 开头的界面参数
	/// （<paramref name="fuzzy"/> 为 false 时改为精确匹配），按名称排序以保证结果稳定。
	/// 对象图里不存在的对象不产生条目——查一个不存在的对象等于它没有参数，不伪造空项。
	/// </summary>
	internal static int FuzzyQueryUIParamValue(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST ids, string key, bool fuzzy, ref IntPtr list)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		string keyword = key ?? string.Empty;
		List<uint> objectIds = new List<uint>();
		List<List<KeyValuePair<string, byte[]>>> buckets = new List<List<KeyValuePair<string, byte[]>>>();
		int idCount = Math.Max(ids.nNum, 0);
		for (int i = 0; i < idCount; i++)
		{
			uint id = ids.anModuleId[i];
			IList<KeyValuePair<string, byte[]>> all;
			if (!backend.TryGetAllUIParams(id, out all) || all == null)
			{
				continue;
			}
			List<KeyValuePair<string, byte[]>> matched = new List<KeyValuePair<string, byte[]>>();
			foreach (KeyValuePair<string, byte[]> pair in all)
			{
				string name = pair.Key ?? string.Empty;
				if (fuzzy ? name.StartsWith(keyword, StringComparison.Ordinal) : string.Equals(name, keyword, StringComparison.Ordinal))
				{
					matched.Add(pair);
				}
			}
			if (matched.Count == 0)
			{
				continue;
			}
			matched.Sort((KeyValuePair<string, byte[]> left, KeyValuePair<string, byte[]> right) =>
				string.CompareOrdinal(left.Key, right.Key));
			objectIds.Add(id);
			buckets.Add(matched);
		}

		int infoSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UIPARAM_INFO_EX>();
		int valueSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX>();
		int headerSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX>();
		int arrayOffset = (int)Marshal.OffsetOf<ImvsSdkDefine.IMVS_UIPARAM_INFO_LIST_EX>("astUiParamInfo");
		int count = objectIds.Count;
		long valuesStart = (long)headerSize + (long)infoSize * count;
		int valueTotal = 0;
		int payloadSize = 0;
		foreach (List<KeyValuePair<string, byte[]>> bucket in buckets)
		{
			valueTotal += bucket.Count;
			foreach (KeyValuePair<string, byte[]> pair in bucket)
			{
				payloadSize += AlignPayload(pair.Value == null ? 0 : pair.Value.Length);
			}
		}
		long total = valuesStart + (long)valueSize * valueTotal + payloadSize;
		IntPtr block = Marshal.AllocHGlobal(new IntPtr(total));
		Marshal.Copy(new byte[headerSize], 0, block, headerSize);
		Marshal.WriteInt32(block, 0, count);
		IntPtr valuesCursor = block + (int)valuesStart;
		IntPtr payloadCursor = block + (int)(valuesStart + (long)valueSize * valueTotal);
		for (int i = 0; i < count; i++)
		{
			List<KeyValuePair<string, byte[]>> bucket = buckets[i];
			IntPtr infoPtr = block + arrayOffset + infoSize * i;
			UIParamInfoHeader header = new UIParamInfoHeader
			{
				nObjectId = (int)objectIds[i],
				nValNum = bucket.Count,
				pValues = valuesCursor
			};
			Marshal.StructureToPtr(header, infoPtr, false);
			for (int v = 0; v < bucket.Count; v++)
			{
				byte[] data = bucket[v].Value ?? Array.Empty<byte>();
				ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX value = new ImvsSdkDefine.IMVS_UIPARAM_VALUE_EX
				{
					strParamName = StringUtil.UTF8GetFixLenBytes(bucket[v].Key ?? string.Empty, 128),
					pData = data.Length == 0 ? IntPtr.Zero : payloadCursor,
					nLen = (uint)data.Length
				};
				Marshal.StructureToPtr(value, valuesCursor, false);
				if (data.Length != 0)
				{
					Marshal.Copy(data, 0, payloadCursor, data.Length);
				}
				valuesCursor += valueSize;
				payloadCursor += AlignPayload(data.Length);
			}
		}
		list = block;
		return Ok;
	}

	/// <summary>非托管 IMVS_MODULE_CONNECT_INFO_LIST_EX 的托管镜像（原类型指针字段为 private）。</summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct ConnectInfoListHeader
	{
		public int nNum;
		public IntPtr pModuleConnectInfo;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	/// <summary>
	/// 本地连接图（前置模块 ID → 后继模块 ID 集合）。
	/// 原厂由平台服务端维护模块连接拓扑；本产品没有服务端，连接边在画布连线/断开时经
	/// IMVS_ConnectOneModule / IMVS_DisConnectOneModule 登记到此处，供
	/// GetMultiModuleConnect（前置/后置模块查询）与「输入源」枚举使用。
	/// </summary>
	private static readonly Dictionary<uint, HashSet<uint>> ConnectionEdges = new Dictionary<uint, HashSet<uint>>();

	internal static int ConnectModules(uint preModuleId, uint nextModuleId)
	{
		lock (ConnectionEdges)
		{
			if (!ConnectionEdges.TryGetValue(preModuleId, out HashSet<uint> nexts))
			{
				nexts = new HashSet<uint>();
				ConnectionEdges[preModuleId] = nexts;
			}
			nexts.Add(nextModuleId);
		}
		return Ok;
	}

	internal static int DisconnectModules(uint preModuleId, uint nextModuleId)
	{
		lock (ConnectionEdges)
		{
			if (ConnectionEdges.TryGetValue(preModuleId, out HashSet<uint> nexts))
			{
				nexts.Remove(nextModuleId);
			}
		}
		return Ok;
	}

	/// <summary>
	/// 批量查询模块连接关系：按请求的模块 ID 逐个填前置/后置列表。
	/// 调用方会读取返回的非托管结构并在读完后调用 IMVS_ReleaseDynamicMemory 释放，
	/// 因此这里用 Marshal.AllocHGlobal 分配（不能指向托管内存）。
	/// </summary>
	internal static int GetMultiModuleConnect(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, ref IntPtr connectInfoList)
	{
		int count = Math.Max(moduleIds.nNum, 0);
		if (count == 0)
		{
			connectInfoList = IntPtr.Zero;
			return Ok;
		}

		int itemSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO>();
		IntPtr items = Marshal.AllocHGlobal(itemSize * count);
		lock (ConnectionEdges)
		{
			Dictionary<uint, List<uint>> reverse = new Dictionary<uint, List<uint>>();
			foreach (KeyValuePair<uint, HashSet<uint>> pair in ConnectionEdges)
			{
				foreach (uint next in pair.Value)
				{
					if (!reverse.TryGetValue(next, out List<uint> pres))
					{
						pres = new List<uint>();
						reverse[next] = pres;
					}
					if (!pres.Contains(pair.Key))
					{
						pres.Add(pair.Key);
					}
				}
			}
			for (int i = 0; i < count; i++)
			{
				uint id = moduleIds.anModuleId[i];
				List<uint> nexts = ConnectionEdges.TryGetValue(id, out HashSet<uint> set)
					? new List<uint>(set)
					: new List<uint>();
				List<uint> pres = reverse.TryGetValue(id, out List<uint> presList) ? presList : new List<uint>();
				ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO info = new ImvsSdkDefine.IMVS_MODULE_CONNECT_INFO
				{
					nModuleId = (int)id,
					nNextModuNum = nexts.Count,
					anNextModuleId = new uint[2064],
					nPreModuNum = pres.Count,
					anPreModuleId = new uint[2064]
				};
				for (int n = 0; n < nexts.Count && n < 2064; n++)
				{
					info.anNextModuleId[n] = nexts[n];
				}
				for (int p2 = 0; p2 < pres.Count && p2 < 2064; p2++)
				{
					info.anPreModuleId[p2] = pres[p2];
				}
				Marshal.StructureToPtr(info, IntPtr.Add(items, i * itemSize), false);
			}
		}

		ConnectInfoListHeader header = new ConnectInfoListHeader
		{
			nNum = count,
			pModuleConnectInfo = items,
			nReserved = new uint[4]
		};
		IntPtr headerPtr = Marshal.AllocHGlobal(Marshal.SizeOf<ConnectInfoListHeader>());
		Marshal.StructureToPtr(header, headerPtr, false);
		connectInfoList = headerPtr;
		return Ok;
	}

	/// <summary>
	/// 批量查询模块加载状态：按传入的模块 ID 列表逐个填「已加载、可回传结果」，
	/// 供节点状态条、连线可连接性判断与「输入源」枚举使用。
	/// 调用方已按 IMVS_MODULE_STATE_LIST 尺寸分配好非托管缓冲，这里只负责填充。
	/// </summary>
	internal static int FillMultiObjectLoadState(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, IntPtr pstModuStateInfo)
	{
		if (pstModuStateInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		int count = Math.Max(moduleIds.nNum, 0);
		ImvsSdkDefine.IMVS_MODULE_STATE_LIST list = new ImvsSdkDefine.IMVS_MODULE_STATE_LIST
		{
			nNum = count,
			astModuState = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO[2064],
			nReserved = new uint[4]
		};
		for (int i = 0; i < count && i < 2064; i++)
		{
			list.astModuState[i] = new ImvsSdkDefine.IMVS_MODULE_STATE_INFO
			{
				nModuleId = moduleIds.anModuleId[i],
				nEnable = 1u,
				nCallback = 0u
			};
		}
		Marshal.StructureToPtr(list, pstModuStateInfo, false);
		return Ok;
	}

	/// <summary>模块执行延时（毫秒）。原厂由服务端保存并在调度时使用；本产品进程内调度，仅记录。</summary>
	internal static uint ExecuteDelayTime { get; private set; }

	internal static int SetExecuteDelayTime(uint delayTime)
	{
		ExecuteDelayTime = delayTime;
		return Ok;
	}

	/// <summary>
	/// 查询模块启用状态：0=禁用、1=正常（原厂 <c>IMVS_GetModuleState</c>）。
	/// 原厂由服务端按模块 ID 回答；本产品读对象图的模块禁用位（<c>SevModule.IsForbidden</c> 的权威来源）。
	/// </summary>
	internal static int GetModuleState(uint moduleId, ref uint moduleState)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		if (!backend.TryGetModuleEnableState(moduleId, out uint enableFlag))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
		}
		moduleState = enableFlag;
		return Ok;
	}

	/// <summary>设置模块启用状态（原厂 <c>IMVS_EnableModule</c>：0=禁用、1=启用）。</summary>
	internal static int SetModuleEnableState(uint moduleId, uint enableFlag)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TrySetModuleEnableState(moduleId, enableFlag)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
	}

	/// <summary>批量查询模块启用状态（原厂 <c>IMVS_GetMultiModuEnableState</c>）。</summary>
	internal static int FillModuleEnableState(ref ImvsSdkDefine.IMVS_MODULE_ID_LIST moduleIds, IntPtr pstModuStateInfo)
	{
		if (pstModuStateInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryFillModuleEnableState(moduleIds, pstModuStateInfo)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
	}

	/// <summary>
	/// 确认模块显示名变更（原厂 <c>IMVS_SetModuDisplayName</c>）。
	/// 显示名由 <c>SevModule.Name</c> 在本次确认之后就地在客户端写入并迁移连线索引，
	/// 与原件「服务端保存、客户端随后改本地字段」的分工一致，故这里只校验模块存在。
	/// </summary>
	internal static int ConfirmModuleDisplayName(uint moduleId, string displayName)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryConfirmModuleDisplayName(moduleId, displayName)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
	}

	/// <summary>设置流程屏蔽位（原厂 <c>IMVS_ShieldProcess</c>：1=屏蔽、0=解除）。</summary>
	internal static int SetProcedureShield(uint processId, uint shieldFlag)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TrySetProcedureShield(processId, shieldFlag != 0)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
	}

	/// <summary>读流程屏蔽位（原厂 <c>IMVS_GetProcedureShieldGlobalCtrl</c>：非 0 = 受全局屏蔽控制）。</summary>
	internal static int GetProcedureShieldGlobalCtrl(uint processId, ref uint shieldFlag)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		if (!backend.TryGetProcedureShield(processId, out bool shielded))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
		}
		shieldFlag = shielded ? 1u : 0u;
		return Ok;
	}

	/// <summary>读全部流程屏蔽状态（原厂 <c>IMVS_GetAllProcedureShieldState</c>：1 = 所有流程都被屏蔽）。</summary>
	internal static int GetAllProcedureShieldState(ref uint shieldFlag)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		if (!backend.TryGetAllProcedureShield(out bool allShielded))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
		}
		shieldFlag = allShielded ? 1u : 0u;
		return Ok;
	}

	/// <summary>
	/// 读流程 NG 停止动作（原厂 <c>IMVS_GetProcRunParam</c>：1 = NG 时停止）。
	/// 查不到流程回 <c>IMVS_EC_MODULE_PROCEDURE_NOT_FOUND</c>（服务端 <c>0xe0000316</c>，同族统一判据）。
	/// </summary>
	internal static int GetProcedureStopWhenNg(uint processId, ref uint stopWhenNg)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		if (!backend.TryGetProcedureStopWhenNg(processId, out bool stop))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
		}
		stopWhenNg = stop ? 1u : 0u;
		return Ok;
	}

	/// <summary>写流程 NG 停止动作（原厂 <c>IMVS_SetProcRunParam</c>：1 = NG 时停止、0 = 继续）。</summary>
	internal static int SetProcedureStopWhenNg(uint processId, uint stopWhenNg)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TrySetProcedureStopWhenNg(processId, stopWhenNg == 1u)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
	}

	/// <summary>读流程执行等待时间（原厂 <c>IMVS_GetProcedureWaitTime</c>，毫秒）。</summary>
	internal static int GetProcedureWaitTime(uint processId, ref uint milliseconds)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		if (!backend.TryGetProcedureWaitTime(processId, out uint value))
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
		}
		milliseconds = value;
		return Ok;
	}

	/// <summary>写流程执行等待时间（原厂 <c>IMVS_SetProcedureWaitTime</c>，毫秒）。</summary>
	internal static int SetProcedureWaitTime(uint processId, uint milliseconds)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TrySetProcedureWaitTime(processId, milliseconds)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
	}

	/// <summary>按 ID 删流程（原厂 <c>IMVS_DeleteOneProcess</c>）；查不到回 <c>IMVS_EC_MODULE_PROCEDURE_NOT_FOUND</c>。</summary>
	internal static int DeleteProcedure(uint processId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryDeleteProcedure(processId)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
	}

	/// <summary>
	/// 确认流程 IO 表（原厂 <c>IMVS_SetProcedureIO</c>）。表本体在流程对象的 <c>Inputs</c>/<c>Outputs</c>，
	/// 这里只按 ID 校验目标存在；参数块的首字段就是流程 ID（<c>IMVS_PROCEDURE_IO_INFO_LIST.nProcedureId</c>）。
	/// </summary>
	internal static int SetProcedureIo(IntPtr ioInfoList)
	{
		if (ioInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		uint processId = (uint)System.Runtime.InteropServices.Marshal.ReadInt32(ioInfoList);
		return backend.TryConfirmProcedureIo(processId)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_PROCEDURE_NOT_FOUND;
	}

	/// <summary>确认组模块 IO 表（原厂 <c>IMVS_SetGroupIO</c>）；参数块首字段为 <c>IMVS_GROUP_IO_INFO_LIST.nGroupId</c>。</summary>
	internal static int SetGroupIo(IntPtr ioInfoList)
	{
		if (ioInfoList == IntPtr.Zero)
		{
			return ImvsSdkDefine.IMVS_EC_MODULE_PARAM_NOT_SUPPORT;
		}
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		uint groupId = (uint)System.Runtime.InteropServices.Marshal.ReadInt32(ioInfoList);
		return backend.TryConfirmGroupIo(groupId)
			? Ok
			: ImvsSdkDefine.IMVS_EC_MODULE_NOT_FOUND;
	}

	/// <summary>方案修改标记：本产品由宿主自身跟踪脏标记，这里返回 0（未修改）。</summary>
	internal static int GetSolutionModifyInfo(ref uint modifyFlag)
	{
		modifyFlag = 0u;
		return Ok;
	}

	/// <summary>模块端口登记（nIoClass：1=输入、2=输出）→ 端口名列表。原厂由平台服务端维护，本产品在进程内记录。</summary>
	internal static readonly Dictionary<string, List<string>> ModuleIoRegistry = new Dictionary<string, List<string>>();

	/// <summary>非托管 IMVS_MODULE_IO_INFO_LIST 的托管镜像（原类型为无布局特性的 class，不能直接 PtrToStructure）。</summary>
	[StructLayout(LayoutKind.Sequential)]
	private struct ModuleIoInfoListHeader
	{
		public int nIoClass;
		public int nNum;
		public IntPtr pstModuIoInfo;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
		public uint[] nReserved;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct ModuleIoInfoItem
	{
		public int nDataType;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szParamName;
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 128)]
		public byte[] szParamType;
		public int nNum;
		public IntPtr pstCombInfo;
	}

	/// <summary>
	/// 登记模块输入/输出端口信息。
	/// 原件由平台服务端保存该表并据此生成动态端口与显示对象；本产品端口来自包内声明（GetModuInput/OutputIOInfo），
	/// 这里只需接受并记录，调用方随后会用它自己的托管列表建立动态 IO。若不接受，连接后的显示对象不会生成，
	/// 表现为参数页「输入源」下拉为空。
	/// </summary>
	internal static int SetModuleIoInfo(uint moduleId, int ioClass, IntPtr pstModuInfo)
	{
		if (pstModuInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		ModuleIoInfoListHeader header = Marshal.PtrToStructure<ModuleIoInfoListHeader>(pstModuInfo);
		int cls = header.nIoClass == 0 ? ioClass : header.nIoClass;
		List<string> names = new List<string>(Math.Max(header.nNum, 0));
		if (header.pstModuIoInfo != IntPtr.Zero && header.nNum > 0)
		{
			int size = Marshal.SizeOf<ModuleIoInfoItem>();
			for (int i = 0; i < header.nNum; i++)
			{
				IntPtr itemPtr = IntPtr.Add(header.pstModuIoInfo, i * size);
				ModuleIoInfoItem item = Marshal.PtrToStructure<ModuleIoInfoItem>(itemPtr);
				names.Add(ReadFixedName(item.szParamName));
			}
		}
		ModuleIoRegistry[moduleId + ":" + cls] = names;
		return Ok;
	}

	/// <summary>
	/// 查询端口是否被订阅。本产品的输入绑定由 <c>SevModule.Subscribe</c> 的 RelateIO 承担，
	/// 端口级订阅表不参与数据传递；返回空表（指针保持 Zero），调用方按「无订阅」处理，撤销/重做会重放它自己的快照。
	/// </summary>
	internal static int QueryIoBeSubscribed(uint moduleId, IntPtr pstIOSubInfoList)
	{
		return Ok;
	}

	/// <summary>
	/// 已登记的结果订阅（原厂由平台服务端维护；本产品同进程内保存，供诊断与后续结果分发使用）。
	///
	/// 说明：本产品的模块输入数据由 <c>SevModule.Subscribe</c> 建立端口级关联（RelateIO）后直接传递，
	/// 结果页按模块 ID 读取自身结果，因此这里不需要像原厂那样跨进程转发结果；
	/// 但订阅关系必须被接受并记录，否则连接流程会因原生入口未实现而失败。
	/// </summary>
	internal static readonly List<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO> ResultSubscriptions = new List<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>();

	internal static int SubscribeResult(IntPtr pstSubscribeInfo)
	{
		if (pstSubscribeInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO info =
			Marshal.PtrToStructure<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(pstSubscribeInfo);
		ResultSubscriptions.Add(info);
		return Ok;
	}

	internal static int UnsubscribeResult(IntPtr pstSubscribeInfo)
	{
		if (pstSubscribeInfo == IntPtr.Zero)
		{
			return ParamNotExist;
		}
		ImvsSdkDefine.IMVS_SUBSCRIBE_INFO info =
			Marshal.PtrToStructure<ImvsSdkDefine.IMVS_SUBSCRIBE_INFO>(pstSubscribeInfo);
		if (info.strSubInput != null && info.strPubOutput != null)
		{
			ResultSubscriptions.RemoveAll(x => x.nSubModuleID == info.nSubModuleID
				&& x.nPubModuleID == info.nPubModuleID);
		}
		return Ok;
	}

	internal static int GetBinaryLength(uint moduleId, ref ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO info)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		byte[] data;
		if (!backend.TryGetBinaryParam(moduleId, ReadFixedName(info.strName), out data) || data == null)
		{
			return ParamNotExist;
		}
		info.nBinaryLength = (uint)data.Length;
		return Ok;
	}

	internal static int GetBinaryData(uint moduleId, ref ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO info)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		byte[] data;
		if (!backend.TryGetBinaryParam(moduleId, ReadFixedName(info.strName), out data) || data == null)
		{
			return ParamNotExist;
		}
		if (data.Length > info.nBinaryDataMallocSize)
		{
			// 调用方应先经 IMVS_GetBinaryLength 申请容量；容量不足属于调用方用法错误，直接报错不截断。
			throw new InvalidOperationException($"二进制参数 {ReadFixedName(info.strName)} 长度 {data.Length} 超过调用方缓冲 {info.nBinaryDataMallocSize}");
		}
		if (data.Length != 0 && info.pBinaryData != IntPtr.Zero)
		{
			Marshal.Copy(data, 0, info.pBinaryData, data.Length);
		}
		info.nBinaryLength = (uint)data.Length;
		return Ok;
	}

	private static string ReadFixedName(byte[] buffer)
	{
		if (buffer == null)
		{
			return string.Empty;
		}
		return Encoding.UTF8.GetString(buffer).TrimEnd('\0');
	}

	/// <summary>
	/// 执行一次流程：驱动托管执行器后上报「空闲 + 执行是否正常」工作状态，
	/// 让 ProcessManager 的运行等待标志与 SevSolution 的流程状态都走原有回调链路。
	/// 模块执行失败按「执行异常」上报（流程 NG），不再抛到全局异常框。
	/// </summary>
	internal static int ExecuteProcedure(uint processId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		bool isNormal;
		uint executeCount;
		if (!backend.TryExecuteProcedure(processId, out isNormal, out executeCount))
		{
			return ParamNotExist;
		}
		ReportIdle(processId, isNormal, executeCount);
		return Ok;
	}

	/// <summary>执行单个模块（原厂 IMVS_SelfExecuteOneModule）。</summary>
	internal static int ExecuteModule(uint moduleId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		if (!backend.TryExecuteModule(moduleId))
		{
			return ParamNotExist;
		}
		return Ok;
	}

	/// <summary>
	/// 执行方案内每个流程一次（原厂 IMVS_ExecuteOnce4GlobalScript）。
	/// 单个流程按 NG 结束不算接口失败：原厂此时返回成功、由工作状态回传 NG。
	/// </summary>
	internal static int ExecuteSolutionOnce()
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		bool isNormal;
		if (!backend.TryExecuteSolutionOnce(out isNormal))
		{
			return ParamNotExist;
		}
		return Ok;
	}

	/// <summary>开启方案级连续运行（原厂 IMVS_ContinousRunStart4GlobalScript）。</summary>
	internal static int StartSolutionContinuous()
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryStartSolutionContinuous() ? Ok : ParamNotExist;
	}

	/// <summary>停止方案级连续运行（原厂 IMVS_StopExecute4GlobalScript）。</summary>
	internal static int StopSolutionContinuous(uint waitMilliseconds)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryStopSolutionContinuous(waitMilliseconds) ? Ok : ParamNotExist;
	}

	/// <summary>设置方案级连续运行间隔（原厂 IMVS_SetContinousRunInterval）。</summary>
	internal static int SetSolutionContinuousInterval(uint milliseconds)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TrySetSolutionContinuousInterval(milliseconds) ? Ok : ParamNotExist;
	}

	/// <summary>开启单个流程的连续运行（原厂 IMVS_PF_ContinousExecute_V30）。</summary>
	internal static int StartProcedureContinuous(uint processId)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryStartProcedureContinuous(processId) ? Ok : ParamNotExist;
	}

	/// <summary>停止单个流程的连续运行（原厂 IMVS_PF_StopExecute_V30，等待时间单位毫秒）。</summary>
	internal static int StopProcedureContinuous(uint processId, uint waitMilliseconds)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TryStopProcedureContinuous(processId, waitMilliseconds) ? Ok : ParamNotExist;
	}

	/// <summary>设置流程连续运行间隔（原厂 IMVS_PF_SetContinousExecuteInterval_V30）。</summary>
	internal static int SetProcedureContinuousInterval(uint processId, uint milliseconds)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		return backend.TrySetProcedureContinuousInterval(processId, milliseconds) ? Ok : ParamNotExist;
	}

	/// <summary>读流程连续运行间隔（原厂 IMVS_PF_GetProcContinousRunInterval）。</summary>
	internal static int GetProcedureContinuousInterval(uint processId, ref uint milliseconds)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		uint value;
		if (!backend.TryGetProcedureContinuousInterval(processId, out value))
		{
			return ParamNotExist;
		}
		milliseconds = value;
		return Ok;
	}

	/// <summary>
	/// 取错误码文案（原厂 IMVS_PF_GetErrorMsg）：调用方用 PtrToStringAnsi 读取且不释放返回值，
	/// 因此按错误码缓存一块非托管字符串（进程内复用，避免每次调用泄漏）。
	/// </summary>
	internal static IntPtr GetErrorMsg(int errorCode)
	{
		lock (SyncRoot)
		{
			if (ErrorMessages.TryGetValue(errorCode, out IntPtr cached))
			{
				return cached;
			}
			string text = SunEyeVision.ErrorCode.ErrorCodeInfo.GetErrorInfo(errorCode);
			IntPtr pointer = Marshal.StringToHGlobalAnsi(text ?? string.Empty);
			ErrorMessages[errorCode] = pointer;
			return pointer;
		}
	}

	/// <summary>
	/// 上报流程空闲状态。
	/// <paramref name="executeCount"/> 必须是本次执行的次数：渲染侧用它与模块写端口时的计数比对
	/// （ModuleResultView 在 nWorkStatus==0 时按该计数触发缓存交换），给错会导致画面不刷新。
	/// </summary>
	private static void ReportIdle(uint processId, bool isNormal = true, uint executeCount = 0)
	{
		ImvsSdkDefine.IMVS_MODULE_WORK_STAUS status = new ImvsSdkDefine.IMVS_MODULE_WORK_STAUS
		{
			nWorkStatus = 0u,
			nProcessID = processId,
			nIsTimeValid = 0u,
			fProcessTime = 0f,
			nExecuteCount = executeCount,
			strReCommand = new byte[16],
			nIsExecuteNormal = isNormal ? 1u : 0u,
			nReserved = new uint[3]
		};
		CSevObjectBase.RaiseWorkStatus(status);
	}

	/// <summary>释放平台返回的动态内存：本产品的数据块都由本类在非托管堆分配，统一按 HGlobal 释放。</summary>
	internal static int ReleaseDynamicMemory(IntPtr pData)
	{
		if (pData != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(pData);
		}
		return Ok;
	}

	private static byte[] CopyFixed(byte[] source, int size)	{
		byte[] array = new byte[size];
		if (source == null)
		{
			return array;
		}
		Array.Copy(source, array, Math.Min(source.Length, size));
		return array;
	}

	/// <summary>本产品不存在「被其它客户端接管」的场景，固定返回未接管。</summary>
	internal static int GetTakeoverStatus(ref ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO info)
	{
		info.nTakeoverStatus = 0u;
		info.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>平台概要信息：无方案、无密码。</summary>
	internal static int GetPlatformDetailedInfo(ref ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO info)
	{
		info.strSolutionPath = Fill(string.Empty, 780);
		info.strPassWord = Fill(string.Empty, 32);
		info.nReserved = new uint[4];
		return Ok;
	}

	internal static int FillVersionInfo(ref uint year, ref uint month, ref uint day)
	{
		year = 4u;
		month = 4u;
		day = 0u;
		return Ok;
	}

	/// <summary>本产品不启用「平台侧自动加载上次方案」，固定返回不自动加载。</summary>
	internal static int GetAutoLoadSolution(ref ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO info)
	{
		info.nIfAutoLoad = 0u;
		info.strSolutionPath = Fill(string.Empty, 780);
		info.strPassWord = Fill(string.Empty, 32);
		info.nExecuteStatus = 0u;
		info.nReserved = new uint[4];
		return Ok;
	}

	/// <summary>本产品不使用硬件加密狗，固定上报「无授权狗」。</summary>
	internal static int GetDongleInfo(ref ImvsSdkDefine.IMVS_DONGLE_INFO info)
	{
		info.nDongleStatus = 0;
		info.strDongleType = Fill(string.Empty, 16);
		info.nCameraNum = 0;
		info.nRemainTime = 0;
		info.nDongleSeries = 0;
		info.strDongleSerialNo = Fill(string.Empty, 16);
		// 授权语言种类：原厂按狗给出（0=仅中文，1=多语言）。本产品不接狗，
		// 按既有「不实现狗即不做授权限制」口径报多语言可用，否则帮助菜单会被
		// MainWindowData.DoChangeLanguage(0) 隐藏语言切换并强制回中文。
		info.nSoftLanguage = 1;
		info.nReserved = new uint[3];
		return Ok;
	}

	/// <summary>
	/// 填充模块端口声明：按调用方约定在非托管堆上分配 IMVS_MODULE_IO_INFO_LIST 并写回指针，
	/// 由调用方读完结构后自行 Marshal.FreeHGlobal（原厂同样由服务端分配、客户端释放）。
	/// 模块存在但没有端口声明时返回 0 项、指针留空，调用方据此得到 null 而不是伪造端口。
	/// </summary>
	internal static int FillModuleIOInfo(uint moduleId, int ioClass, ref IntPtr pstModuIOInfo)
	{
		ISevPlatformHostBackend backend = SevPlatformHostBackend.Current;
		if (backend == null)
		{
			return Retryable;
		}
		IList<SevModuleIoPort> ports = backend.GetModuleIoPorts(moduleId, ioClass);
		if (ports == null)
		{
			return Retryable;
		}
		pstModuIOInfo = IntPtr.Zero;
		if (ports.Count == 0)
		{
			return Ok;
		}
		ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST
		{
			nIoClass = ioClass,
			nNum = ports.Count,
			pstModuIoInfo = PackPortArray(ports),
			nReserved = new uint[4]
		};
		IntPtr buffer = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO_LIST)));
		Marshal.StructureToPtr(list, buffer, false);
		// 所有权转移：数组指针已写进非托管结构，由调用方读完释放。
		// 不清空的话，托管侧 IMVS_MODULE_IO_INFO_LIST 的终结器会再释放一次，造成堆损坏。
		list.pstModuIoInfo = IntPtr.Zero;
		pstModuIOInfo = buffer;
		return Ok;
	}

	/// <summary>把端口声明数组打进非托管堆；组合端口的子项递归分配，读取方按 nNum 逐项读取。</summary>
	private static IntPtr PackPortArray(IList<SevModuleIoPort> ports)
	{
		int unit = Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_IO_INFO));
		IntPtr array = Marshal.AllocHGlobal(unit * ports.Count);
		for (int i = 0; i < ports.Count; i++)
		{
			SevModuleIoPort port = ports[i];
			ImvsSdkDefine.IMVS_MODULE_IO_INFO info = new ImvsSdkDefine.IMVS_MODULE_IO_INFO
			{
				nDataType = port.IsCombination ? 2 : 1,
				szParamName = Fill(port.Name ?? string.Empty, 128),
				szParamType = Fill(port.TypeName ?? string.Empty, 128),
				szExtraData = Fill(port.ExtraData ?? string.Empty, 512),
				nNum = port.Children.Count,
				pstCombInfo = port.Children.Count == 0 ? IntPtr.Zero : PackPortArray(port.Children)
			};
			Marshal.StructureToPtr(info, array + i * unit, false);
		}
		return array;
	}

	private static byte[] Fill(string value, int size)
	{
		byte[] array = new byte[size];
		if (string.IsNullOrEmpty(value))
		{
			return array;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		int copy = Math.Min(bytes.Length, size - 1);
		Array.Copy(bytes, array, copy);
		return array;
	}
}
