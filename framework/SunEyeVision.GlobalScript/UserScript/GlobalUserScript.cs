using System;
using System.Runtime.InteropServices;
using SunEyeVision.GlobalScript.Methods;
using SunEyeVision.PlatformSDKCS;

public class UserGlobalScript : UserGlobalMethods, IScriptMethods
{
	public int Init()
	{
		return InitSDK();
	}

	public int Process()
	{
		if (m_operateHandle == IntPtr.Zero)
		{
			return -536870902;
		}
		return DefaultExecuteProcess();
	}

	public override void ResultDataCallBack(IntPtr outputPlatformInfo, IntPtr puser)
	{
		base.ResultDataCallBack(outputPlatformInfo, puser);
		ImvsSdkPFDefine.IMVS_PF_OUTPUT_PLATFORM_INFO iMVS_PF_OUTPUT_PLATFORM_INFO = (ImvsSdkPFDefine.IMVS_PF_OUTPUT_PLATFORM_INFO)Marshal.PtrToStructure(outputPlatformInfo, typeof(ImvsSdkPFDefine.IMVS_PF_OUTPUT_PLATFORM_INFO));
		switch (iMVS_PF_OUTPUT_PLATFORM_INFO.nInfoType)
		{
		case 0u:
			_ = (ImvsSdkPFDefine.IMVS_PF_MODULE_RESULT_INFO_LIST_P)Marshal.PtrToStructure(iMVS_PF_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkPFDefine.IMVS_PF_MODULE_RESULT_INFO_LIST_P));
			break;
		case 3u:
			_ = (ImvsSdkPFDefine.IMVS_PF_MODULE_WORK_STAUS)Marshal.PtrToStructure(iMVS_PF_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkPFDefine.IMVS_PF_MODULE_WORK_STAUS));
			break;
		}
	}
}
