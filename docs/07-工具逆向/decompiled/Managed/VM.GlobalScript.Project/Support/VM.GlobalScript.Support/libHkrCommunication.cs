using System;
using System.Runtime.InteropServices;

namespace VM.GlobalScript.Support;

public class libHkrCommunication
{
	public const string ZeroMQPath = "hkr_communication.dll";

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_CreateHandle(ref IntPtr handle, int communication_type);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_DestroyHandle(IntPtr handle);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_Init(IntPtr handle, IntPtr pst_init_info);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_Write(IntPtr handle, ref HKR_COMM_WRITE_INFO pst_write_info);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_Read(IntPtr handle, ref HKR_COMM_READ_INFO pst_read_info);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_SetOption(IntPtr handle, IntPtr pst_option_info);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_GetOption(IntPtr handle, ref HKR_COMM_OPTION_INFO pst_option_info);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_SetOptionList(IntPtr handle, IntPtr pst_option_info_list);

	[DllImport("hkr_communication.dll")]
	public static extern int HKR_COMM_GetOptionList(IntPtr handle, ref HKR_COMM_OPTION_INFO_LIST pst_option_info_list);

	[DllImport("hkr_communication.dll")]
	public static extern IntPtr HKR_COMM_GetLastErrorMsg(IntPtr handle, int msg_type);
}
