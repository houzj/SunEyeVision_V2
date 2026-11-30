using System.Runtime.InteropServices;

namespace VM.PlatformSDKCS;

/// <summary>
/// 字符串型数组信息
/// </summary>
public struct StringDataArray
{
	public int nValueNum;

	public StringData[] astStringVal;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4, ArraySubType = UnmanagedType.U4)]
	public uint[] nReserved;
}
