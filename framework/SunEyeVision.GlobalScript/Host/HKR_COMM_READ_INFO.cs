using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Support;

public struct HKR_COMM_READ_INFO
{
	public int read_flag;

	public IntPtr read_buffer;

	public int read_buffer_size;

	public int read_buffer_length;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] reserved;
}
