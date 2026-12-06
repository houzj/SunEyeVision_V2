using System.Runtime.InteropServices;

namespace SunEyeVision.GlobalScript.Support;

public struct HKR_COMM_INIT_INFO
{
	public HKR_COMM_OPTION_INFO_LIST option_info_list;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	public int[] reserved;
}
