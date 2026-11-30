using System;
using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

public class VmInterfaceManager
{
	public void GetBuildVersion(ref uint nYear, ref uint nMonth, ref uint nDay)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetBuildVersion(ref nYear, ref nMonth, ref nDay);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO? GetTakeoverStatus(ref int nRet, bool isThrow = true)
	{
		ImvsSdkDefine.IMVS_STATUS_TAKEOVER_INFO takeoverInfo = default;
		nRet = ServerSDKAPI.IMVS_GetTakeoverStatus(CVmObjectBase.mhandle, ref takeoverInfo);
		if ((nRet != 0) & isThrow)
		{
			throw new VmException(nRet);
		}
		return takeoverInfo;
	}

	public ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO? GetPlatformDetailedInfo()
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PLATFORM_DETAILED_INFO platformInfo = default;
		num = ServerSDKAPI.IMVS_GetPlatformDetailedInfo(CVmObjectBase.mhandle, ref platformInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return platformInfo;
	}

	public ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST? GetCustomOutputSubscribeInfo(uint nProcessID, uint nIndexNum)
	{
		ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST));
		if (intPtr != IntPtr.Zero)
		{
			Marshal.StructureToPtr((object)iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST, intPtr, false);
			int num = ServerSDKAPI.IMVS_GetCustomOutputSubscribeInfo(CVmObjectBase.mhandle, nProcessID, nIndexNum, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				throw new VmException(num);
			}
			iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST = (ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST)Marshal.PtrToStructure(intPtr, typeof(ImvsSdkDefine.IMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST));
			Marshal.FreeHGlobal(intPtr);
		}
		return iMVS_GET_CUSTOM_SUBSCRIBE_INFO_LIST;
	}

	public void SetCustomOutputSubscribeInfo(ImvsSdkDefine.IMVS_CUSTOM_SUBSCRIBE_INFO stCustomSubInfo)
	{
		int num = ServerSDKAPI.IMVS_SetCustomOutputSubscribeInfo(CVmObjectBase.mhandle, ref stCustomSubInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void ClearCustomOutputInfo(uint nProcessID)
	{
		int num = ServerSDKAPI.IMVS_ClearCustomOutputInfo(CVmObjectBase.mhandle, nProcessID);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_PROCESSOR_INFO? GetProcessOrInfo()
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_PROCESSOR_INFO stProcessorInfo = default;
		num = ServerSDKAPI.IMVS_GetProcessorInfo(CVmObjectBase.mhandle, ref stProcessorInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return stProcessorInfo;
	}

	public void SetProcedureRunPolicy(ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo)
	{
		int num = ServerSDKAPI.IMVS_SetProcedureRunPolicy(CVmObjectBase.mhandle, stProcRunPolicyInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY? GetProcedureRunPolicy()
	{
		ImvsSdkDefine.IMVS_PROCEDURE_RUN_POLICY stProcRunPolicyInfo = default;
		int num = ServerSDKAPI.IMVS_GetProcedureRunPolicy(CVmObjectBase.mhandle, ref stProcRunPolicyInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return stProcRunPolicyInfo;
	}

	public ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO? GetAutoLoadSolution()
	{
		ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo = default;
		int num = ServerSDKAPI.IMVS_GetAutoLoadSolution(CVmObjectBase.mhandle, ref solInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return solInfo;
	}

	public uint GetMaxModuleNum()
	{
		int num = -536870657;
		uint nMaxProcessNum = 0u;
		uint nMaxModuleNum = 0u;
		num = ServerSDKAPI.IMVS_GetObjectLimits(CVmObjectBase.mhandle, ref nMaxProcessNum, ref nMaxModuleNum);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return nMaxModuleNum;
	}

	public void SetMaxModuleNum(uint nMaxModuleNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetMaxModuleNum(CVmObjectBase.mhandle, nMaxModuleNum);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetAutoLoadSolution(ImvsSdkDefine.IMVS_AUTO_LOAD_SOLUTION_INFO solInfo)
	{
		int num = ServerSDKAPI.IMVS_SetAutoLoadSolution(CVmObjectBase.mhandle, ref solInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void LightSaveSolution(uint nRecvWaitTime)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_LightSaveSolution(CVmObjectBase.mhandle, nRecvWaitTime);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void LightSaveSolutionEx()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_LightSaveSolutionEx(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void DestoryHandle(int nTakeOverType = 0)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_DestroyHandle(CVmObjectBase.mhandle, (uint)nTakeOverType);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void DestoryThirdHandle()
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_DestroyHandle(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetModuleResultBuffer(bool bBufferEnable, uint nBufferNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_SetModuleResultBuffer(CVmObjectBase.mhandle, bBufferEnable, nBufferNum);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetModuleResultBuffer(ref bool bBufferEnable, ref uint nBufferNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_PF_GetModuleResultBuffer(CVmObjectBase.mhandle, ref bBufferEnable, ref nBufferNum);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void SetSetProcedureReentrant(bool bReentrantEnable, uint nReentrantNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_SetProcedureReentrant(CVmObjectBase.mhandle, bReentrantEnable, nReentrantNum);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void GetSetProcedureReentrant(ref bool bReentrantEnable, ref uint nReentrantNum)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_GetProcedureReentrant(CVmObjectBase.mhandle, ref bReentrantEnable, ref nReentrantNum);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}
}
