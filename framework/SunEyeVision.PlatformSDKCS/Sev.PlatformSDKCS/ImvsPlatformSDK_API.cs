using System;
using System.Runtime.InteropServices;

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
	/// 原厂结构的两条分支都是「外部设备通信数据」（通信设备 / 普通设备），
	/// 依赖真实通信设备与 Modbus 等协议栈；本产品单机无对端，按不支持返回，避免假成功。
	/// 脚本里对应的 <c>SendCommDeviceData</c> 在本批不具备运行条件，另行取证后接入。
	/// </summary>
	public static int IMVS_PF_SetBinaryData_CS(IntPtr handle, ImvsSdkPFDefine.IMVS_PF_SET_BINARY_DATA_INFO stBinaryDataInfo)
	{
		return SevPlatformHost.NotSupported;
	}
}
