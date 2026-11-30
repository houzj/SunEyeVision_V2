using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct FONT_LIBRARY_OLD
{
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nFontImgHeight;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nFontImgWidth;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] pGrayFontImgBuf;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nGrayFontImgBufLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] pBitFontImgBuf;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nBitFontImgBufLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public byte[] chFontLabel;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public long[] nFontType;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nFontTranNum;

	public uint nFontCount;
}
