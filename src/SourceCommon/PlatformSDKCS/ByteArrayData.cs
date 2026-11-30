using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.PlatformSDKCS;

/// <summary>
/// 二进制数据信息
/// </summary>
public struct ByteArrayData
{
	public uint nDataLen;

	public byte[] pData;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
