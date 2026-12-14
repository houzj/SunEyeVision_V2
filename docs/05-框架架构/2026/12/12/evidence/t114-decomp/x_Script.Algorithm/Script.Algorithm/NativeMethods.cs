using System;
using System.Runtime.InteropServices;

namespace Script.Algorithm;

public class NativeMethods
{
	private const string libzmq_x86 = "..\\PublicFile\\x86\\libzmq-v120-x86-4_3_2.dll";

	private const string libzmq_x64 = "libzmq-v120-x64-4_3_2.dll";

	public const string DIIPath = "libzmq-v120-x64-4_3_2.dll";

	private const string hkrzmq = "SMQComm.dll";

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr zmq_ctx_new();

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr zmq_socket(IntPtr context, int type);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_close(IntPtr socket);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_bind(IntPtr socket, string addr);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_connect(IntPtr socket, string addr);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_disconnect(IntPtr socket, string addr);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_setsockopt(IntPtr socket, int option, ref int optval, int optvallen);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_setsockopt(IntPtr socket, int option, IntPtr optval, int optvallen);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_getsockopt(IntPtr socket, int option, IntPtr optval, int optvallen);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_send(IntPtr socket, string msg, uint lenth, int flag);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_send(IntPtr socket, IntPtr msg, uint lenth, int flag);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_recv(IntPtr socket, IntPtr buffer, uint len, int flags);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_ctx_term(IntPtr context);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_msg_init(IntPtr msg);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_msg_recv(IntPtr msg, IntPtr socket, int flag);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int zmq_msg_close(IntPtr msg);

	[DllImport("libzmq-v120-x64-4_3_2.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern IntPtr zmq_msg_data(IntPtr msg);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Init(string pLogPath, int enumLogLevel);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Create(ref IntPtr pSocketHandle, int emWorkMode);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Close(IntPtr pSocketHandle);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Bind(IntPtr hSocketHandle, string pAddr);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Unbind(IntPtr hSocketHandle, string pAddr);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_SetSocketOpt(IntPtr hSocketHandle, int emOptType, ref int pInParam, int nParamLen);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_GetSocketOpt(IntPtr hSocketHandle, int emOptType, IntPtr pInParam, ref int nParamLen);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Connect(IntPtr hSocketHandle, string pAddr);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Disconnect(IntPtr hSocketHandle, string pAddr);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Send(IntPtr hSocketHandle, IntPtr pSendBuf, int nSendBufLen, int nSendTimeOut = 0);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_Recv(IntPtr hSocketHandle, IntPtr pRecvBuf, ref int nRecvBufLen, int nRecvTimeOut = 0);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern int HKR_MQ_RecvEx(IntPtr hSocketHandle, ref IntPtr pRecvBuf, ref int nRecvBufLen, int nRecvTimeOut = 0);

	[DllImport("SMQComm.dll", CallingConvention = CallingConvention.Cdecl)]
	public static extern string HKR_MQ_GetStrError(int nErrorCode);
}
