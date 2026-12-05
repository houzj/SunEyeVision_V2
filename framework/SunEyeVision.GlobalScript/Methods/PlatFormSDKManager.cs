using System;

namespace SunEyeVision.GlobalScript.Methods;

public class PlatFormSDKManager
{
	private PlatformSdkFunction m_objSDKFunction;

	public uint ScriptContinusExecuteInterval => m_objSDKFunction.ScriptContinusExecuteInterval;

	public PlatFormSDKManager()
	{
		m_objSDKFunction = PlatformSdkFunction.GetInstance();
	}

	public void InitPlatformSDKEx(string ipaddress, string repAdress, int serPid, IntPtr skdHandle)
	{
		m_objSDKFunction.InitPlatformSDKEx(ipaddress, repAdress, serPid, skdHandle);
	}

	public int StopRunAllProcess()
	{
		return m_objSDKFunction.StopRunAllProcess();
	}

	public int SetVmRepAddr(string pairAddress)
	{
		return m_objSDKFunction.SetVmRepAddr(pairAddress);
	}

	public int SilentlyExecuteOnce(int nSlientMode)
	{
		return m_objSDKFunction.SilentlyExecuteOnce(nSlientMode);
	}

	public void BeforeExecuteProcessContinus()
	{
		m_objSDKFunction.BeforeExecuteProcessContinus();
	}

	public void UinitSDK()
	{
		m_objSDKFunction.UinitSDK();
	}

	public void Enqueue(IntPtr ptrData)
	{
		UDPTransTool.GetInstance().Enqueue(ptrData);
	}

	public void SetRunMode(int mode)
	{
		m_objSDKFunction.SetRunMode(mode);
	}

	public void ReportData(string msg)
	{
		m_objSDKFunction.ReportData(msg);
	}

	public void Dispose()
	{
		UDPTransTool.GetInstance().Dispose();
	}
}
