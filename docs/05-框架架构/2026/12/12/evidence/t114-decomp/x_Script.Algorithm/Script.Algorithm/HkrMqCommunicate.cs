using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Script.Algorithm;

public class HkrMqCommunicate(ZmqDataContext context) : BaseZmqCommunicate(context)
{
	private const int receiveBufferSize = 10240;

	private const int readDataTimeOut = 50;

	private const int receiveTimeOut = 3000;

	private bool _dispose;

	private IntPtr socket;

	private IntPtr receiveBufferPtr = IntPtr.Zero;

	private Task zmqTask;

	private CancellationTokenSource _tokenSource = new CancellationTokenSource();

	private readonly object lockObj = new object();

	public override bool InitCommuncate()
	{
		try
		{
			int nret = 0;
			socket = Libzmq.HkrCreate(zmqDataContext.ZmqType, ref nret);
			if (nret != 0)
			{
				LogHelper.objLog.Error("global script start：create hkr mq faild！");
				return false;
			}
			int nOptval = zmqDataContext.RcvTimout;
			int nOptval2 = zmqDataContext.WriteTimeOut;
			if (Libzmq.HkrSetSocketOpt(socket, 0, ref nOptval, 4) != 0)
			{
				LogHelper.objLog.Error("global script start：mq receive time set faild！");
				return false;
			}
			if (Libzmq.HkrSetSocketOpt(socket, 1, ref nOptval2, 4) != 0)
			{
				LogHelper.objLog.Error("global script start：mq write time set faild！");
				return false;
			}
			int num = -1;
			if (zmqDataContext.ServerOrClient)
			{
				num = Libzmq.HkrBind(socket, zmqDataContext.ConnectionString);
				if (num != 0)
				{
					LogHelper.objLog.Error($"Global Script Start Zmq Listen Faild:{zmqDataContext.ConnectionString},ReturnCode:{num}");
					return false;
				}
			}
			else
			{
				num = Libzmq.HkrConnect(socket, zmqDataContext.ConnectionString);
				if (num != 0)
				{
					LogHelper.objLog.Error($"Global Script Start Zmq Connect Faild:{zmqDataContext.ConnectionString},ReturnCode:{num}");
					return false;
				}
			}
			if (zmqDataContext.StartReceiveTask)
			{
				zmqTask = Task.Run(async () =>
				{
					await CallReceived();
				});
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("Init ZMQ Error " + ex.ToString());
			return false;
		}
		return true;
	}

	public async Task CallReceived()
	{
		while (!_dispose)
		{
			try
			{
				int bytesReceived = 0;
				if (Libzmq.HkrReceive(socket, ref receiveBufferPtr, ref bytesReceived) == 0 && bytesReceived > 0)
				{
					byte[] array = new byte[bytesReceived];
					Marshal.Copy(receiveBufferPtr, array, 0, bytesReceived);
					string obj = zmqDataContext.Encod.GetString(array);
					if (GetReceiveData != null)
					{
						GetReceiveData(obj);
					}
				}
				await Task.Delay(TimeSpan.FromMilliseconds(30.0), _tokenSource.Token);
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("Receive data zmq error " + ex.Message);
			}
		}
	}

	public override bool ReceiveData(ref string msg)
	{
		try
		{
			int nLength = 0;
			if (Libzmq.HkrReceive(socket, ref receiveBufferPtr, ref nLength) == 0 && nLength > 0)
			{
				byte[] array = new byte[nLength];
				Marshal.Copy(receiveBufferPtr, array, 0, nLength);
				msg = zmqDataContext.Encod.GetString(array);
				return true;
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("Receive data zmq error " + ex.Message);
		}
		return false;
	}

	public override bool SendData(string msg)
	{
		int num = Libzmq.HkrSend(socket, msg, 0);
		return num >= 0;
	}

	~HkrMqCommunicate()
	{
		Dispose(dispose: false);
	}

	private void Dispose(bool dispose)
	{
		if (_dispose || !dispose)
		{
			return;
		}
		_dispose = true;
		try
		{
			if (!zmqDataContext.ServerOrClient)
			{
				Libzmq.HkrDisConnect(socket, zmqDataContext.ConnectionString);
			}
			Libzmq.HkrClose(socket);
			LogHelper.objLog.Info("Dispose zmq success");
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("Dispose zmq error " + ex.Message);
		}
	}

	public override void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}
}
