using System;

namespace SunEyeVision.GlobalScript.Support;

/// <summary>
/// EXE 形态通信（原厂 <c>VM.GlobalScript.Support.libHkrCommunication</c>）。
///
/// 原厂这里 P/Invoke 原生 <c>hkr_communication.dll</c>；该库是原厂自研、不随本产品分发。
/// 按“不引用原厂 DLL”的红线，这里保留原厂接线（类名与方法签名不变），
/// 实现改为显式不可用：EXE 形态在替代通信实现接入前不启用，调用方按返回码走失败分支。
/// 后续以开源实现复刻该协议后替换方法体，接线不动。
/// </summary>
public class libHkrCommunication
{
	/// <summary>EXE 形态未启用时统一返回的错误码（与平台错误码风格一致）。</summary>
	private const int NOT_ENABLED = unchecked((int)0xE0000007);

	public static int HKR_COMM_CreateHandle(ref IntPtr handle, int communication_type)
	{
		handle = IntPtr.Zero;
		return NOT_ENABLED;
	}

	public static int HKR_COMM_DestroyHandle(IntPtr handle)
	{
		return NOT_ENABLED;
	}

	public static int HKR_COMM_Init(IntPtr handle, IntPtr pst_init_info)
	{
		return NOT_ENABLED;
	}

	public static int HKR_COMM_Write(IntPtr handle, ref HKR_COMM_WRITE_INFO pst_write_info)
	{
		return NOT_ENABLED;
	}

	public static int HKR_COMM_Read(IntPtr handle, ref HKR_COMM_READ_INFO pst_read_info)
	{
		return NOT_ENABLED;
	}

	public static int HKR_COMM_SetOption(IntPtr handle, IntPtr pst_option_info)
	{
		return NOT_ENABLED;
	}

	public static int HKR_COMM_GetOption(IntPtr handle, ref HKR_COMM_OPTION_INFO pst_option_info)
	{
		return NOT_ENABLED;
	}

	public static int HKR_COMM_SetOptionList(IntPtr handle, IntPtr pst_option_info_list)
	{
		return NOT_ENABLED;
	}

	public static int HKR_COMM_GetOptionList(IntPtr handle, ref HKR_COMM_OPTION_INFO_LIST pst_option_info_list)
	{
		return NOT_ENABLED;
	}

	public static IntPtr HKR_COMM_GetLastErrorMsg(IntPtr handle, int msg_type)
	{
		return IntPtr.Zero;
	}
}
