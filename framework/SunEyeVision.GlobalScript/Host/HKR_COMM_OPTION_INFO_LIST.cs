using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Support;

public struct HKR_COMM_OPTION_INFO_LIST
{
	public uint num;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 64, ArraySubType = UnmanagedType.Struct)]
	public HKR_COMM_OPTION_INFO[] ast_option_info;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] reserved;
}
