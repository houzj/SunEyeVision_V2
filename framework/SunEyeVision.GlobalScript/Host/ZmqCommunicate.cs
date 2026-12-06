using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace SunEyeVision.GlobalScript.Support;

public class ZmqCommunicate(ZmqDataContext context) : BaseZmqCommunicate(context)
{
	private bool _dispose;

	private IntPtr context;

	private IntPtr socket;

	private Task zmqTask;

	private IntPtr zmqMsg;

	private CancellationTokenSource _tokenSource = new CancellationTokenSource();

	private const int receiveBufferSize = 10240;

	private const int readDataTimeOut = 50;

	private const int receiveTimeOut = 3000;

	private readonly object lockObj = new object();

	public override bool InitCommuncate()
	{
		try
		{
			context = Libzmq.zmq_ctx_new();
			socket = Libzmq.zmq_socket(context, zmqDataContext.ZmqType);
			zmqMsg = Marshal.AllocHGlobal(32);
			int nOptval = zmqDataContext.RcvTimout;
			int nOptval2 = zmqDataContext.WriteTimeOut;
			if (Libzmq.zmq_setsockopt(socket, 27, ref nOptval, 4) != 0)
			{
				LogHelper.Error("global script start：mq receive time set faild！");
				return false;
			}
			if (Libzmq.zmq_setsockopt(socket, 28, ref nOptval2, 4) != 0)
			{
				LogHelper.Error("global script start：mq write time set faild！");
				return false;
			}
			int num = -1;
			if (zmqDataContext.ServerOrClient)
			{
				num = Libzmq.zmq_bind(socket, zmqDataContext.ConnectionString);
				if (num != 0)
				{
					LogHelper.Error($"Global Script Start Zmq Listen Faild:{zmqDataContext.ConnectionString},ReturnCode:{num}");
					return false;
				}
			}
			else
			{
				num = Libzmq.zmq_connect(socket, zmqDataContext.ConnectionString);
				if (num != 0)
				{
					LogHelper.Error($"Global Script Start Zmq Connect Faild:{zmqDataContext.ConnectionString},ReturnCode:{num}");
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
			LogHelper.Error("Init ZMQ Error " + ex.ToString());
			return false;
		}
		return true;
	}

	public async Task CallReceived()
	{
		while (!_dispose)
		{
			IntPtr bufferPtr = Marshal.AllocHGlobal(10240);
			try
			{
				int bytesReceived = Libzmq.zmq_recv(socket, bufferPtr, 10240u, 0);
				if (bytesReceived <= 0)
				{
					continue;
				}
				if (bytesReceived > 10240)
				{
					LogHelper.Info("Receive data is too long, message maybe cutoff");
					continue;
				}
				byte[] buffer = new byte[bytesReceived];
				Marshal.Copy(bufferPtr, buffer, 0, bytesReceived);
				string message = zmqDataContext.Encod.GetString(buffer);
				if (GetReceiveData != null)
				{
					GetReceiveData(message);
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				LogHelper.Error("Receive data zmq error " + ex2.Message);
			}
			finally
			{
				Marshal.FreeCoTaskMem(bufferPtr);
				await Task.Delay(TimeSpan.FromMilliseconds(30.0), _tokenSource.Token);
			}
		}
	}

	public async Task CallReceivedEx()
	{
		while (!_dispose)
		{
			int rc = Libzmq.zmq_msg_init(zmqMsg);
			if (rc == -1)
			{
				continue;
			}
			int bytesReceived = Libzmq.zmq_msg_recv(zmqMsg, socket, 0);
			if (bytesReceived >= 0)
			{
				byte[] buffer = new byte[bytesReceived];
				Marshal.Copy(Libzmq.zmq_msg_data(zmqMsg), buffer, 0, bytesReceived);
				string msg = zmqDataContext.Encod.GetString(buffer);
				if (GetReceiveData != null)
				{
					GetReceiveData(msg);
				}
			}
			Libzmq.zmq_msg_close(zmqMsg);
			await Task.Delay(TimeSpan.FromMilliseconds(30.0), _tokenSource.Token);
		}
	}

	~ZmqCommunicate()
	{
		Dispose(dispose: false);
	}

	public uint AyscSendMessage(string msg, uint seqID, int cmdID, int receiveTime)
	{
		lock (lockObj)
		{
			uint num = 0u;
			try
			{
				if (!SendData(msg))
				{
					return 3758096647u;
				}
				int num2 = 0;
				while (num2 < 3000 && !_dispose)
				{
					IntPtr intPtr = Marshal.AllocHGlobal(10240);
					try
					{
						int num3 = Libzmq.zmq_recv(socket, intPtr, 10240u, 0);
						num2 += 50;
						if (num3 > 0)
						{
							if (num3 > 10240)
							{
								LogHelper.Info("Receive data is too long, message maybe cutoff");
								num = 3758096650u;
								break;
							}
							byte[] array = new byte[num3];
							Marshal.Copy(intPtr, array, 0, num3);
							string strCommandMsg = zmqDataContext.Encod.GetString(array);
							int cmdID2 = 0;
							uint seqID2 = 0u;
							num = PraseJsonData(strCommandMsg, out seqID2, out cmdID2);
							if (num != 0)
							{
								LogHelper.Error("PraseJsonData error,iret = " + num);
								break;
							}
							if (seqID2 != seqID)
							{
								LogHelper.Info($"PraseJsonData fail, protocol error. seqID{seqID} != seqRet{seqID2}");
							}
							else if (cmdID2 != cmdID)
							{
								LogHelper.Error($"PraseJsonData fail, protocol error. cmdID{cmdID} != cmdRet{cmdID2}");
								break;
							}
						}
						else
						{
							num = 3758096648u;
						}
					}
					catch (Exception ex)
					{
						LogHelper.Error("Receive data zmq error " + ex.Message);
					}
					finally
					{
						Marshal.FreeHGlobal(intPtr);
					}
				}
				if (num == 3758096648u)
				{
					LogHelper.Error("Receive time out " + 3000);
				}
			}
			catch (Exception ex2)
			{
				LogHelper.Error("AyscSendMessage Error,error = " + ex2.Message);
				num = 3758096639u;
			}
			return num;
		}
	}

	private uint PraseJsonData(string strCommandMsg, out uint seqID, out int cmdID)
	{
		uint result = 0u;
		seqID = 0u;
		cmdID = 0;
		try
		{
			dynamic val = JsonConvert.DeserializeObject(strCommandMsg);
			if (val == null)
			{
				result = 3758096385u;
			}
			else if (val.head == null)
			{
				result = 3758096385u;
			}
			else
			{
				string s = val.head.command;
				string s2 = val.head.seqId;
				string text = val.head.errorCode;
				uint.TryParse(s2, out seqID);
				int.TryParse(s, out cmdID);
				bool flag = false;
			}
		}
		catch (Exception ex)
		{
			LogHelper.Error("PraseJsonData Error,error = " + ex.Message);
			result = 3758096639u;
		}
		return result;
	}

	public override bool SendData(string msg)
	{
		int num = Libzmq.zmq_sendEx(socket, msg, (uint)zmqDataContext.Encod.GetBytes(msg).Length, 0);
		return num >= 0;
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
			if (zmqMsg != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(zmqMsg);
				zmqMsg = IntPtr.Zero;
			}
			Libzmq.zmq_close(socket);
			Libzmq.zmq_ctx_term(context);
			LogHelper.Info("Dispose zmq success");
		}
		catch (Exception ex)
		{
			LogHelper.Error("Dispose zmq error " + ex.Message);
		}
	}

	public override void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}
}
