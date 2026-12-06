using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Support;

public struct HKR_COMM_OPTION_INFO
{
	public int option_type;

	public IntPtr option_value;

	public int option_value_size;

	public int option_value_length;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] reserved;
}
