using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 浮点型数组信息
/// </summary>
public struct FloatDataArray
{
	public int nValueNum;

	public float[] pFloatVal;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
