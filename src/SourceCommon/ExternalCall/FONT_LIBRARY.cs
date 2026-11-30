using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.ExternalCall.MvbOCR;

public struct FONT_LIBRARY
{
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)]
	public string version;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nFontImgHeight;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nFontImgWidth;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public long[] pGrayFontImgBuf;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nGrayFontImgBufLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public long[] pBitFontImgBuf;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nBitFontImgBufLen;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public byte[] chFontLabel;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public MVBOCR_CHARACTER_FIELD_TYPE[] nFontType;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1000)]
	public uint[] nFontTranNum;

	public uint nFontCount;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4000)]
	public uint[] nReserved;
}
