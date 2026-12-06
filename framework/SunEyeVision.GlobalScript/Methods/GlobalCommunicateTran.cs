using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.GlobalScript.Methods;

public class GlobalCommunicateTran
{
	private static GlobalCommunicateTran _instance;

	private UDPTransTool _udpTransTool;

	public event OnReceiveEventHandler OnReceiveEvent;

	public static GlobalCommunicateTran GetInstance()
	{
		if (_instance == null)
		{
			_instance = new GlobalCommunicateTran();
		}
		return _instance;
	}

	public bool InitCommunicate()
	{
		if (_udpTransTool != null)
		{
			_udpTransTool.Dispose();
			_udpTransTool = null;
		}
		_udpTransTool = new UDPTransTool();
		return false;
	}

	public bool GetLocalUdpStatus()
	{
		if (_udpTransTool != null)
		{
			return _udpTransTool.GetLocalUdpStatus();
		}
		return false;
	}

	public int GetLocalPort()
	{
		if (_udpTransTool != null)
		{
			return _udpTransTool.iLocalPort;
		}
		return -1;
	}

	private void OnReceiveData(byte[] arg1, int len)
	{
		if (OnReceiveEvent != null)
		{
			List<byte> list = arg1.ToList();
			list.RemoveRange(len, arg1.Length - len);
			ReceiveDataInfo receiveDataInfo = new ReceiveDataInfo();
			receiveDataInfo.DeviceData = list.ToArray();
			OnReceiveEvent(receiveDataInfo);
		}
	}

	public void Dispose()
	{
		if (_udpTransTool != null)
		{
			_udpTransTool.Dispose();
		}
	}

	public bool SendData(int communicateIndex, string msg, string PlcAddress = null)
	{
		return false;
	}
}
