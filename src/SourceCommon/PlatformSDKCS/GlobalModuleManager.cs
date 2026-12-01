using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using SunEyeVision.SourceCommon.ExternalCall.Common;

using SunEyeVision.SourceCommon.PlatformSDKCS.Kernel;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

public class GlobalModuleManager
{
	public ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST? GetModuleListByType(uint nModuleType)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_MODULE_BASIC_INFO_LIST structure = default;
		IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(structure));
		Marshal.StructureToPtr(structure, intPtr, fDeleteOld: false);
		if (intPtr != IntPtr.Zero)
		{
			num = ServerSDKAPI.IMVS_GetModuleListByType(CVmObjectBase.mhandle, nModuleType, intPtr);
			if (num != 0)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
				VmException ex = new VmException(num);
				throw ex;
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
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public void UnBindGlobalVarParam(ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo)
	{
		int num = -536870657;
		num = ServerSDKAPI.IMVS_UnBindGlobalVarParam(CVmObjectBase.mhandle, stGlobalVarInfo);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
	}

	public ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO[] GetBindGlobalVarParam(uint nModuleId)
	{
		List<ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO> list = new List<ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO>();
		ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST iMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST = default;
		try
		{
			iMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST = ServerSDKManager.serverSDKManager.mGlobalModuleManager.GetBindGlobalVarParam(nModuleId, 0, 128).Value;
			int num = 0;
			while (num < iMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST.nTotalNum)
			{
				for (int i = 0; i < iMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST.nNum; i++)
				{
					list.Add(iMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST.astBindGlobalVarList[i]);
					num++;
				}
				if (num < iMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST.nTotalNum)
				{
					try
					{
						iMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST = ServerSDKManager.serverSDKManager.mGlobalModuleManager.GetBindGlobalVarParam(nModuleId, num, 128).Value;
					}
					catch (VmException ex)
					{
						throw ex;
					}
				}
			}
		}
		catch (VmException ex2)
		{
			throw ex2;
		}
		return list.ToArray();
	}

	public ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST? GetBindGlobalVarParam(uint nModuleId, int nIndex, int nQueNum)
	{
		int num = -536870657;
		ImvsSdkDefine.IMVS_GET_BIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo = default;
		num = ServerSDKAPI.IMVS_GetBindGlobalVarParam(CVmObjectBase.mhandle, nModuleId, nIndex, nQueNum, ref stGlobalVarInfo);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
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
			VmException ex = new VmException(num);
			throw ex;
		}
		ExternalCallHelper.PtrToStructure(intPtr, ref structure);
		return structure;
	}

	/// <summary>
	/// 解绑模块所有参数的绑定
	/// </summary>
	public void UnBindAllVarParam(uint nVarModuleId, List<uint?> nModuleId)
	{
		ImvsSdkDefine.IMVS_BIND_GLOBALVAR_PARAM_INFO[] bindGlobalVarParam = GetBindGlobalVarParam(nVarModuleId);
		List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO> list = new List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO>();
		for (int i = 0; i < bindGlobalVarParam.Length; i++)
		{
			int nModuleId2 = bindGlobalVarParam[i].stBindValue.stVariableValue.stModuleParam.nModuleId;
			if (nModuleId != null && nModuleId.Contains((uint)nModuleId2))
			{
				list.Add(new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO
				{
					nModuleId = nVarModuleId,
					strParamName = bindGlobalVarParam[i].strParamName,
					stBindValue = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODU_PARAM_INFO
					{
						eVarType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_VAR_TYPE.SUBSCRIBE_VAR_VARIABLE,
						stVariableValue = new ImvsSdkDefine.IMVS_VARIABLE_VALUE_INFO
						{
							eIndexType = ImvsSdkDefine.IMVS_ENUM_SUBSCRIBE_INDEX_TYPE.SUBSCRIBE_INDEX_ALL,
							strIndexConstant = StringUtil.UTF8GetFixLenBytes("All", 256),
							stModuleParam = new ImvsSdkDefine.IMVS_SUBSCRIBE_MODULE_PARAM_INFO
							{
								nModuleId = nModuleId2,
								byParamName = bindGlobalVarParam[i].stBindValue.stVariableValue.stModuleParam.byParamName
							}
						}
					},
					eGlobalVarType = bindGlobalVarParam[i].eGlobalVarType
				});
			}
		}
		UnBindVarArray(list);
	}

	public void UnBindVarArray(List<ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO> stUnBindList)
	{
		if (stUnBindList == null || stUnBindList.Count <= 0)
		{
			return;
		}
		ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST stGlobalVarInfo = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO_LIST
		{
			astBindGlobalVarList = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO[128]
		};
		int num = 0;
		uint num2 = 0u;
		for (int i = 0; i < stUnBindList.Count; i++)
		{
			num2++;
			int num3 = i - num * 128;
			stGlobalVarInfo.astBindGlobalVarList[num3] = stUnBindList[i];
			if (num3 + 1 == 128)
			{
				stGlobalVarInfo.nNum = 128u;
				ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindGlobalVarParam(stGlobalVarInfo);
				stGlobalVarInfo.astBindGlobalVarList = new ImvsSdkDefine.IMVS_UNBIND_GLOBALVAR_PARAM_INFO[128];
				num++;
				num2 = 0u;
			}
		}
		if (num2 != 0)
		{
			stGlobalVarInfo.nNum = num2;
			ServerSDKManager.serverSDKManager.mGlobalModuleManager.UnBindGlobalVarParam(stGlobalVarInfo);
		}
	}

	/// <summary>
	/// 打开全局脚本
	/// </summary>
	/// <returns></returns>
	public int GlobalScriptOpen()
	{
		int num = PlatformKernel.IMVS_OpenGlobalScriptInteface(CVmObjectBase.mhandle);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		return num;
	}

	/// <summary>
	/// 全局脚本代码运行一次
	/// </summary>
	/// <returns></returns>
	public int GlobalScriptStartRunOnce()
	{
		int num = PlatformKernel.IMVS_ExecuteOnce4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		return num;
	}

	/// <summary>
	/// 全局脚本连续运行
	/// </summary>
	/// <returns></returns>
	public int GlobalScriptStartContinueRun()
	{
		int num = PlatformKernel.IMVS_ContinousRunStart4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		return num;
	}

	/// <summary>
	/// 全局脚本停止运行
	/// </summary>
	/// <returns></returns>
	public int GlobalScriptStopRun()
	{
		int num = PlatformKernel.IMVS_StopExecute4GlobalScript(CVmObjectBase.mhandle);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		return num;
	}

	/// <summary>
	/// 全局脚本设置下发参数
	/// </summary>
	/// <param name="paramters"></param>
	/// <returns></returns>
	public int GlobalSetParams(string paramters)
	{
		int num = PlatformKernel.IMVS_SetParamValue4GlobalScript(CVmObjectBase.mhandle, paramters);
		if (num != 0)
		{
			VmException ex = new VmException(num);
			throw ex;
		}
		return num;
	}

	/// <summary>
	/// 全局脚本请求参数
	/// </summary>
	/// <param name="reqParamters"></param>
	/// <param name="respParamters"></param>
	/// <returns></returns>
	public int GlobalGetParams(string reqParamters, ref string respParamters)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(4096);
		int num = PlatformKernel.IMVS_GetParamValue4GlobalScript(CVmObjectBase.mhandle, reqParamters, 4096u, intPtr);
		if (num == 0)
		{
			respParamters = (string)UTF8Marshaler.GetInstance("cookie").MarshalNativeToManaged(intPtr);
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			return num;
		}
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		VmException ex = new VmException(num);
		throw ex;
	}

	/// <summary>
	/// 启动全局脚本
	/// </summary>
	/// <returns></returns>
	public int StartGlobalScript()
	{
		int num = 0;
		IntPtr intPtr = Marshal.AllocHGlobal(2048);
		num = PlatformKernel.IMVS_StartGlobalScript(CVmObjectBase.mhandle, 2048u, intPtr);
		if (num != 0)
		{
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			VmException ex = new VmException(num);
			throw ex;
		}
		Marshal.FreeHGlobal(intPtr);
		intPtr = IntPtr.Zero;
		return num;
	}
}
