using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SunEyeVision.GlobalScript.Methods;

public class UDPTransTool : IDisposable
{
	private IPEndPoint destIPEndPoint;

	private Socket objUDPSocket;

	private Thread receiveThread;

	private bool receiveProcess;

	private const int iReceiveBufferSize = 10240;

	private const string strLocalIP = "127.0.0.1";

	public int iLocalPort = -1;

	private const int iProtocollHeadLen = 11;

	private const int iProtocolHeadLenIndex = 3;

	private const int iReceiveErrorCount = 3;

	private readonly ConcurrentQueue<object> objDataQueue = new ConcurrentQueue<object>();

	private bool queueTaskCancel;

	private Task queueTask;

	private const int maxQueueCount = 500;

	private object objLock = new object();

	private static UDPTransTool _instance;

	public event Action<ReceiveDataInfo> OnReceiveEvent;

	public static UDPTransTool GetInstance()
	{
		if (_instance == null)
		{
			_instance = new UDPTransTool();
		}
		return _instance;
	}

	private int InitUDPClientSocket()
	{
		try
		{
			lock (objLock)
			{
				if (iLocalPort <= 0 || string.IsNullOrEmpty("127.0.0.1"))
				{
					LogHelper.objLog.Error(string.Format("Start udp faild,ip:{0} port:{1}", "127.0.0.1", iLocalPort));
					return -1;
				}
				if (objUDPSocket != null && objUDPSocket.IsBound)
				{
					return 0;
				}
				objUDPSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
				IPEndPoint localEP = new IPEndPoint(IPAddress.Parse("127.0.0.1"), iLocalPort);
				objUDPSocket.Bind(localEP);
				if (receiveThread == null)
				{
					receiveThread = new Thread(ReceiveData);
					receiveProcess = true;
					receiveThread.IsBackground = true;
					receiveThread.Start();
					queueTaskCancel = false;
					StartDataQueue();
				}
				LogHelper.objLog.Info("UDP InitUDPClientSocket Data Succeed,Bind Port:" + iLocalPort);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("UDP InitUDPClientSocket Data Error," + ex.Message);
			return -1;
		}
		return 0;
	}

	public int StartUDPCommunicate(int localPort, int destPort)
	{
		if (destIPEndPoint == null)
		{
			destIPEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), destPort);
		}
		iLocalPort = localPort;
		return InitUDPClientSocket();
	}

	public bool GetLocalUdpStatus()
	{
		if (destIPEndPoint == null)
		{
			return false;
		}
		return receiveProcess;
	}

	private void ReceiveData()
	{
		List<byte> list = new List<byte>();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		try
		{
			while (receiveProcess)
			{
				try
				{
					if (!objUDPSocket.Poll(-1, SelectMode.SelectRead))
					{
						continue;
					}
					EndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);
					byte[] array = new byte[10240];
					int num4 = objUDPSocket.ReceiveFrom(array, ref remoteEP);
					if (OnReceiveEvent == null)
					{
						goto IL_01d7;
					}
					num = list.Count;
					list.AddRange(array);
					list.RemoveRange(num + num4, list.Count - num - num4);
					if (list.Count < 11)
					{
						list.Clear();
						string msg = "";
						list.ForEach((byte x) =>
						{
							msg += x.ToString("X2");
						});
						LogHelper.objLog.Error("udp receive data error " + msg);
						continue;
					}
					list.Reverse(3, 8);
					int num5 = (int)BitConverter.ToInt64(list.ToArray(), 3);
					if (list.Count < 11 + num5)
					{
						num3++;
						list.Reverse(3, 8);
						string msg2 = "";
						list.ForEach((byte x) =>
						{
							msg2 += x.ToString("X2");
						});
						LogHelper.objLog.Info("udp receive data too long " + msg2);
						if (num3 > 3)
						{
							num3 = 0;
							list.Clear();
						}
						continue;
					}
					num3 = 0;
					ReceiveDataInfo receiveDataInfo = new ReceiveDataInfo();
					receiveDataInfo.CommunicateType = (CommunicateType)list[0];
					receiveDataInfo.DeviceID = list[1];
					receiveDataInfo.DeviceAddressID = list[2];
					list.RemoveRange(0, 11);
					receiveDataInfo.DeviceData = list.Take(num5).ToArray();
					Enqueue(receiveDataInfo);
					list.RemoveRange(0, num5);
					if (list.Count > 0)
					{
						if (num2 > 3)
						{
							num2 = 0;
							list.Clear();
						}
						else
						{
							num2++;
						}
					}
					else
					{
						num2 = 0;
					}
					goto IL_01d7;
					IL_01d7:
					array = null;
				}
				catch (Exception ex)
				{
					list.Clear();
					num2 = 0;
					num3 = 0;
					LogHelper.objLog.Error("UDP Receive Data Error," + ex.Message);
				}
			}
		}
		catch (ThreadAbortException)
		{
			LogHelper.objLog.Error("UDP ReceiveThread Stop Exception");
		}
		catch (Exception ex3)
		{
			LogHelper.objLog.Error("UDP Receive Data Error," + ex3.Message);
		}
	}

	public void InitDequeue()
	{
		queueTaskCancel = false;
		StartDataQueue();
	}

	public object Dequeue()
	{
		object result = null;
		objDataQueue.TryDequeue(out result);
		return result;
	}

	public void Enqueue(IntPtr ptrData)
	{
		if (!(ptrData == IntPtr.Zero))
		{
			IMVS_COMMU_REPORT_DATA_INFO iMVS_COMMU_REPORT_DATA_INFO = (IMVS_COMMU_REPORT_DATA_INFO)Marshal.PtrToStructure(ptrData, typeof(IMVS_COMMU_REPORT_DATA_INFO));
			if (!(iMVS_COMMU_REPORT_DATA_INFO.pData == IntPtr.Zero) && iMVS_COMMU_REPORT_DATA_INFO.nLen > 1)
			{
				byte[] array = new byte[iMVS_COMMU_REPORT_DATA_INFO.nLen];
				Marshal.Copy(iMVS_COMMU_REPORT_DATA_INFO.pData, array, 0, iMVS_COMMU_REPORT_DATA_INFO.nLen);
				ReceiveDataInfo receiveDataInfo = new ReceiveDataInfo();
				receiveDataInfo.CommunicateType = (CommunicateType)iMVS_COMMU_REPORT_DATA_INFO.nType;
				receiveDataInfo.DeviceID = array[0];
				receiveDataInfo.DeviceAddressID = array[1];
				receiveDataInfo.DeviceAddressID = ((receiveDataInfo.DeviceAddressID == 255) ? (-1) : receiveDataInfo.DeviceAddressID);
				receiveDataInfo.DeviceData = array.Skip(2).ToArray();
				Enqueue(receiveDataInfo);
			}
		}
	}

	public void Enqueue(object data)
	{
		if (objDataQueue.Count <= 500)
		{
			objDataQueue.Enqueue(data);
		}
	}

	private void StartDataQueue()
	{
		if (queueTask != null)
		{
			return;
		}
		queueTask = new Task(() =>
		{
			while (!queueTaskCancel)
			{
				if (!objDataQueue.IsEmpty)
				{
					DoDataDequeue();
				}
				Thread.Sleep(1);
			}
		}, TaskCreationOptions.LongRunning);
		queueTask.Start();
	}

	public void StopDataQueue()
	{
		queueTaskCancel = true;
		if (queueTask != null)
		{
			queueTask.Wait(10000);
			queueTask = null;
		}
		if (!objDataQueue.IsEmpty)
		{
			object result = null;
			while (objDataQueue.TryDequeue(out result))
			{
			}
		}
	}

	private void DoDataDequeue()
	{
		try
		{
			object obj = Dequeue();
			if (obj != null && OnReceiveEvent != null && obj is ReceiveDataInfo)
			{
				OnReceiveEvent(obj as ReceiveDataInfo);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message);
		}
	}

	public bool SendUdpDataInfo(string msg, Encoding encod)
	{
		if (objUDPSocket != null && destIPEndPoint != null && msg != null)
		{
			return objUDPSocket.SendTo(encod.GetBytes(msg), destIPEndPoint) >= 0;
		}
		return false;
	}

	public bool SendUdpDataInfo(byte[] bytes)
	{
		if (objUDPSocket != null && destIPEndPoint != null && bytes != null)
		{
			return objUDPSocket.SendTo(bytes, destIPEndPoint) >= 0;
		}
		return false;
	}

	private int FindNextAvailableUDPPort(int startPort)
	{
		int num = startPort;
		bool flag = true;
		try
		{
			IPEndPoint[] activeUdpListeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveUdpListeners();
			do
			{
				if (!flag)
				{
					num++;
					flag = true;
				}
				if (activeUdpListeners == null)
				{
					break;
				}
				IPEndPoint[] array = activeUdpListeners;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Port == num)
					{
						flag = false;
						break;
					}
				}
			}
			while (!flag && num < 65535);
			if (!flag)
			{
				return -1;
			}
			return num;
		}
		catch (Exception)
		{
			return -1;
		}
	}

	private int FindNextAvailableTCPPort(int startPort)
	{
		int num = startPort;
		bool flag = true;
		try
		{
			IPEndPoint[] activeTcpListeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
			do
			{
				if (!flag)
				{
					num++;
					flag = true;
				}
				IPEndPoint[] array = activeTcpListeners;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Port == num)
					{
						flag = false;
						break;
					}
				}
			}
			while (!flag && num < 65535);
			if (!flag)
			{
				throw new ApplicationException("Not able to find a free TCP port.");
			}
			return num;
		}
		catch
		{
			return -1;
		}
	}

	public void Dispose()
	{
		receiveProcess = false;
		destIPEndPoint = null;
		if (objUDPSocket != null)
		{
			try
			{
				objUDPSocket.Shutdown(SocketShutdown.Both);
				objUDPSocket.Close();
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("UDP Dispose Error," + ex.Message);
			}
			objUDPSocket.Dispose();
			objUDPSocket = null;
		}
		if (receiveThread != null)
		{
			receiveThread.Abort();
			receiveThread.Join();
			receiveThread = null;
		}
		StopDataQueue();
	}
}
