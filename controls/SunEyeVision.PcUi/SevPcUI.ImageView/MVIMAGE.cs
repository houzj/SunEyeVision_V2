using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.PcUi.ImageView;

/// <summary>
/// 图像数据块（原厂 HikExternalCall.ImageProcess.MVIMAGE，字段与顺序逐项保持）。
/// </summary>
public struct MVIMAGE
{
	public IntPtr pData;

	public uint nSize;

	public uint nWidth;

	public uint nHeight;

	public uint nPixelFormat;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
	public uint[] nReserved;
}
