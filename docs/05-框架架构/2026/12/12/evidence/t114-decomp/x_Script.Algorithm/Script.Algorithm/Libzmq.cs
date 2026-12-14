using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Script.Algorithm;

public class Libzmq
{
	public const int ZmqMsgTSize = 32;

	public static IntPtr zmq_ctx_new()
	{
		return NativeMethods.zmq_ctx_new();
	}

	public static IntPtr zmq_socket(IntPtr pContext, int nType)
	{
		return NativeMethods.zmq_socket(pContext, nType);
	}

	public static int zmq_close(IntPtr pSocket)
	{
		return NativeMethods.zmq_close(pSocket);
	}

	public static int zmq_bind(IntPtr pSocket, string strAddress)
	{
		return NativeMethods.zmq_bind(pSocket, strAddress);
	}

	public static int zmq_connect(IntPtr pSocket, string strAddress)
	{
		return NativeMethods.zmq_connect(pSocket, strAddress);
	}

	public static int zmq_disconnect(IntPtr pSocket, string strAddress)
	{
		return NativeMethods.zmq_disconnect(pSocket, strAddress);
	}

	public static int zmq_setsockopt(IntPtr pSocket, int nOption, ref int nOptval, int nOptvallen)
	{
		return NativeMethods.zmq_setsockopt(pSocket, nOption, ref nOptval, nOptvallen);
	}

	public static int zmq_setsockopt(IntPtr pSocket, int nOption, IntPtr pOptval, int nOptvallen)
	{
		return NativeMethods.zmq_setsockopt(pSocket, nOption, pOptval, nOptvallen);
	}

	public static int zmq_send(IntPtr pSocket, [MarshalAs(UnmanagedType.LPStr)] string strMsg, uint nLenth, int nFlag)
	{
		return NativeMethods.zmq_send(pSocket, strMsg, nLenth, nFlag);
	}

	public static int zmq_sendEx(IntPtr pSocket, string msg, uint nLenth, int nFlag)
	{
		IntPtr intPtr = Marshal.AllocHGlobal((int)nLenth);
		Marshal.Copy(Encoding.UTF8.GetBytes(msg), 0, intPtr, (int)nLenth);
		int result = NativeMethods.zmq_send(pSocket, intPtr, nLenth, nFlag);
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public static int zmq_recv(IntPtr pSocket, IntPtr pBuffer, uint nLength, int nFlag)
	{
		return NativeMethods.zmq_recv(pSocket, pBuffer, nLength, nFlag);
	}

	public static int zmq_ctx_term(IntPtr pSocket)
	{
		return NativeMethods.zmq_ctx_term(pSocket);
	}

	public static int zmq_msg_init(IntPtr pMsg)
	{
		return NativeMethods.zmq_msg_init(pMsg);
	}

	public static int zmq_msg_close(IntPtr pMsg)
	{
		return NativeMethods.zmq_msg_close(pMsg);
	}

	public static IntPtr zmq_msg_data(IntPtr pMsg)
	{
		return NativeMethods.zmq_msg_data(pMsg);
	}

	public static int zmq_msg_recv(IntPtr pMsg, IntPtr pSocket, int flag)
	{
		return NativeMethods.zmq_msg_recv(pMsg, pSocket, flag);
	}

	public static int HkrInit(string logpath, int errorLevel)
	{
		return NativeMethods.HKR_MQ_Init(logpath, errorLevel);
	}

	public static IntPtr HkrCreate(int nType, ref int nret)
	{
		IntPtr pSocketHandle = IntPtr.Zero;
		nret = NativeMethods.HKR_MQ_Create(ref pSocketHandle, nType);
		return pSocketHandle;
	}

	public static int HkrClose(IntPtr pSocket)
	{
		return NativeMethods.HKR_MQ_Close(pSocket);
	}

	public static int HkrBind(IntPtr pSocket, string strAddress)
	{
		return NativeMethods.HKR_MQ_Bind(pSocket, strAddress);
	}

	public static int HkrUnBind(IntPtr pSocket, string strAddress)
	{
		return NativeMethods.HKR_MQ_Unbind(pSocket, strAddress);
	}

	public static int HkrConnect(IntPtr pSocket, string strAddress)
	{
		return NativeMethods.HKR_MQ_Connect(pSocket, strAddress);
	}

	public static int HkrDisConnect(IntPtr pSocket, string strAddress)
	{
		return NativeMethods.HKR_MQ_Disconnect(pSocket, strAddress);
	}

	public static int HkrSetSocketOpt(IntPtr pSocket, int nOption, ref int nOptval, int nOptvallen)
	{
		return NativeMethods.HKR_MQ_SetSocketOpt(pSocket, nOption, ref nOptval, nOptvallen);
	}

	public static int HkrGetSocketOpt(IntPtr pSocket, int nOption, ref string nOptval)
	{
		int nParamLen = 40;
		IntPtr intPtr = Marshal.AllocHGlobal(nParamLen);
		int num = NativeMethods.HKR_MQ_GetSocketOpt(pSocket, nOption, intPtr, ref nParamLen);
		if (num != 0)
		{
			return num;
		}
		nOptval = Marshal.PtrToStringAnsi(intPtr);
		Marshal.FreeHGlobal(intPtr);
		return num;
	}

	public static int HkrSend(IntPtr pSocket, string msg, int nFlag)
	{
		if (string.IsNullOrEmpty(msg))
		{
			return -1;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(msg);
		IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
		Marshal.Copy(bytes, 0, intPtr, bytes.Length);
		int result = NativeMethods.HKR_MQ_Send(pSocket, intPtr, bytes.Length, nFlag);
		Marshal.FreeHGlobal(intPtr);
		return result;
	}

	public static int HkrReceive(IntPtr pSocket, ref IntPtr pBuffer, ref int nLength)
	{
		return NativeMethods.HKR_MQ_RecvEx(pSocket, ref pBuffer, ref nLength);
	}
}
