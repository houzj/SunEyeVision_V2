using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using VM.GlobalScript.Methods;
using iMVS_6000PlatformSDKCS;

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
			return -1;
		}
		ExecuteMultiProcessOnceSync(new uint[2] { 10000u, 10001u });
		ExecuteSingleProcessOnceSync(10002u);
		ExecuteSingleProcessOnceSync(10000u);
		return -1;
	}

	private void AddProcessIDToDictResetEvent(uint[] processIDArray)
	{
		if (processIDArray == null || processIDArray.Length == 0)
		{
			return;
		}
		for (int i = 0; i < processIDArray.Length; i++)
		{
			if (!dictProcessExecuteResetEvent.ContainsKey(processIDArray[i]))
			{
				dictProcessExecuteResetEvent.Add(processIDArray[i], new AutoResetEvent(initialState: false));
			}
		}
	}

	private bool ExecuteSingleProcessOnceSync(uint processID)
	{
		bool flag = false;
		if (!dictProcessExecuteResetEvent.ContainsKey(processID))
		{
			dictProcessExecuteResetEvent.Add(processID, new AutoResetEvent(initialState: false));
		}
		if (ImvsPlatformSDK_API.IMVS_PF_ExecuteOnce_V30_CS(m_operateHandle, processID, null) == 0)
		{
			dictProcessExecuteResetEvent[processID].WaitOne();
			return true;
		}
		return false;
	}

	private void ExecuteMultiProcessOnceSync(uint[] processIDArray)
	{
		if (processIDArray == null || processIDArray.Length == 0)
		{
			return;
		}
		for (int i = 0; i < processIDArray.Length; i++)
		{
			if (!dictProcessExecuteResetEvent.ContainsKey(processIDArray[i]))
			{
				dictProcessExecuteResetEvent.Add(processIDArray[i], new AutoResetEvent(initialState: false));
			}
			if (ImvsPlatformSDK_API.IMVS_PF_ExecuteOnce_V30_CS(m_operateHandle, processIDArray[i], null) != 0)
			{
				dictProcessExecuteResetEvent[processIDArray[i]].Set();
			}
		}
		WaitHandle[] waitHandles = (from x in dictProcessExecuteResetEvent
			where processIDArray.ToList().Contains(x.Key)
			select x.Value).ToArray();
		WaitHandle.WaitAll(waitHandles);
	}

	private void ExecuteProcessSyncCallBack(ImvsSdkPFDefine.IMVS_PF_MODULE_WORK_STAUS workStatus)
	{
		if (workStatus.nWorkStatus == 0 && dictProcessExecuteResetEvent != null && dictProcessExecuteResetEvent.Count != 0 && dictProcessExecuteResetEvent.ContainsKey(workStatus.nProcessID))
		{
			dictProcessExecuteResetEvent[workStatus.nProcessID].Set();
		}
	}

	private void RestProcessEvent(ImvsSdkPFDefine.IMVS_PF_DONGLE_INFO stDongInfo)
	{
	}

	public override void ResultDataCallBack(IntPtr outputPlatformInfo, IntPtr puser)
	{
		ImvsSdkPFDefine.IMVS_PF_OUTPUT_PLATFORM_INFO iMVS_PF_OUTPUT_PLATFORM_INFO = (ImvsSdkPFDefine.IMVS_PF_OUTPUT_PLATFORM_INFO)Marshal.PtrToStructure(outputPlatformInfo, typeof(ImvsSdkPFDefine.IMVS_PF_OUTPUT_PLATFORM_INFO));
		switch (iMVS_PF_OUTPUT_PLATFORM_INFO.nInfoType)
		{
		case 0u:
			_ = (ImvsSdkPFDefine.IMVS_PF_MODU_RES_INFO)Marshal.PtrToStructure(iMVS_PF_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkPFDefine.IMVS_PF_MODU_RES_INFO));
			break;
		case 3u:
		{
			ImvsSdkPFDefine.IMVS_PF_MODULE_WORK_STAUS stWorkStatus = (ImvsSdkPFDefine.IMVS_PF_MODULE_WORK_STAUS)Marshal.PtrToStructure(iMVS_PF_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkPFDefine.IMVS_PF_MODULE_WORK_STAUS));
			((Action)(() =>
			{
				ExecuteProcessSyncCallBack(stWorkStatus);
			})).BeginInvoke(null, null);
			break;
		}
		case 7u:
			_ = (ImvsSdkPFDefine.IMVS_PF_DONGLE_INFO)Marshal.PtrToStructure(iMVS_PF_OUTPUT_PLATFORM_INFO.pData, typeof(ImvsSdkPFDefine.IMVS_PF_DONGLE_INFO));
			break;
		}
	}
}
