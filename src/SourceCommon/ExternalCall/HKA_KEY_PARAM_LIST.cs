using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct HKA_KEY_PARAM_LIST
{
	public int param_num;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 256)]
	public HKA_KEY_PARAM[] param;
}
