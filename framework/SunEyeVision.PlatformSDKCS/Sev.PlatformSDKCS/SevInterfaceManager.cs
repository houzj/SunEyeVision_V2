using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.PlatformSDKCS;

public class SevInterfaceManager
{
	public void GetBuildVersion(ref uint nYear, ref uint nMonth, ref uint nDay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetBuildVersion(ref nYear, ref nMonth, ref nDay);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO? GetTakeoverStatus(ref int nRet, bool isThrow = true)
	{
		ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO takeoverInfo = default;
		nRet = ServerSDKAPI.IMVS_GetTakeoverStatus(CSevObjectBase.mhandle, ref takeoverInfo);
		if ((nRet != 0) & isThrow)
		{
			SevCoreException ex = new SevCoreException(nRet);
			throw ex;
		}
		return takeoverInfo;
	}

	public ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO? GetPlatformDetailedInfo()
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO platformInfo = default;
		num = ServerSDKAPI.IMVS_GetPlatformDetailedInfo(CSevObjectBase.mhandle, ref platformInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return platformInfo;
	}

	public ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST? GetCustomOutputSubscribeInfo(uint nProcessID, uint nIndexNum)
	{
		ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST));
		if (intPtr != IntPtr.Zero)
		{
			Marshal.StructureToPtr(iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST, intPtr, fDeleteOld: false);
			int num = ServerSDKAPI.IMVS_GetCustomOutputSubscribeInfo(CSevObjectBase.mhandle, nProcessID, nIndexNum, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				SevCoreException ex = new SevCoreException(num);
				throw ex;
			}
			iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST = (ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST));
			Marshal.FreeHGlobal(intPtr);
		}
		return iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST;
	}

	public void SetCustomOutputSubscribeInfo(ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO stCustomSubInfo)
	{
		int num = ServerSDKAPI.IMVS_SetCustomOutputSubscribeInfo(CSevObjectBase.mhandle, ref stCustomSubInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void ClearCustomOutputInfo(uint nProcessID)
	{
		int num = ServerSDKAPI.IMVS_ClearCustomOutputInfo(CSevObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_PROCESSOR_INFO? GetProcessOrInfo()
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PROCESSOR_INFO stProcessorInfo = default;
		num = ServerSDKAPI.IMVS_GetProcessorInfo(CSevObjectBase.mhandle, ref stProcessorInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return stProcessorInfo;
	}

	public void SetProcedureRunPolicy(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo)
	{
		int num = ServerSDKAPI.IMVS_SetProcedureRunPolicy(CSevObjectBase.mhandle, stProcRunPolicyInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY? GetProcedureRunPolicy()
	{
		ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo = default;
		int num = ServerSDKAPI.IMVS_GetProcedureRunPolicy(CSevObjectBase.mhandle, ref stProcRunPolicyInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return stProcRunPolicyInfo;
	}

	public ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO? GetAutoLoadSolution()
	{
		ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo = default;
		int num = ServerSDKAPI.IMVS_GetAutoLoadSolution(CSevObjectBase.mhandle, ref solInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return solInfo;
	}

	public uint GetMaxModuleNum()
	{
		int num = -536870657;
		uint nMaxProcessNum = 0u;
		uint nMaxModuleNum = 0u;
		num = ServerSDKAPI.IMVS_GetObjectLimits(CSevObjectBase.mhandle, ref nMaxProcessNum, ref nMaxModuleNum);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
		return nMaxModuleNum;
	}

	public void SetMaxModuleNum(uint nMaxModuleNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetMaxModuleNum(CSevObjectBase.mhandle, nMaxModuleNum);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetAutoLoadSolution(ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo)
	{
		int num = ServerSDKAPI.IMVS_SetAutoLoadSolution(CSevObjectBase.mhandle, ref solInfo);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void LightSaveSolution(uint nRecvWaitTime)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_LightSaveSolution(CSevObjectBase.mhandle, nRecvWaitTime);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void LightSaveSolutionEx()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_LightSaveSolutionEx(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 调用sdk的反初始化
	/// </summary>
	public void DestoryHandle(int nTakeOverType = 0)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DestroyHandle(CSevObjectBase.mhandle, (uint)nTakeOverType);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	/// <summary>
	/// 反初始化
	/// </summary>
	public void DestoryThirdHandle()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_DestroyHandle(CSevObjectBase.mhandle);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetModuleResultBuffer(bool bBufferEnable, uint nBufferNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_SetModuleResultBuffer(CSevObjectBase.mhandle, bBufferEnable, nBufferNum);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GetModuleResultBuffer(ref bool bBufferEnable, ref uint nBufferNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_GetModuleResultBuffer(CSevObjectBase.mhandle, ref bBufferEnable, ref nBufferNum);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetSetProcedureReentrant(bool bReentrantEnable, uint nReentrantNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcedureReentrant(CSevObjectBase.mhandle, bReentrantEnable, nReentrantNum);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void GetSetProcedureReentrant(ref bool bReentrantEnable, ref uint nReentrantNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcedureReentrant(CSevObjectBase.mhandle, ref bReentrantEnable, ref nReentrantNum);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public void SetFileSuffixVerify(bool bVerifyEnable = true)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_SetFileSuffixVerify(CSevObjectBase.mhandle, bVerifyEnable);
		if (num != 0)
		{
			SevCoreException ex = new SevCoreException(num);
			throw ex;
		}
	}

	public int GetDongleInfo()
	{
		return ServerSDKAPI.IMVS_GetDongleInfo();
	}
}
