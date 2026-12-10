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
}
