using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SunEyeVision.GlobalScript.Support;

public class HkrCommunicate : BaseZmqCommunicate
{
	private IntPtr _pOperateHandle;

	private HKR_COMM_INIT_INFO _struInitInfo;

	private bool _bInitSucceed = false;

	private Task zmqTask = null;

	private bool _dispose;

	private int receiveBufferSize = 10240;

	private CancellationTokenSource _tokenSource = new CancellationTokenSource();

	public event Action<byte[]> GetReceiveBytesEventHanlder = null;

	public HkrCommunicate(ZmqDataContext context)
		: base(context)
	{
		_pOperateHandle = IntPtr.Zero;
		_struInitInfo = default;
		_struInitInfo.option_info_list = default;
		_struInitInfo.option_info_list.ast_option_info = new HKR_COMM_OPTION_INFO[64];
		_struInitInfo.reserved = new int[4];
		_struInitInfo.option_info_list.reserved = new int[4];
		for (int i = 0; i < _struInitInfo.option_info_list.ast_option_info.Length; i++)
		{
			_struInitInfo.option_info_list.ast_option_info[i].reserved = new int[4];
		}
	}

	public override bool InitCommuncate()
	{
		try
		{
			string errorInfo = "";
			if (!InitHandle(HKR_COMM_COMMUNICATION_TYPE.HKR_COMM_COMMUNICATION_TYPE_ZeromqPair, ref errorInfo))
			{
				LogHelper.Error("libHkrCommunication InitHandle error " + errorInfo);
				return false;
			}
			if (!InitZeroMQ(zmqDataContext.ServerOrClient, zmqDataContext.ConnectionString, zmqDataContext.RcvTimout, zmqDataContext.WriteTimeOut, 0, ref errorInfo))
			{
				LogHelper.Error("libHkrCommunication InitZeroMQ error " + errorInfo);
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.Error("libHkrCommunication InitCommuncate error " + ex.Message);
			return false;
		}
	}

	public override bool SendData(string msg)
	{
		string errorcode = "";
		if (!SendStringData(msg, ref errorcode))
		{
			LogHelper.Error("libHkrCommunication SendData error " + errorcode);
			return false;
		}
		return true;
	}

	private void Dispose(bool dispose)
	{
		if (_dispose)
		{
			return;
		}
		if (dispose)
		{
			try
			{
				DestoryHandle();
			}
			catch (Exception ex)
			{
				LogHelper.Error("Dispose zmq error " + ex.Message);
			}
		}
		_dispose = true;
	}

	public override void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}

	private bool InitHandle(HKR_COMM_COMMUNICATION_TYPE communication_type, ref string errorInfo)
	{
		if (_pOperateHandle != IntPtr.Zero)
		{
			libHkrCommunication.HKR_COMM_DestroyHandle(_pOperateHandle);
		}
		if (libHkrCommunication.HKR_COMM_CreateHandle(ref _pOperateHandle, (int)communication_type) == 0)
		{
			return true;
		}
		errorInfo = getLastError();
		return false;
	}

	private bool DestoryHandle()
	{
		if (_pOperateHandle == IntPtr.Zero)
		{
			return false;
		}
		int num = libHkrCommunication.HKR_COMM_DestroyHandle(_pOperateHandle);
		_pOperateHandle = IntPtr.Zero;
		_bInitSucceed = false;
		return num == 0;
	}

	private bool InitZeroMQ(bool bServer, string strConnect, int iReadTime, int iWriteTime, int iLingerTime, ref string error)
	{
		if (_pOperateHandle == IntPtr.Zero)
		{
			return false;
		}
		if (_bInitSucceed)
		{
			return true;
		}
		bool result = false;
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		IntPtr intPtr3 = IntPtr.Zero;
		IntPtr intPtr4 = IntPtr.Zero;
		IntPtr intPtr5 = IntPtr.Zero;
		try
		{
			intPtr = Marshal.StringToBSTR(strConnect);
			if (bServer)
			{
				_struInitInfo.option_info_list.ast_option_info[0].option_type = 1;
			}
			else
			{
				_struInitInfo.option_info_list.ast_option_info[0].option_type = 3;
			}
			_struInitInfo.option_info_list.ast_option_info[0].option_value = intPtr;
			_struInitInfo.option_info_list.ast_option_info[0].option_value_length = strConnect.Length + 1;
			intPtr2 = Marshal.AllocHGlobal(4);
			byte[] bytes = BitConverter.GetBytes(iReadTime);
			Marshal.Copy(bytes, 0, intPtr2, bytes.Length);
			_struInitInfo.option_info_list.ast_option_info[1].option_type = 5;
			_struInitInfo.option_info_list.ast_option_info[1].option_value = intPtr2;
			_struInitInfo.option_info_list.ast_option_info[1].option_value_length = 4;
			intPtr3 = Marshal.AllocHGlobal(4);
			byte[] bytes2 = BitConverter.GetBytes(iWriteTime);
			Marshal.Copy(bytes, 0, intPtr3, bytes2.Length);
			_struInitInfo.option_info_list.ast_option_info[2].option_type = 6;
			_struInitInfo.option_info_list.ast_option_info[2].option_value = intPtr3;
			_struInitInfo.option_info_list.ast_option_info[2].option_value_length = 4;
			intPtr4 = Marshal.AllocHGlobal(4);
			byte[] bytes3 = BitConverter.GetBytes(iLingerTime);
			Marshal.Copy(bytes3, 0, intPtr4, bytes3.Length);
			_struInitInfo.option_info_list.ast_option_info[3].option_type = 7;
			_struInitInfo.option_info_list.ast_option_info[3].option_value = intPtr4;
			_struInitInfo.option_info_list.ast_option_info[3].option_value_length = 4;
			_struInitInfo.option_info_list.num = 4u;
			intPtr5 = Marshal.AllocHGlobal(Marshal.SizeOf(_struInitInfo));
			Marshal.StructureToPtr(_struInitInfo, intPtr5, fDeleteOld: true);
			if (libHkrCommunication.HKR_COMM_Init(_pOperateHandle, intPtr5) == 0)
			{
				_bInitSucceed = true;
				result = true;
				zmqTask = Task.Run(async () =>
				{
					await CallReceived();
				});
			}
			else
			{
				error = getLastError();
				_bInitSucceed = false;
				result = false;
			}
		}
		catch
		{
			result = false;
		}
		finally
		{
			ReleaseIntptr(intPtr);
			ReleaseIntptr(intPtr2);
			ReleaseIntptr(intPtr3);
			ReleaseIntptr(intPtr4);
			ReleaseIntptr(intPtr5);
		}
		return result;
	}

	private void ReleaseIntptr(IntPtr ptr)
	{
		if (ptr != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(ptr);
			ptr = IntPtr.Zero;
		}
	}

	private string getLastError()
	{
		try
		{
			IntPtr ptr = libHkrCommunication.HKR_COMM_GetLastErrorMsg(_pOperateHandle, 3);
			return Marshal.PtrToStringAnsi(ptr);
		}
		catch (Exception)
		{
			return "获取错误日志异常";
		}
	}

	private bool SendStringData(string msg, ref string errorcode)
	{
		if (_pOperateHandle == IntPtr.Zero)
		{
			errorcode = 3758096385u.ToString();
			return false;
		}
		if (!_bInitSucceed)
		{
			errorcode = 3758096385u.ToString();
			return false;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(msg);
		HKR_COMM_WRITE_INFO pst_write_info = new HKR_COMM_WRITE_INFO
		{
			write_buffer = Marshal.AllocHGlobal(bytes.Length)
		};
		Marshal.Copy(bytes, 0, pst_write_info.write_buffer, bytes.Length);
		pst_write_info.write_buffer_length = bytes.Length + 1;
		int num = libHkrCommunication.HKR_COMM_Write(_pOperateHandle, ref pst_write_info);
		Marshal.FreeHGlobal(pst_write_info.write_buffer);
		if (num == 0)
		{
			return true;
		}
		errorcode = getLastError();
		return false;
	}

	private async Task CallReceived()
	{
		while (!_dispose)
		{
			HKR_COMM_READ_INFO readInfo = new HKR_COMM_READ_INFO
			{
				read_buffer = Marshal.AllocHGlobal(receiveBufferSize),
				read_buffer_size = receiveBufferSize
			};
			try
			{
				if (libHkrCommunication.HKR_COMM_Read(_pOperateHandle, ref readInfo) != 0)
				{
					goto IL_01d8;
				}
				if (readInfo.read_buffer_length > receiveBufferSize)
				{
					receiveBufferSize = readInfo.read_buffer_length;
					LogHelper.Info("Receive data is too long, message maybe cutoff");
					continue;
				}
				byte[] buffer = new byte[readInfo.read_buffer_length];
				Marshal.Copy(readInfo.read_buffer, buffer, 0, buffer.Length);
				string message = zmqDataContext.Encod.GetString(buffer);
				if (GetReceiveData != null)
				{
					GetReceiveData(message);
				}
				goto IL_01d8;
				IL_01d8:
				await Task.Delay(TimeSpan.FromMilliseconds(30.0), _tokenSource.Token);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				LogHelper.Error("Receive data zmq error " + ex2.Message);
			}
			finally
			{
				Marshal.FreeCoTaskMem(readInfo.read_buffer);
			}
		}
	}
}
