using System;

namespace SunEyeVision.GlobalScript.Support;

/// <summary>
/// EXE 形态通信的底层入口（原厂 <c>VM.GlobalScript.Support.NativeMethods</c>）。
///
/// 原厂 P/Invoke 三代原生库：<c>libzmq-v120-*-4_3_2.dll</c>（ZeroMQ）、<c>SMQComm.dll</c>（消息队列）。
/// 这些库不随本产品分发，按“不引用原厂 DLL”的红线，保留原厂接线（类名与方法签名不变），
/// 实现改为显式不可用：EXE 形态在开源通信实现接入前不启用，调用方按返回码走失败分支。
/// 后续以 NetMQ（或自带开源 libzmq）复刻协议后替换方法体，接线不动。
/// </summary>
public class NativeMethods
{
	/// <summary>EXE 形态未启用时统一返回的错误码（与平台错误码风格一致）。</summary>
	private const int NOT_ENABLED = unchecked((int)0xE0000007);

	public static IntPtr zmq_ctx_new()
	{
		return IntPtr.Zero;
	}

	public static IntPtr zmq_socket(IntPtr context, int type)
	{
		return IntPtr.Zero;
	}

	public static int zmq_close(IntPtr socket)
	{
		return NOT_ENABLED;
	}

	public static int zmq_bind(IntPtr socket, string addr)
	{
		return NOT_ENABLED;
	}

	public static int zmq_connect(IntPtr socket, string addr)
	{
		return NOT_ENABLED;
	}

	public static int zmq_disconnect(IntPtr socket, string addr)
	{
		return NOT_ENABLED;
	}

	public static int zmq_setsockopt(IntPtr socket, int option, ref int optval, int optvallen)
	{
		return NOT_ENABLED;
	}

	public static int zmq_setsockopt(IntPtr socket, int option, IntPtr optval, int optvallen)
	{
		return NOT_ENABLED;
	}

	public static int zmq_getsockopt(IntPtr socket, int option, IntPtr optval, int optvallen)
	{
		return NOT_ENABLED;
	}

	public static int zmq_send(IntPtr socket, string msg, uint lenth, int flag)
	{
		return NOT_ENABLED;
	}

	public static int zmq_send(IntPtr socket, IntPtr msg, uint lenth, int flag)
	{
		return NOT_ENABLED;
	}

	public static int zmq_recv(IntPtr socket, IntPtr buffer, uint len, int flags)
	{
		return NOT_ENABLED;
	}

	public static int zmq_ctx_term(IntPtr context)
	{
		return NOT_ENABLED;
	}

	public static int zmq_msg_init(IntPtr msg)
	{
		return NOT_ENABLED;
	}

	public static int zmq_msg_recv(IntPtr msg, IntPtr socket, int flag)
	{
		return NOT_ENABLED;
	}

	public static int zmq_msg_close(IntPtr msg)
	{
		return NOT_ENABLED;
	}

	public static IntPtr zmq_msg_data(IntPtr msg)
	{
		return IntPtr.Zero;
	}

	public static int HKR_MQ_Create(ref IntPtr pSocketHandle, int emWorkMode)
	{
		pSocketHandle = IntPtr.Zero;
		return NOT_ENABLED;
	}

	public static int HKR_MQ_Close(IntPtr pSocketHandle)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_Bind(IntPtr hSocketHandle, string pAddr)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_Unbind(IntPtr hSocketHandle, string pAddr)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_SetSocketOpt(IntPtr hSocketHandle, int emOptType, ref int pInParam, int nParamLen)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_GetSocketOpt(IntPtr hSocketHandle, Libzmq.ENUM_HKR_OPT_TYPE emOptType, ref string pInParam, ref int nParamLen)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_Connect(IntPtr hSocketHandle, string pAddr)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_Disconnect(IntPtr hSocketHandle, string pAddr)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_Send(IntPtr hSocketHandle, IntPtr pSendBuf, int nSendBufLen, int nSendTimeOut = 0)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_Recv(IntPtr hSocketHandle, IntPtr pRecvBuf, ref int nRecvBufLen, int nRecvTimeOut = 0)
	{
		return NOT_ENABLED;
	}

	public static int HKR_MQ_RecvEx(IntPtr hSocketHandle, ref IntPtr pRecvBuf, ref int nRecvBufLen, int nRecvTimeOut = 0)
	{
		return NOT_ENABLED;
	}

	public static string HKR_MQ_GetStrError(int nErrorCode)
	{
		return "EXE 形态通信未启用（原生通信库不在产品内）";
	}

	public static int HKR_MQ_Init(IntPtr pLogPath, Libzmq.ENUM_HKR_LOG_LEVEL enumLogLevel)
	{
		return NOT_ENABLED;
	}
}
