using System;
using System.Runtime.InteropServices;
using HikExternalCall.Common;

namespace VM.PlatformSDKCS;

public class GlobalModuleManager
{
	public ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST? GetModuleListByType(uint nModuleType)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf((object)structure));
		Marshal.StructureToPtr((object)structure, intPtr, false);
		if (intPtr != IntPtr.Zero)
		{
			num = ServerSDKAPI.IMVS_GetModuleListByType(CVmObjectBase.mhandle, nModuleType, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				throw new VmException(num);
			}
			ExternalCallHelper.PtrToStructure(intPtr, ref structure);
			return structure;
		}
		return null;
	}

	public void BindGlobalVarParam(ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_BindGlobalVarParam(CVmObjectBase.mhandle, stGlobalVarInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public void UnBindGlobalVarParam(ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_UnBindGlobalVarParam(CVmObjectBase.mhandle, stGlobalVarInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
	}

	public ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST? GetBindGlobalVarParam(uint nModuleId, int nIndex, int nQueNum)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo = default;
		num = ServerSDKAPI.IMVS_GetBindGlobalVarParam(CVmObjectBase.mhandle, nModuleId, nIndex, nQueNum, ref stGlobalVarInfo);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return stGlobalVarInfo;
	}

	public ImvsSdkDefine.IMVS_MODULE_INFO_LIST? GetAllGlobalModule()
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_INFO_LIST structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ImvsSdkDefine.IMVS_MODULE_INFO_LIST)));
		num = ServerSDKAPI.IMVS_GetAllGlobalModule(CVmObjectBase.mhandle, intPtr);
		if (num != 0)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			throw new VmException(num);
		}
		ExternalCallHelper.PtrToStructure(intPtr, ref structure);
		return structure;
	}

	public int GlobalScriptOpen()
	{
		int num = NativeMethods.IMVS_OpenGlobalScriptInteface(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return num;
	}

	public int GlobalScriptStartRunOnce()
	{
		int num = NativeMethods.IMVS_ExecuteOnce4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return num;
	}

	public int GlobalScriptStartContinueRun()
	{
		int num = NativeMethods.IMVS_ContinousRunStart4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return num;
	}

	public int GlobalScriptStopRun()
	{
		int num = NativeMethods.IMVS_StopExecute4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return num;
	}

	public int GlobalSetParams(string paramters)
	{
		int num = NativeMethods.IMVS_SetParamValue4GlobalScript(CVmObjectBase.mhandle, paramters);
		if (num != 0)
		{
			throw new VmException(num);
		}
		return num;
	}

	public int GlobalGetParams(string reqParamters, ref string respParamters)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(4096);
		int num = NativeMethods.IMVS_GetParamValue4GlobalScript(CVmObjectBase.mhandle, reqParamters, 4096u, intPtr);
		if (num == 0)
		{
			respParamters = (string)UTF8Marshaler.GetInstance("cookie").MarshalNativeToManaged(intPtr);
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			return num;
		}
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		throw new VmException(num);
	}

	public int StartGlobalScript()
	{
		int num = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(2048);
		num = NativeMethods.IMVS_StartGlobalScript(CVmObjectBase.mhandle, 2048u, intPtr);
		if (num != 0)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			throw new VmException(num);
		}
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return num;
	}
}
