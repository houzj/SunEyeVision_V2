using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 脚本侧平台 API 门面（原厂 <c>iMVS_6000PlatformSDKCS.ImvsPlatformSDK_API</c>）。
///
/// 原厂这类方法逐个 P/Invoke 到 <c>iMVS-6000PlatformSDK.dll</c>，由原生层把请求转给服务端；
/// 本产品没有原生层，这里直接调用本方托管 seam（<see cref="SevPlatformHost"/> / <see cref="NativeMethods"/>），
/// 输入输出结构保持原厂形状，调用方（脚本宿主）无需改写。
/// </summary>
public static class ImvsPlatformSDK_API
{
	/// <summary>注册平台输出信息回调（原厂 IMVS_PF_RegisterResultCallBack_P）。</summary>
	public static int IMVS_PF_RegisterResultCallBack_P_CS(IntPtr handle, delegateOutputCallBack pOutputCallBack, IntPtr pUser)
	{
		// 原厂这条是 PF 层结果回调（FUN_18061bd80），与平台消息回调（FUN_180663360）
		// 分属不同槽位（05254 / 05311 取证）；落到独立槽位，不得覆盖平台消息回调。
		return NativeMethods.IMVS_RegisterOutputPlatformResultCallBack(handle, pOutputCallBack, pUser);
	}

	/// <summary>V32 回调的托管包装：委托类型不同，需保持引用避免被回收。</summary>
	private static delegateOutputCallBack _v32Callback;

	/// <summary>
	/// 注册 V32 平台输出信息回调（原厂 IMVS_PF_RegisterResultCallBack_V32_P）。
	/// 脚本侧委托是 <c>delegateResExportCallBack</c>，平台侧注册表是 <c>delegateOutputCallBack</c>，
	/// 两者参数形状一致，这里做一次包装转换（原厂 PF 与托管 SDK 本就是两套门面）。
	/// </summary>
	public static int IMVS_PF_RegisterResultCallBack_V32_P_CS(IntPtr handle, delegateResExportCallBack pOutputCallBack, IntPtr pUser, uint nStopDicWay)
	{
		if (pOutputCallBack == null)
		{
			_v32Callback = null;
			return NativeMethods.IMVS_RegisterOutputPlatformInfoCallBack_V32(handle, null, pUser);
		}
		_v32Callback = (info, user) => pOutputCallBack(info, user);
		return NativeMethods.IMVS_RegisterOutputPlatformInfoCallBack_V32(handle, _v32Callback, pUser);
	}

	/// <summary>错误码文案（原厂 IMVS_PF_GetErrorMsg）。</summary>
	public static string IMVS_PF_GetErrorMsg_CS(int nErrorCode)
	{
		IntPtr pointer = SevPlatformHost.GetErrorMsg(nErrorCode);
		return pointer == IntPtr.Zero ? string.Empty : Marshal.PtrToStringAnsi(pointer);
	}

	/// <summary>方案级执行一次（原厂 IMVS_PF_ExecuteOnce）。</summary>
	public static int IMVS_PF_ExecuteOnce_CS(IntPtr handle, string strCommand)
	{
		return SevPlatformHost.ExecuteAllProcedures();
	}

	/// <summary>单流程执行一次（原厂 IMVS_PF_ExecuteOnce_V30）。</summary>
	public static int IMVS_PF_ExecuteOnce_V30_CS(IntPtr handle, uint nProcessID, string strCommand)
	{
		return SevPlatformHost.ExecuteProcedure(nProcessID);
	}

	/// <summary>方案级连续执行（原厂 IMVS_PF_ContinousExecute）。</summary>
	public static int IMVS_PF_ContinousExecute_CS(IntPtr handle)
	{
		return SevPlatformHost.ContinousRunStartAll(0u);
	}

	/// <summary>单流程连续执行（原厂 IMVS_PF_ContinousExecute_V30）。</summary>
	public static int IMVS_PF_ContinousExecute_V30_CS(IntPtr handle, uint nProcessID)
	{
		return SevPlatformHost.ContinousRunStart(nProcessID, 0u);
	}

	/// <summary>停止全部流程（原厂 IMVS_PF_StopExecute）。</summary>
	public static int IMVS_PF_StopExecute_CS(IntPtr handle, uint nWaitTime)
	{
		return SevPlatformHost.StopExecuteAll(nWaitTime);
	}

	/// <summary>停止单个流程（原厂 IMVS_PF_StopExecute_V30）。</summary>
	public static int IMVS_PF_StopExecute_V30_CS(IntPtr handle, uint nProcessID, uint nWaitTime)
	{
		return SevPlatformHost.StopExecute(nProcessID, nWaitTime);
	}

	/// <summary>
	/// 全部流程列表（原厂 IMVS_PF_GetAllProcessList）。
	/// 本方后端填的是普通 <see cref="ImvsSdkDefine.IMVS_PROCESS_INFO_LIST"/>，
	/// 这里逐项转成 PF 结构（ID + 名称），字段名差异见两个结构定义。
	/// </summary>
	public static int IMVS_PF_GetAllProcessList_CS(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO_LIST pstProcessInfoList)
	{
		int bufferSize = Marshal.SizeOf<ImvsSdkDefine.IMVS_PROCESS_INFO_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(bufferSize);
		try
		{
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST initial = new ImvsSdkDefine.IMVS_PROCESS_INFO_LIST
			{
				nNum = 0u,
				astProcessInfo = new ImvsSdkDefine.IMVS_PROCESS_INFO[1000],
				nReserved = new uint[4]
			};
			for (int i = 0; i < initial.astProcessInfo.Length; i++)
			{
				// ByValArray 为 null 时 StructureToPtr 会抛异常，必须先分配定长数组。
				initial.astProcessInfo[i].strProcName = new byte[64];
				initial.astProcessInfo[i].strProcGUID = new byte[256];
				initial.astProcessInfo[i].nReserved = new uint[4];
			}
			Marshal.StructureToPtr(initial, buffer, false);
			int result = SevPlatformHost.GetAllProcessList(buffer);
			if (result != 0)
			{
				return result;
			}
			ImvsSdkDefine.IMVS_PROCESS_INFO_LIST normal =
				Marshal.PtrToStructure<ImvsSdkDefine.IMVS_PROCESS_INFO_LIST>(buffer);
			uint count = Math.Min(normal.nNum, 1000u);
			ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO_LIST converted = new ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO_LIST
			{
				nNum = count,
				astProcessInfo = new ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO[1000],
				nReserved = new uint[4]
			};
			int pfSize = Marshal.SizeOf<ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO>();
			for (int i = 0; i < count; i++)
			{
				IntPtr item = Marshal.AllocHGlobal(pfSize);
				try
				{
					ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO pf = new ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO
					{
						nProcessID = normal.astProcessInfo[i].nProcID,
						nReserved = new uint[4]
					};
					Marshal.StructureToPtr(pf, item, false);
					// PF 结构的 pProcessName 是 private 定长数组，位于 nProcessID（4 字节）之后。
					byte[] name = normal.astProcessInfo[i].strProcName ?? new byte[64];
					Marshal.Copy(name, 0, IntPtr.Add(item, 4), Math.Min(name.Length, 64));
					converted.astProcessInfo[i] = Marshal.PtrToStructure<ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO>(item);
				}
				finally
				{
					Marshal.FreeHGlobal(item);
				}
			}
			pstProcessInfoList = converted;
			return 0;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>读模块参数（原厂 IMVS_PF_GetParamValue）。</summary>
	public static int IMVS_PF_GetParamValue_CS(IntPtr handle, uint nModuleID, string strName, uint nStrValueSize, ref string strValue)
	{
		IntPtr buffer = Marshal.AllocHGlobal((int)nStrValueSize);
		try
		{
			for (int i = 0; i < nStrValueSize; i++)
			{
				Marshal.WriteByte(buffer, i, 0);
			}
			int result = SevPlatformHost.GetParamValue(nModuleID, strName, nStrValueSize, buffer);
			if (result == 0)
			{
				strValue = Marshal.PtrToStringAnsi(buffer);
			}
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>写模块参数（原厂 IMVS_PF_SetParamValue）。</summary>
	public static int IMVS_PF_SetParamValue_CS(IntPtr handle, uint nModuleID, string strName, string strValue)
	{
		return SevPlatformHost.SetParamValue(nModuleID, strName, strValue);
	}

	/// <summary>
	/// 二进制数据下发（原厂 IMVS_PF_SetBinaryData）。
	/// <para>
	/// 原厂证据：入口 <c>05293_180644860_IMVS_PF_SetBinaryData.c:12-14</c>（handle 为空 →
	/// <c>0xE0000006</c>），核心 <c>04994_1806318f0_FUN_1806318f0.c</c>
	/// <c>CClientManager::PF_SetBinaryData</c>：通信设备分支（<c>nModuleType != 0</c>）按
	/// <c>nDataType</c> 1/2/3/4 拼 <c>WriteString-/WriteInt-/WriteFloat-/WriteBytes-%d#%d</c>
	/// 并硬编码模块 11000（<c>:115/117,142/144,169/171,209/211</c>）经
	/// <c>SM_SetBinaryData</c> 下发；普通分支用 <c>strParamName</c> + 自带模块 ID（<c>:73,92</c>）；
	/// 数据/长度为 0 或类型非 1..4 抛 <c>0xE0000001</c>（<c>:53-64,93-104,189-200</c>）。
	/// </para>
	/// <para>
	/// 本产品同一条缝：模块 11000 与网关引擎同进程，后端
	/// <c>SevCorePlatformBackend.SetBinaryParam</c> 见到 <c>WriteXxx-</c> 键即落
	/// <c>SevGatewayEngine.WriteCommKey</c>；故这里按原厂拼键后复用非 PF 二进制参数入口，
	/// 不新造网关命令、不伪造成功。
	/// </para>
	/// </summary>
	public static int IMVS_PF_SetBinaryData_CS(IntPtr handle, ImvsSdkPFDefine.IMVS_PF_SET_BINARY_DATA_INFO stBinaryDataInfo)
	{
		const int InvalidParam = unchecked((int)0xE0000001);
		const int InvalidHandle = unchecked((int)0xE0000006);
		if (handle == IntPtr.Zero)
		{
			return InvalidHandle;
		}

		uint moduleId;
		string name;
		IntPtr data;
		uint length;
		if (stBinaryDataInfo.nModuleType != 0)
		{
			// 通信设备分支：键 = WriteXxx-{设备}#{地址}，模块恒为 11000（04994:51-227）。
			ImvsSdkPFDefine.IMVS_PF_COMM_BINARY_DATA_INFO comm = stBinaryDataInfo.stCommBinaryData;
			data = comm.pData;
			length = comm.nDataLenth;
			if (data == IntPtr.Zero || length == 0)
			{
				return InvalidParam;
			}
			string prefix;
			switch (comm.nDataType)
			{
				case 1:
					prefix = "WriteString-";
					break;
				case 2:
					prefix = "WriteInt-";
					break;
				case 3:
					prefix = "WriteFloat-";
					break;
				case 4:
					prefix = "WriteBytes-";
					break;
				default:
					return InvalidParam;
			}
			name = string.Concat(prefix,
				comm.nDeviceId.ToString(CultureInfo.InvariantCulture), "#",
				comm.nAddressId.ToString(CultureInfo.InvariantCulture));
			moduleId = 11000u;
		}
		else
		{
			// 普通二进制参数分支：键、模块、缓冲都取 stNormalBinaryData（04994:91-90）。
			ImvsSdkPFDefine.IMVS_PF_NORMAL_BINARY_DATA_INFO normal = stBinaryDataInfo.stNormalBinaryData;
			data = normal.pData;
			length = normal.nDataLenth;
			if (data == IntPtr.Zero || length == 0)
			{
				return InvalidParam;
			}
			name = normal.strParamName;
			moduleId = normal.nModuleID;
		}
		if (string.IsNullOrEmpty(name))
		{
			return InvalidParam;
		}

		byte[] nameBuffer = new byte[256];
		byte[] nameBytes = Encoding.UTF8.GetBytes(name);
		if (nameBytes.Length >= nameBuffer.Length)
		{
			return InvalidParam;
		}
		Array.Copy(nameBytes, nameBuffer, nameBytes.Length);
		ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO info = new ImvsSdkDefine.IMVS_SET_BINARY_DATA_INFO
		{
			strName = nameBuffer,
			pBinaryData = data,
			nBinaryLenth = length,
			nReserved = new uint[4]
		};
		return NativeMethods.IMVS_SetBinaryData(handle, moduleId, ref info, stBinaryDataInfo.nRecvWaitTime);
	}

	#region 变体入口门面（取证台账 2026-12-16 §四：64 条"变体可补门面"）

	// 门面签名一律照原厂头文件（本机 SDK Development\V4.x\Includes）原样取，C++→C# 映射：
	// int→int、unsigned int→uint、const char*→string、void*/对象指针→IntPtr、
	// 结构体指针→对应 Sev 结构体 ref、回调→仓库委托。实现只调台账给出的本仓 seam，
	// 不接原厂 DLL、不自研逻辑。参数确实对不上的留 NotImplementedException 并注明核对。
	private const string ParamMismatch = "待补证：签名/实现参数不匹配，需核对";

	private static byte[] Utf8Fixed(string value, int size)
	{
		byte[] buffer = new byte[size];
		if (!string.IsNullOrEmpty(value))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(value);
			Array.Copy(bytes, buffer, Math.Min(bytes.Length, size));
		}
		return buffer;
	}

	private static string Utf8Text(byte[] value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		int length = Array.IndexOf(value, (byte)0);
		if (length < 0)
		{
			length = value.Length;
		}
		return Encoding.UTF8.GetString(value, 0, length);
	}

	private static ImvsSdkDefine.IMVS_MODULE_INFO_LIST NewNormalModuleList()
	{
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST list = new ImvsSdkDefine.IMVS_MODULE_INFO_LIST
		{
			nNum = 0u,
			astModuleInfo = new ImvsSdkDefine.IMVS_MODULE_INFO[2064],
			nReserved = new uint[4]
		};
		for (int i = 0; i < list.astModuleInfo.Length; i++)
		{
			list.astModuleInfo[i].strDisplayName = new byte[256];
			list.astModuleInfo[i].strModuleName = new byte[64];
			list.astModuleInfo[i].strModuleGUID = new byte[256];
			list.astModuleInfo[i].nReserved = new uint[4];
		}
		return list;
	}

	private static ImvsSdkDefine.IMVS_MODULE_PARAM_LIST NewNormalParamList()
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST list = new ImvsSdkDefine.IMVS_MODULE_PARAM_LIST
		{
			nParamNum = 0u,
			stModuleParamList = new ImvsSdkDefine.IMVS_MODULE_PARAM[128],
			nReserved = new uint[4]
		};
		for (int i = 0; i < list.stModuleParamList.Length; i++)
		{
			list.stModuleParamList[i].strParamName = new byte[128];
			list.stModuleParamList[i].strParamValue = new byte[512];
			list.stModuleParamList[i].nReserved = new uint[4];
		}
		return list;
	}

	// 本仓后端写 IMVS_MODULE_INFO_LIST（nNodeID/字节数组名），原厂 PF 面是 IMVS_PF_MODULE_INFO_LIST
	// （nModuleID/私有字节名）；逐字段转，不改后端、不接原厂 DLL。
	private static ImvsSdkPFDefine.IMVS_PF_MODULE_INFO_LIST PfModuleList(ImvsSdkDefine.IMVS_MODULE_INFO_LIST normal)
	{
		int itemSize = Marshal.SizeOf<ImvsSdkPFDefine.IMVS_PF_MODULE_INFO>();
		int listSize = Marshal.SizeOf<ImvsSdkPFDefine.IMVS_PF_MODULE_INFO_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(listSize);
		try
		{
			Marshal.Copy(new byte[listSize], 0, buffer, listSize);
			Marshal.WriteInt32(buffer, 0, unchecked((int)normal.nNum));
			uint count = Math.Min(normal.nNum, 2064u);
			for (int i = 0; i < count; i++)
			{
				ImvsSdkDefine.IMVS_MODULE_INFO src = normal.astModuleInfo[i];
				IntPtr item = IntPtr.Add(buffer, 4 + i * itemSize);
				Marshal.WriteInt32(item, 0, unchecked((int)src.nNodeID));
				Marshal.WriteInt32(item, 4, unchecked((int)src.nProcessID));
				byte[] display = src.strDisplayName ?? new byte[256];
				Marshal.Copy(display, 0, IntPtr.Add(item, 8), Math.Min(display.Length, 256));
				byte[] module = src.strModuleName ?? new byte[64];
				Marshal.Copy(module, 0, IntPtr.Add(item, 264), Math.Min(module.Length, 64));
			}
			return Marshal.PtrToStructure<ImvsSdkPFDefine.IMVS_PF_MODULE_INFO_LIST>(buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	private static ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST PfParamList(ImvsSdkDefine.IMVS_MODULE_PARAM_LIST normal)
	{
		ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST list = new ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST
		{
			nParamNum = normal.nParamNum,
			stModuleParamList = new ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM[128],
			nReserved = new uint[4]
		};
		uint count = Math.Min(normal.nParamNum, 128u);
		for (int i = 0; i < count; i++)
		{
			ImvsSdkDefine.IMVS_MODULE_PARAM src = normal.stModuleParamList[i];
			list.stModuleParamList[i] = new ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM
			{
				strParamName = Utf8Text(src.strParamName),
				strParamValue = Utf8Text(src.strParamValue),
				nReserved = new uint[16]
			};
		}
		return list;
	}

	private static ImvsSdkDefine.IMVS_MODULE_PARAM_LIST NormalParamList(ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST pf)
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST list = NewNormalParamList();
		list.nParamNum = pf.nParamNum;
		uint count = Math.Min(pf.nParamNum, 128u);
		for (int i = 0; i < count; i++)
		{
			ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM src = pf.stModuleParamList[i];
			list.stModuleParamList[i] = new ImvsSdkDefine.IMVS_MODULE_PARAM
			{
				strParamName = Utf8Fixed(src.strParamName, 128),
				strParamValue = Utf8Fixed(src.strParamValue, 512),
				nReserved = new uint[4]
			};
		}
		return list;
	}

	private static ImvsSdkPFDefine.IMVS_PF_SOLUTION_VERSION_INFO PfVersionInfo(ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO normal)
	{
		int size = Marshal.SizeOf<ImvsSdkPFDefine.IMVS_PF_SOLUTION_VERSION_INFO>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.Copy(new byte[size], 0, buffer, size);
			Marshal.Copy(Utf8Fixed(normal.strTargetSolutionInfo, 32), 0, buffer, 32);
			Marshal.Copy(Utf8Fixed(normal.strCurrentSolutionInfo, 32), 0, IntPtr.Add(buffer, 32), 32);
			return Marshal.PtrToStructure<ImvsSdkPFDefine.IMVS_PF_SOLUTION_VERSION_INFO>(buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	private static ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INPUT NormalImportInput(ImvsSdkPFDefine.IMVS_PF_IMPORT_MODULE_DATA_INPUT pf)
	{
		// 两个命名空间的 IMVS_PF_IMPORT_MODULE_DATA 字段同形，逐项拷贝（不能直接强转数组）。
		ImvsSdkDefine.IMVS_PF_IMPORT_MODULE_DATA[] items = new ImvsSdkDefine.IMVS_PF_IMPORT_MODULE_DATA[16];
		ImvsSdkPFDefine.IMVS_PF_IMPORT_MODULE_DATA[] source = pf.stImportModuData;
		for (int i = 0; i < items.Length; i++)
		{
			if (source != null && i < source.Length)
			{
				items[i] = new ImvsSdkDefine.IMVS_PF_IMPORT_MODULE_DATA
				{
					pData = source[i].pData,
					nDataLen = source[i].nDataLen,
					nReserved = source[i].nReserved ?? new uint[4]
				};
			}
			else
			{
				items[i].nReserved = new uint[4];
			}
		}
		return new ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INPUT
		{
			nModuleID = pf.nModuleID,
			nDataType = pf.nDataType,
			nDataNum = pf.nDataNum,
			stImportModuData = items,
			nRecvTimeout = pf.nRecvTimeout,
			nReserved = pf.nReserved ?? new uint[3]
		};
	}

	private static ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST NormalCameraList(ImvsSdkPFDefine.IMVS_PF_CAMERA_PIC_INFO_LIST pf)
	{
		ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST list = new ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST
		{
			nNum = pf.nNum,
			stCamPicInfoList = new ImvsSdkDefine.IMVS_CAMERA_PIC_INFO[256],
			nTimeout = pf.nTimeout,
			nIsAllModuRun = 0,
			nReserved = new uint[3]
		};
		int count = Math.Min(pf.nNum, 256);
		for (int i = 0; i < count; i++)
		{
			list.stCamPicInfoList[i] = new ImvsSdkDefine.IMVS_CAMERA_PIC_INFO
			{
				nCameraId = pf.stCamPicInfoList[i].nCameraId,
				szLocalPicPath = Utf8Fixed(pf.stCamPicInfoList[i].szLocalPicPath, 780)
			};
		}
		return list;
	}

	private static ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO NormalBinaryInfo(ImvsSdkPFDefine.IMVS_PF_GET_BINARY_DATA_INFO pf)
	{
		return new ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO
		{
			strName = Utf8Fixed(pf.strParamName, 256),
			nBinaryDataMallocSize = pf.nMallocSize,
			pBinaryData = pf.pBinaryData,
			nBinaryLength = pf.nDataLen,
			nReserved = new uint[4]
		};
	}

	private static ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO NormalBinaryLenInfo(ImvsSdkPFDefine.IMVS_PF_GET_BINARY_DATA_LEN_INFO pf)
	{
		return new ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO
		{
			strName = Utf8Fixed(pf.strParamName, 256),
			nBinaryLength = pf.nDataLength,
			nReserved = new uint[4]
		};
	}

	// ---- IVmSolution.h / IVmGroup.h / IVmProcedure.h 工具实例入口 ----

	/// <summary>原厂 CreateSolutionInstance（IVmSolution.h:265）：返回本仓建句柄给出的实例指针。</summary>
	public static IntPtr CreateSolutionInstance(IntPtr pCtrlHandle)
	{
		SevPlatformHost.CreateHandle(out IntPtr handle);
		return handle;
	}

	/// <summary>原厂 DestroySolutionInstance（IVmSolution.h:271）。</summary>
	public static void DestroySolutionInstance(IntPtr pToolInstance)
	{
		NativeMethods.IMVS_DestroyHandle(pToolInstance);
	}

	/// <summary>原厂 GetSolutionExistedInstance（IVmSolution.h:268）。</summary>
	public static IntPtr GetSolutionExistedInstance()
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 DisposeResource（IVmSolution.h:280）。</summary>
	public static void DisposeResource()
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 LoadGroup（IVmGroup.h:493）。</summary>
	public static IntPtr LoadGroup(string strGroPath, string strPassword)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 LoadIndependentGroup（IVmGroup.h:497）。</summary>
	public static IntPtr LoadIndependentGroup(string strGroPath, string strPassword)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 GetGroupByCtrl（IVmGroup.h:499）。</summary>
	public static IntPtr GetGroupByCtrl(IntPtr pCtrlInfo)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 DestroyGroupInstance（IVmGroup.h:501）。</summary>
	public static void DestroyGroupInstance(IntPtr pToolInstance)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 LoadProcedure（IVmProcedure.h:531）。</summary>
	public static IntPtr LoadProcedure(string strPrcPath, string strPassword, bool bIsOverrideGlobal)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 DestroyProcedureInstance（IVmProcedure.h:533）。</summary>
	public static void DestroyProcedureInstance(IntPtr pToolInstance)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	// ---- iMVS-6000PlatformSDKC.h 平台平面入口 ----

	/// <summary>原厂 IMVS_PF_CheckPassword（iMVS-6000PlatformSDKC.h:627）。</summary>
	public static int IMVS_PF_CheckPassword(IntPtr handle, string strPath, out uint pnHasPwd)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 IMVS_PF_CheckPassword_U（iMVS-6000PlatformSDKC.h:648）。</summary>
	public static int IMVS_PF_CheckPassword_U(IntPtr handle, string strPath, out uint pnHasPwd)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 IMVS_PF_CloseSolution（iMVS-6000PlatformSDKC.h:606）。</summary>
	public static int IMVS_PF_CloseSolution(IntPtr handle)
	{
		return NativeMethods.IMVS_CloseSolution(handle);
	}

	/// <summary>原厂 IMVS_PF_CtrlShieldProcess（iMVS-6000PlatformSDKC.h:1378）。</summary>
	public static int IMVS_PF_CtrlShieldProcess(IntPtr handle, uint nProcessID, uint nShieldStatus)
	{
		return NativeMethods.IMVS_ShieldProcess(handle, nProcessID, nShieldStatus);
	}

	/// <summary>原厂 IMVS_PF_DeleteOneProcess（iMVS-6000PlatformSDKC.h:1133）。</summary>
	public static int IMVS_PF_DeleteOneProcess(IntPtr handle, uint nProcessID)
	{
		return NativeMethods.IMVS_DeleteOneProcess(handle, nProcessID);
	}

	/// <summary>原厂 IMVS_PF_ExecuteOnce_U（iMVS-6000PlatformSDKC.h:1216）：strCommand 是保留命令串，本仓执行入口不用。</summary>
	public static int IMVS_PF_ExecuteOnce_U(IntPtr handle, string strCommand)
	{
		return NativeMethods.IMVS_ExecuteOnce(handle, IntPtr.Zero);
	}

	/// <summary>原厂 IMVS_PF_ExecuteOnce_V30_U（iMVS-6000PlatformSDKC.h:1293）：落到本文件单流程执行门面。</summary>
	public static int IMVS_PF_ExecuteOnce_V30_U(IntPtr handle, uint nProcessID, string strCommand)
	{
		return IMVS_PF_ExecuteOnce_V30_CS(handle, nProcessID, strCommand);
	}

	/// <summary>原厂 IMVS_PF_ExportProcess（iMVS-6000PlatformSDKC.h:1095）。</summary>
	public static int IMVS_PF_ExportProcess(IntPtr handle, uint nProcessID, string strExportPath, string strPassword)
	{
		return NativeMethods.IMVS_ExportProcess(handle, nProcessID, strExportPath, strPassword);
	}

	/// <summary>原厂 IMVS_PF_FilterCallBackResult（iMVS-6000PlatformSDKC.h:799）。</summary>
	public static int IMVS_PF_FilterCallBackResult(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_FILTER_CONDITION_LIST pstFilterCondition)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 IMVS_PF_GetAllModuleList（iMVS-6000PlatformSDKC.h:663）。</summary>
	public static int IMVS_PF_GetAllModuleList(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_MODULE_INFO_LIST pstModuleInfoList)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST normal = NewNormalModuleList();
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(normal, buffer, false);
			int result = NativeMethods.IMVS_GetAllModuleList(handle, buffer);
			if (result == 0)
			{
				pstModuleInfoList = PfModuleList(Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(buffer));
			}
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>原厂 IMVS_PF_GetAllModuleList_U（iMVS-6000PlatformSDKC.h:678）。</summary>
	public static int IMVS_PF_GetAllModuleList_U(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_MODULE_INFO_LIST pstModuleInfoList)
	{
		return IMVS_PF_GetAllModuleList(handle, ref pstModuleInfoList);
	}

	/// <summary>原厂 IMVS_PF_GetAllProcessList_U（iMVS-6000PlatformSDKC.h:931）：复用本文件已承载的 PF 流程列表门面。</summary>
	public static int IMVS_PF_GetAllProcessList_U(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO_LIST pstProcessInfoList)
	{
		return IMVS_PF_GetAllProcessList_CS(handle, ref pstProcessInfoList);
	}

	/// <summary>原厂 IMVS_PF_GetBinaryData（iMVS-6000PlatformSDKC.h:1076）。</summary>
	public static int IMVS_PF_GetBinaryData(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_GET_BINARY_DATA_INFO pstBinaryDataInfo)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_DATA_INFO normal = NormalBinaryInfo(pstBinaryDataInfo);
		int result = NativeMethods.IMVS_GetBinaryData(handle, pstBinaryDataInfo.nModuleID, ref normal, pstBinaryDataInfo.nRecvWaitTime);
		if (result == 0)
		{
			pstBinaryDataInfo.nMallocSize = normal.nBinaryDataMallocSize;
			pstBinaryDataInfo.pBinaryData = normal.pBinaryData;
			pstBinaryDataInfo.nDataLen = normal.nBinaryLength;
		}
		return result;
	}

	/// <summary>原厂 IMVS_PF_GetBinaryDataLength（iMVS-6000PlatformSDKC.h:1061）。</summary>
	public static int IMVS_PF_GetBinaryDataLength(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_GET_BINARY_DATA_LEN_INFO pstBinaryDataLenInfo)
	{
		ImvsSdkDefine.IMVS_GET_BINARY_LENGTH_INFO normal = NormalBinaryLenInfo(pstBinaryDataLenInfo);
		int result = NativeMethods.IMVS_GetBinaryLength(handle, pstBinaryDataLenInfo.nModuleID, ref normal, pstBinaryDataLenInfo.nRecvWaitTime);
		if (result == 0)
		{
			pstBinaryDataLenInfo.nDataLength = normal.nBinaryLength;
		}
		return result;
	}

	/// <summary>原厂 IMVS_PF_GetBuildVersion（iMVS-6000PlatformSDKC.h:59）：本仓只有年月日，拼成确定性版本串。</summary>
	public static string IMVS_PF_GetBuildVersion()
	{
		uint year = 0u;
		uint month = 0u;
		uint day = 0u;
		NativeMethods.IMVS_GetBuildVersion(ref year, ref month, ref day);
		return string.Concat(year.ToString(CultureInfo.InvariantCulture), ".",
			month.ToString(CultureInfo.InvariantCulture), ".",
			day.ToString(CultureInfo.InvariantCulture));
	}

	/// <summary>原厂 IMVS_PF_GetCameraConnectStatus（iMVS-6000PlatformSDKC.h:1182）。</summary>
	public static int IMVS_PF_GetCameraConnectStatus(IntPtr handle, uint nModuleID, out int pnConnectStatus)
	{
		throw new NotImplementedException(ParamMismatch);
	}

	/// <summary>原厂 IMVS_PF_GetModulesByProcessId（iMVS-6000PlatformSDKC.h:948）。</summary>
	public static int IMVS_PF_GetModulesByProcessId(IntPtr handle, uint nProcessID, ref ImvsSdkPFDefine.IMVS_PF_MODULE_INFO_LIST pstModuleInfoList)
	{
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST normal = NewNormalModuleList();
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(normal, buffer, false);
			int result = NativeMethods.IMVS_GetModuleListInProcess(handle, nProcessID, buffer);
			if (result == 0)
			{
				pstModuleInfoList = PfModuleList(Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_INFO_LIST>(buffer));
			}
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>原厂 IMVS_PF_GetModulesByProcessId_U（iMVS-6000PlatformSDKC.h:965）。</summary>
	public static int IMVS_PF_GetModulesByProcessId_U(IntPtr handle, uint nProcessID, ref ImvsSdkPFDefine.IMVS_PF_MODULE_INFO_LIST pstModuleInfoList)
	{
		return IMVS_PF_GetModulesByProcessId(handle, nProcessID, ref pstModuleInfoList);
	}

	/// <summary>原厂 IMVS_PF_GetParamList（iMVS-6000PlatformSDKC.h:397）。</summary>
	public static int IMVS_PF_GetParamList(IntPtr handle, uint nModuleID, ref ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST pstModuleParamList)
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST normal = NewNormalParamList();
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_PARAM_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(normal, buffer, false);
			int result = NativeMethods.IMVS_GetParamList(handle, nModuleID, buffer);
			if (result == 0)
			{
				pstModuleParamList = PfParamList(Marshal.PtrToStructure<ImvsSdkDefine.IMVS_MODULE_PARAM_LIST>(buffer));
			}
			return result;
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>原厂 IMVS_PF_GetParamList_U（iMVS-6000PlatformSDKC.h:414）。</summary>
	public static int IMVS_PF_GetParamList_U(IntPtr handle, uint nModuleID, ref ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST pstModuleParamList)
	{
		return IMVS_PF_GetParamList(handle, nModuleID, ref pstModuleParamList);
	}

	/// <summary>原厂 IMVS_PF_GetParamValue_U（iMVS-6000PlatformSDKC.h:380）：OUT char* 用调用方缓冲指针。</summary>
	public static int IMVS_PF_GetParamValue_U(IntPtr handle, uint nModuleID, string strName, uint nStrValueSize, IntPtr strValue)
	{
		return NativeMethods.IMVS_GetParamValue(handle, nModuleID, strName, nStrValueSize, strValue);
	}

	/// <summary>原厂 IMVS_PF_GetSolutionPath（iMVS-6000PlatformSDKC.h:982）。</summary>
	public static int IMVS_PF_GetSolutionPath(IntPtr handle, uint nPathSize, IntPtr strSolPath)
	{
		uint realPathSize = 0u;
		uint realPwdSize = 0u;
		return NativeMethods.IMVS_GetSolutionPath(handle, nPathSize, strSolPath, ref realPathSize, 0u, IntPtr.Zero, ref realPwdSize);
	}

	/// <summary>原厂 IMVS_PF_GetSolutionPath_U（iMVS-6000PlatformSDKC.h:999）。</summary>
	public static int IMVS_PF_GetSolutionPath_U(IntPtr handle, uint nPathSize, IntPtr strSolPath)
	{
		return IMVS_PF_GetSolutionPath(handle, nPathSize, strSolPath);
	}

	/// <summary>原厂 IMVS_PF_GetSolutionVersion（iMVS-6000PlatformSDKC.h:882）。</summary>
	public static int IMVS_PF_GetSolutionVersion(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkPFDefine.IMVS_PF_SOLUTION_VERSION_INFO pstSolutionVersionInfo)
	{
		ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO normal = new ImvsSdkDefine.IMVS_SOLUTION_VERSION_INFO
		{
			strTargetSolutionInfo = string.Empty,
			strCurrentSolutionInfo = string.Empty,
			nReserved = new uint[4]
		};
		int result = NativeMethods.IMVS_GetSolutionVersion(handle, strPath, strPassWord, ref normal);
		if (result == 0)
		{
			pstSolutionVersionInfo = PfVersionInfo(normal);
		}
		return result;
	}

	/// <summary>原厂 IMVS_PF_GetSolutionVersion_U（iMVS-6000PlatformSDKC.h:901）。</summary>
	public static int IMVS_PF_GetSolutionVersion_U(IntPtr handle, string strPath, string strPassWord, ref ImvsSdkPFDefine.IMVS_PF_SOLUTION_VERSION_INFO pstSolutionVersionInfo)
	{
		return IMVS_PF_GetSolutionVersion(handle, strPath, strPassWord, ref pstSolutionVersionInfo);
	}

	/// <summary>原厂 IMVS_PF_ImportModuleData（iMVS-6000PlatformSDKC.h:814）。</summary>
	public static int IMVS_PF_ImportModuleData(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_IMPORT_MODULE_DATA_INPUT pstImportData)
	{
		ImvsSdkDefine.IMVS_IMPORT_MODULE_DATA_INPUT normal = NormalImportInput(pstImportData);
		return NativeMethods.IMVS_ImportModuleData(handle, ref normal);
	}

	/// <summary>原厂 IMVS_PF_ImportModuleData_U（iMVS-6000PlatformSDKC.h:829）。</summary>
	public static int IMVS_PF_ImportModuleData_U(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_IMPORT_MODULE_DATA_INPUT pstImportData)
	{
		return IMVS_PF_ImportModuleData(handle, ref pstImportData);
	}

	/// <summary>原厂 IMVS_PF_LoadSolution（iMVS-6000PlatformSDKC.h:542）。</summary>
	public static int IMVS_PF_LoadSolution(IntPtr handle, string strPath, string strPassWord)
	{
		return NativeMethods.IMVS_LoadSolution(handle, strPath, strPassWord, true, true);
	}

	/// <summary>原厂 IMVS_PF_LoadSolution_U（iMVS-6000PlatformSDKC.h:559）。</summary>
	public static int IMVS_PF_LoadSolution_U(IntPtr handle, string strPath, string strPassWord)
	{
		return IMVS_PF_LoadSolution(handle, strPath, strPassWord);
	}

	/// <summary>原厂 IMVS_PF_MakeModulesPrepared（iMVS-6000PlatformSDKC.h:1410）。</summary>
	public static int IMVS_PF_MakeModulesPrepared(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_CAMERA_PIC_INFO_LIST pstCamPicInfoList)
	{
		ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST normal = NormalCameraList(pstCamPicInfoList);
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_CAMERA_PIC_INFO_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(normal, buffer, false);
			return NativeMethods.IMVS_MakeModulesPrepared(handle, buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>原厂 IMVS_PF_RegisterResultCallBack_U（iMVS-6000PlatformSDKC.h:712）。</summary>
	public static int IMVS_PF_RegisterResultCallBack_U(IntPtr handle, delegateOutputCallBack cbOutputPlatformInfo, IntPtr pUser)
	{
		return NativeMethods.IMVS_RegisterResultCallBack4Object(handle, cbOutputPlatformInfo, pUser);
	}

	/// <summary>原厂 IMVS_PF_RegisterResultCallBack_V30（iMVS-6000PlatformSDKC.h:730）。</summary>
	public static int IMVS_PF_RegisterResultCallBack_V30(IntPtr handle, delegateOutputCallBack cbOutputPlatformInfo, IntPtr pUser)
	{
		return NativeMethods.IMVS_RegisterResultCallBack4Object(handle, cbOutputPlatformInfo, pUser);
	}

	/// <summary>原厂 IMVS_PF_RegisterResultCallBack_V30_U（iMVS-6000PlatformSDKC.h:748）。</summary>
	public static int IMVS_PF_RegisterResultCallBack_V30_U(IntPtr handle, delegateOutputCallBack cbOutputPlatformInfo, IntPtr pUser)
	{
		return NativeMethods.IMVS_RegisterResultCallBack4Object(handle, cbOutputPlatformInfo, pUser);
	}

	/// <summary>原厂 IMVS_PF_RegisterResultCallBack_V32_U（iMVS-6000PlatformSDKC.h:784）。</summary>
	public static int IMVS_PF_RegisterResultCallBack_V32_U(IntPtr handle, delegateOutputCallBack cbOutputPlatformInfo, IntPtr pUser)
	{
		return NativeMethods.IMVS_RegisterResultCallBack4Object(handle, cbOutputPlatformInfo, pUser);
	}

	/// <summary>原厂 IMVS_PF_SaveSolution（iMVS-6000PlatformSDKC.h:480）：从 PF 输入结构取本仓保存 seam 的四个参数。</summary>
	public static int IMVS_PF_SaveSolution(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_SAVE_SOLUTION_INPUT pstSaveInput)
	{
		return NativeMethods.IMVS_SaveSolution(handle, pstSaveInput.strPath, pstSaveInput.strPassWord, pstSaveInput.pAdditionData, pstSaveInput.nDataLen);
	}

	/// <summary>原厂 IMVS_PF_SaveSolution_U（iMVS-6000PlatformSDKC.h:495）。</summary>
	public static int IMVS_PF_SaveSolution_U(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_SAVE_SOLUTION_INPUT pstSaveInput)
	{
		return IMVS_PF_SaveSolution(handle, ref pstSaveInput);
	}

	/// <summary>原厂 IMVS_PF_SetContinousExecuteInterval（iMVS-6000PlatformSDKC.h:1259）。</summary>
	public static int IMVS_PF_SetContinousExecuteInterval(IntPtr handle, uint nMilliSecond)
	{
		return NativeMethods.IMVS_SetContinousRunInterval(handle, nMilliSecond);
	}

	/// <summary>原厂 IMVS_PF_SetContinousExecuteInterval_V30（iMVS-6000PlatformSDKC.h:1361）。</summary>
	public static int IMVS_PF_SetContinousExecuteInterval_V30(IntPtr handle, uint nProcessID, uint nMilliSecond)
	{
		return NativeMethods.IMVS_SetContinousRunInterval_V30(handle, nProcessID, nMilliSecond);
	}

	/// <summary>原厂 IMVS_PF_SetParamList_U（iMVS-6000PlatformSDKC.h:448）。</summary>
	public static int IMVS_PF_SetParamList_U(IntPtr handle, uint nModuleID, ref ImvsSdkPFDefine.IMVS_PF_MODULE_PARAM_LIST pstModuleParamList)
	{
		ImvsSdkDefine.IMVS_MODULE_PARAM_LIST normal = NormalParamList(pstModuleParamList);
		int size = Marshal.SizeOf<ImvsSdkDefine.IMVS_MODULE_PARAM_LIST>();
		IntPtr buffer = Marshal.AllocHGlobal(size);
		try
		{
			Marshal.StructureToPtr(normal, buffer, false);
			return NativeMethods.IMVS_SetParamList(handle, nModuleID, buffer);
		}
		finally
		{
			Marshal.FreeHGlobal(buffer);
		}
	}

	/// <summary>原厂 IMVS_PF_SetParamValue_U（iMVS-6000PlatformSDKC.h:317）。</summary>
	public static int IMVS_PF_SetParamValue_U(IntPtr handle, uint nModuleID, string strName, string strValue)
	{
		return NativeMethods.IMVS_SetParamValue(handle, nModuleID, strName, strValue);
	}

	/// <summary>原厂 IMVS_PF_SyncLoadSolution（iMVS-6000PlatformSDKC.h:593）：bSilentExecute 即本仓静默运行上报开关。</summary>
	public static int IMVS_PF_SyncLoadSolution(IntPtr handle, string strPath, string strPassWord, bool bSilentExecute)
	{
		return NativeMethods.IMVS_LoadSolution(handle, strPath, strPassWord, true, bSilentExecute);
	}

	/// <summary>原厂 IMVS_PF_SyncSaveSolution（iMVS-6000PlatformSDKC.h:525）。</summary>
	public static int IMVS_PF_SyncSaveSolution(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_SAVE_SOLUTION_INPUT pstSaveInput)
	{
		return IMVS_PF_SaveSolution(handle, ref pstSaveInput);
	}

	#endregion

	#region 前端窗口 11 门面（iMVS-6000PlatformSDKC.h:121/138/151/166/181/196/212/227/242/257/274）

	// 这 11 条原厂入口的对象是"前端窗口/主窗口"，实现方在 controls/SunEyeVision.FrontendUI.WPF。
	// framework 不引用 controls，故统一经 FrontendWindowBridge 的函数指针槽调用；槽未注入时
	// 一律返回原厂 0xE0000006（函数体 05226/05227/05228/... 的 handle 查表失败码）——不伪造成功。

	/// <summary>原厂 IMVS_PF_StartVisionMaster（iMVS-6000PlatformSDKC.h:121）：启动主窗口。</summary>
	public static int IMVS_PF_StartVisionMaster(IntPtr handle, string strPlatformPath, uint nWaitTime)
	{
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.StartVisionMasterDelegate func = FrontendWindowBridge.StartFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, strPlatformPath, nWaitTime);
	}

	/// <summary>原厂 IMVS_PF_StartVisionMaster_U（iMVS-6000PlatformSDKC.h:138）：与 ANSI 版同一函数体（05226 双入口），共用槽。</summary>
	public static int IMVS_PF_StartVisionMaster_U(IntPtr handle, string strPlatformPath, uint nWaitTime)
	{
		return IMVS_PF_StartVisionMaster(handle, strPlatformPath, nWaitTime);
	}

	/// <summary>原厂 IMVS_PF_CloseVisionMaster（iMVS-6000PlatformSDKC.h:151）：关闭主窗口（05227 → FUN_180614ba0）。</summary>
	public static int IMVS_PF_CloseVisionMaster(IntPtr handle)
	{
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.CloseVisionMasterDelegate func = FrontendWindowBridge.CloseFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle);
	}

	/// <summary>原厂 IMVS_PF_ShowVisionMaster（iMVS-6000PlatformSDKC.h:166）：显示/隐藏主窗口。</summary>
	public static int IMVS_PF_ShowVisionMaster(IntPtr handle, uint nShowType)
	{
		// 04896_180614f90：nShowType>1 断言 IMVS_PF_STATUS_PLATFORM_HIDE/SHOW 并返回 0xE0000001。
		if (nShowType > ImvsSdkPFDefine.IMVS_PF_STATUS_PLATFORM_SHOW)
		{
			return FrontendWindowBridge.InvalidParam;
		}
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.ShowVisionMasterDelegate func = FrontendWindowBridge.ShowFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, nShowType);
	}

	/// <summary>原厂 IMVS_PF_ShowModuleInterface（iMVS-6000PlatformSDKC.h:181）：返回前端窗口句柄；失败返回空指针（05229）。</summary>
	public static IntPtr IMVS_PF_ShowModuleInterface(IntPtr handle, uint nModuleID)
	{
		if (handle == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		FrontendWindowBridge.ShowModuleInterfaceDelegate func = FrontendWindowBridge.ShowModuleFunc;
		return func == null ? IntPtr.Zero : func(handle, nModuleID);
	}

	/// <summary>原厂 IMVS_PF_GetVisionMasterShowStatus（iMVS-6000PlatformSDKC.h:196）：查询主窗口显示状态。</summary>
	public static int IMVS_PF_GetVisionMasterShowStatus(IntPtr handle, out uint pnShowStatus)
	{
		pnShowStatus = ImvsSdkPFDefine.IMVS_PF_STATUS_PLATFORM_HIDE;
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.GetVisionMasterShowStatusDelegate func = FrontendWindowBridge.GetStatusFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, out pnShowStatus);
	}

	/// <summary>原厂 IMVS_PF_AttachFrontedWnd（iMVS-6000PlatformSDKC.h:212）：把前端窗口挂到父窗口（05268）。</summary>
	public static int IMVS_PF_AttachFrontedWnd(IntPtr handle, IntPtr hParentWnd)
	{
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.AttachFrontedWndDelegate func = FrontendWindowBridge.AttachFrontedWndFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, hParentWnd);
	}

	/// <summary>原厂 IMVS_PF_UnAttachFrontedWnd（iMVS-6000PlatformSDKC.h:227）：解除前端窗口挂载（05269）。</summary>
	public static int IMVS_PF_UnAttachFrontedWnd(IntPtr handle, IntPtr hParentWnd)
	{
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.AttachFrontedWndDelegate func = FrontendWindowBridge.UnAttachFrontedWndFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, hParentWnd);
	}

	/// <summary>原厂 IMVS_PF_AttachSonFrontedWnds（iMVS-6000PlatformSDKC.h:242）：批量挂子前端窗口（05270）。</summary>
	public static int IMVS_PF_AttachSonFrontedWnds(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_FRONTEDWND_HANDLE_LIST pstParentWndHandle)
	{
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.AttachSonFrontedWndsDelegate func = FrontendWindowBridge.AttachSonFrontedWndsFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, ref pstParentWndHandle);
	}

	/// <summary>原厂 IMVS_PF_UnAttachSonFrontedWnds（iMVS-6000PlatformSDKC.h:257）：批量解除子前端窗口（05271）。</summary>
	public static int IMVS_PF_UnAttachSonFrontedWnds(IntPtr handle, ref ImvsSdkPFDefine.IMVS_PF_FRONTEDWND_HANDLE_LIST pstParentWndHandle)
	{
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.AttachSonFrontedWndsDelegate func = FrontendWindowBridge.UnAttachSonFrontedWndsFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, ref pstParentWndHandle);
	}

	/// <summary>原厂 IMVS_PF_ScreenFrontedWnd（iMVS-6000PlatformSDKC.h:274）：前端窗口挂到父窗口并带路径（05272）。</summary>
	public static int IMVS_PF_ScreenFrontedWnd(IntPtr handle, IntPtr pParentWndHandle, string strPath)
	{
		// 04977_1806298c0：pParentWndHandle 或 strPath 为空返回 0xE000000A。
		if (pParentWndHandle == IntPtr.Zero || string.IsNullOrEmpty(strPath))
		{
			return FrontendWindowBridge.InvalidParentOrPath;
		}
		if (handle == IntPtr.Zero)
		{
			return FrontendWindowBridge.NotSupported;
		}
		FrontendWindowBridge.ScreenFrontedWndDelegate func = FrontendWindowBridge.ScreenFunc;
		return func == null ? FrontendWindowBridge.NotSupported : func(handle, pParentWndHandle, strPath);
	}

	#endregion
}
