using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.GlobalScript.Methods;

public class UserGlobalMethods : IDisposable
{
	public IntPtr m_operateHandle = IntPtr.Zero;

	private bool bRegesiterReceiveEvent;

	private int iGlobalScriptPort = -1;

	private int iGloablCommPort = -1;

	public Dictionary<uint, AutoResetEvent> dictProcessExecuteResetEvent;

	public const string strGlobalCommunicateIP = "127.0.0.1";

	private bool bExecuteOnceOrContinues;

	private bool bExecuteContinues;

	private bool bCrash;

	private int nGetUdpPortTryCount = 20;

	private CancellationTokenSource objTokenSource;

	private bool bGetUdpPortFlag;

	private int nGetUdpPortDelayTime = 1000;

	public Dictionary<string, uint> dictProcessID = new Dictionary<string, uint>();

	private object _comLock = new object();

	public int InitSDK()
	{
		if (dictProcessExecuteResetEvent == null)
		{
			dictProcessExecuteResetEvent = new Dictionary<uint, AutoResetEvent>();
		}
		PlatformSdkFunction.GetInstance().ResultCallBack = null;
		PlatformSdkFunction instance = PlatformSdkFunction.GetInstance();
		instance.ResultCallBack = (Action<IntPtr, IntPtr>)Delegate.Combine(instance.ResultCallBack, new Action<IntPtr, IntPtr>(ResultDataCallBack));
		PlatformSdkFunction.GetInstance().ExprotResultCallBack = null;
		PlatformSdkFunction instance2 = PlatformSdkFunction.GetInstance();
		instance2.ExprotResultCallBack = (Action<IntPtr, IntPtr>)Delegate.Combine(instance2.ExprotResultCallBack, new Action<IntPtr, IntPtr>(ExportResultCallBack));
		if (PlatformSdkFunction.GetInstance().m_operateHandle != IntPtr.Zero)
		{
			m_operateHandle = PlatformSdkFunction.GetInstance().m_operateHandle;
			GetProcessList();
			UDPTransTool.GetInstance().InitDequeue();
			UnRegesiterReceiveCommunicateDataEvent();
			RegesiterReceiveCommunicateDataEvent();
			return 0;
		}
		return -536870902;
	}

	public virtual int InitAfterLoadSol()
	{
		return 0;
	}

	public int DefaultExecuteProcess()
	{
		LogHelper.objLog.Info("DefaultExecuteProcess start");
		int num = -1;
		if (!bExecuteOnceOrContinues)
		{
			num = ImvsPlatformSDK_API.IMVS_PF_ExecuteOnce_CS(m_operateHandle, null);
			if (num != 0)
			{
				LogHelper.objLog.Error("IMVS_PF_ExecuteOnce_CS errorcode :" + ImvsPlatformSDK_API.IMVS_PF_GetErrorMsg_CS(num));
			}
			else
			{
				LogHelper.objLog.Info("IMVS_PF_ExecuteOnce_CS executed");
			}
		}
		else if (!bExecuteContinues)
		{
			num = ImvsPlatformSDK_API.IMVS_PF_ContinousExecute_CS(m_operateHandle);
			if (num != 0)
			{
				LogHelper.objLog.Error("IMVS_PF_ContinousExecute_CS errorcode :" + ImvsPlatformSDK_API.IMVS_PF_GetErrorMsg_CS(num));
			}
			else
			{
				LogHelper.objLog.Info("IMVS_PF_ContinousExecute_CS executed");
			}
			if (bCrash)
			{
				num = 0;
				bCrash = false;
			}
			bExecuteContinues = true;
		}
		else
		{
			num = 0;
		}
		LogHelper.objLog.Info("DefaultExecuteProcess end");
		return num;
	}

	public void DefaultInitProcess(bool isExecute, bool isCrash)
	{
		bExecuteOnceOrContinues = isExecute;
		bExecuteContinues = false;
		bCrash = isCrash;
	}

	public int ExecuteProcessOnce(string processName, string strCommand = "")
	{
		if (!dictProcessID.ContainsKey(processName))
		{
			return -1;
		}
		return ImvsPlatformSDK_API.IMVS_PF_ExecuteOnce_V30_CS(m_operateHandle, dictProcessID[processName], strCommand);
	}

	public int ContinuousExecuteProcess(string processName)
	{
		if (!dictProcessID.ContainsKey(processName))
		{
			return -1;
		}
		return ImvsPlatformSDK_API.IMVS_PF_ContinousExecute_V30_CS(m_operateHandle, dictProcessID[processName]);
	}

	public int StopProcessExecute(string processName, uint nwaitime = 500u)
	{
		if (!dictProcessID.ContainsKey(processName))
		{
			return -1;
		}
		return ImvsPlatformSDK_API.IMVS_PF_StopExecute_V30_CS(m_operateHandle, dictProcessID[processName], nwaitime);
	}

	public void SetScriptContinuousExecuteInterval(uint nMilliSecond)
	{
		PlatformSdkFunction.GetInstance().ScriptContinusExecuteInterval = nMilliSecond;
	}

	public uint GetScriptContinuousExecuteInterval()
	{
		return PlatformSdkFunction.GetInstance().ScriptContinusExecuteInterval;
	}

	public void StartTryGlobalCommunicate()
	{
		if (!PlatformSdkFunction.GetInstance().GetRunMode())
		{
			return;
		}
		lock (_comLock)
		{
			if (!UDPTransTool.GetInstance().GetLocalUdpStatus())
			{
				LogHelper.objLog.Info("StartTryGlobalCommunicate start");
				if (PlatformSdkFunction.GetInstance().GetGlobalCommunicatePort(ref iGlobalScriptPort, ref iGloablCommPort) == 0 && UDPTransTool.GetInstance().StartUDPCommunicate(iGlobalScriptPort, iGloablCommPort) == 0)
				{
					UnRegesiterReceiveCommunicateDataEvent();
					RegesiterReceiveCommunicateDataEvent();
				}
			}
		}
	}

	public int StartGlobalCommunicate()
	{
		int num = 0;
		if (!PlatformSdkFunction.GetInstance().GetRunMode())
		{
			return num;
		}
		lock (_comLock)
		{
			if (!UDPTransTool.GetInstance().GetLocalUdpStatus())
			{
				num = PlatformSdkFunction.GetInstance().GetGlobalCommunicatePort(ref iGlobalScriptPort, ref iGloablCommPort);
				if (num != 0)
				{
					if (bGetUdpPortFlag)
					{
						return num;
					}
					if (objTokenSource != null)
					{
						objTokenSource.Dispose();
						objTokenSource = null;
					}
					objTokenSource = new CancellationTokenSource();
					bGetUdpPortFlag = true;
					Task.Run(() => StartUDPCommunicte());
				}
				else
				{
					num = UDPTransTool.GetInstance().StartUDPCommunicate(iGlobalScriptPort, iGloablCommPort);
				}
			}
		}
		return num;
	}

	public int SetGetPortCount(int nCount)
	{
		nGetUdpPortTryCount = nCount;
		return 0;
	}

	public int SetGetPortDelayTime(int nTime)
	{
		nGetUdpPortDelayTime = nTime;
		return 0;
	}

	private async Task StartUDPCommunicte()
	{
		try
		{
			int count = 0;
			int num = 0;
			while (count < nGetUdpPortTryCount)
			{
				lock (_comLock)
				{
					num = PlatformSdkFunction.GetInstance().GetGlobalCommunicatePort(ref iGlobalScriptPort, ref iGloablCommPort);
					if (num == 0)
					{
						num = UDPTransTool.GetInstance().StartUDPCommunicate(iGlobalScriptPort, iGloablCommPort);
						if (num == 0)
						{
							LogHelper.objLog.Info($"Get communicate port success,iGlobalScriptPort:{iGlobalScriptPort},iGloablCommPort:{iGloablCommPort}");
							break;
						}
					}
				}
				if (num != 0)
				{
					count++;
					await Task.Delay(nGetUdpPortDelayTime, objTokenSource.Token);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("StartUDPCommunicte task error," + ex.Message);
		}
		finally
		{
			bGetUdpPortFlag = false;
		}
	}

	public void RegesiterReceiveCommunicateDataEvent()
	{
		if (!bRegesiterReceiveEvent)
		{
			UDPTransTool.GetInstance().OnReceiveEvent += UserGlobalMethods_OnReceiveCommunicateDataEvent;
			bRegesiterReceiveEvent = true;
		}
	}

	public void UnRegesiterReceiveCommunicateDataEvent()
	{
		UDPTransTool.GetInstance().OnReceiveEvent -= UserGlobalMethods_OnReceiveCommunicateDataEvent;
		bRegesiterReceiveEvent = false;
	}

	public virtual void UserGlobalMethods_OnReceiveCommunicateDataEvent(ReceiveDataInfo dataInfo)
	{
	}

	public int SendCommDeviceData(string sendString, int deceiveID, int addressID = -1, DataType dataType = DataType.StringType)
	{
		if (string.IsNullOrEmpty(sendString))
		{
			return -1;
		}
		byte[] bytes = null;
		switch (dataType)
		{
		case DataType.StringType:
			bytes = PlatformSdkFunction.UTF8GetBytesPadZero(sendString);
			break;
		case DataType.IntType:
		{
			int[] array2 = Array.ConvertAll(sendString.Split(';'), (string x) => int.Parse(x));
			List<byte> tmpbytes = new List<byte>();
			Array.ForEach(array2, (int p) =>
			{
				tmpbytes.AddRange(BitConverter.GetBytes(p));
			});
			bytes = tmpbytes.ToArray();
			break;
		}
		case DataType.FloatType:
		{
			float[] array = Array.ConvertAll(sendString.Split(';'), (string x) => float.Parse(x));
			List<byte> tmpFbytes = new List<byte>();
			Array.ForEach(array, (float p) =>
			{
				tmpFbytes.AddRange(BitConverter.GetBytes(p));
			});
			bytes = tmpFbytes.ToArray();
			break;
		}
		case DataType.ByteType:
			bytes = Encoding.UTF8.GetBytes(sendString);
			break;
		}
		return PlatformSdkFunction.GetInstance().SendNormalData(bytes, deceiveID, addressID, (int)dataType);
	}

	public int SendCommDeviceData(byte[] sendBytes, int deceiveID, int addressID = -1, DataType dataType = DataType.ByteType)
	{
		return PlatformSdkFunction.GetInstance().SendNormalData(sendBytes, deceiveID, addressID, (int)dataType);
	}

	public int GetGlobalVariableIntValue(string paramName, ref int paramValue)
	{
		string variableValue = "";
		int globalVariable = PlatformSdkFunction.GetInstance().GetGlobalVariable(paramName, ref variableValue);
		if (globalVariable != 0)
		{
			return globalVariable;
		}
		if (!int.TryParse(variableValue, out paramValue))
		{
			return -536870911;
		}
		return globalVariable;
	}

	public int GetGlobalVariableFloatValue(string paramName, ref float paramValue)
	{
		string variableValue = "";
		int globalVariable = PlatformSdkFunction.GetInstance().GetGlobalVariable(paramName, ref variableValue);
		if (globalVariable != 0)
		{
			return globalVariable;
		}
		if (!float.TryParse(variableValue, out paramValue))
		{
			return -536870911;
		}
		return globalVariable;
	}

	public int GetGlobalVariableStringValue(string paramName, ref string paramValue)
	{
		return PlatformSdkFunction.GetInstance().GetGlobalVariable(paramName, ref paramValue);
	}

	public int SetGlobalVariableIntValue(string paramName, int paramValue)
	{
		return PlatformSdkFunction.GetInstance().SetGlobalVariable(paramName, paramValue.ToString());
	}

	public int SetGlobalVariableFloatValue(string paramName, float paramValue)
	{
		return PlatformSdkFunction.GetInstance().SetGlobalVariable(paramName, paramValue.ToString());
	}

	public int SetGlobalVariableStringValue(string paramName, string paramValue)
	{
		return PlatformSdkFunction.GetInstance().SetGlobalVariable(paramName, paramValue);
	}

	public int SetAllModuleResultRepor(bool bEnable)
	{
		return PlatformSdkFunction.GetInstance().SetModuleResultReport(0u, bEnable: true, bEnable ? 1 : 0);
	}

	public int SetModuleResultReport(uint nModuleID, bool bEnbale)
	{
		return PlatformSdkFunction.GetInstance().SetModuleResultReport(nModuleID, bEnbale);
	}

	public void GetProcessList()
	{
		try
		{
			ImvsSdkPFDefine.IMVS_PF_PROCESS_INFO_LIST procInfoList = default;
			if (!PlatformSdkFunction.GetInstance().GetAllProcess(ref procInfoList))
			{
				return;
			}
			dictProcessID.Clear();
			for (int i = 0; i < procInfoList.nNum; i++)
			{
				string strProcessName = procInfoList.astProcessInfo[i].strProcessName;
				if (dictProcessID.ContainsKey(strProcessName))
				{
					dictProcessID[strProcessName] = procInfoList.astProcessInfo[i].nProcessID;
				}
				else
				{
					dictProcessID.Add(strProcessName, procInfoList.astProcessInfo[i].nProcessID);
				}
			}
		}
		catch
		{
		}
	}

	public void ConsoleWrite(string content)
	{
		Debugger.Log(0, null, content);
	}

	public void Sleep(int millisecondsTimeout)
	{
		Thread.Sleep(millisecondsTimeout);
	}

	public virtual void ResultDataCallBack(IntPtr outputPlatformInfo, IntPtr puser)
	{
	}

	public virtual void ExportResultCallBack(IntPtr exportPlatformInfo, IntPtr puser)
	{
	}

	~UserGlobalMethods()
	{
		Dispose(dispose: false);
	}

	private void Dispose(bool dispose)
	{
		PlatformSdkFunction.GetInstance().ResultCallBack = null;
		m_operateHandle = IntPtr.Zero;
		UDPTransTool.GetInstance().OnReceiveEvent -= UserGlobalMethods_OnReceiveCommunicateDataEvent;
		UDPTransTool.GetInstance().Dispose();
		bRegesiterReceiveEvent = false;
		bGetUdpPortFlag = false;
		if (objTokenSource != null)
		{
			objTokenSource.Cancel();
			objTokenSource.Dispose();
			objTokenSource = null;
		}
		if (dictProcessExecuteResetEvent != null)
		{
			dictProcessExecuteResetEvent.Clear();
		}
		if (dispose)
		{
			GC.SuppressFinalize(this);
		}
	}

	public virtual void Dispose()
	{
		Dispose(dispose: true);
	}
}
