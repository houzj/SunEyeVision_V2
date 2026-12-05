using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Support;

public struct HKR_COMM_WRITE_INFO
{
	public IntPtr write_buffer;

	public int write_buffer_length;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] reserved;
}
