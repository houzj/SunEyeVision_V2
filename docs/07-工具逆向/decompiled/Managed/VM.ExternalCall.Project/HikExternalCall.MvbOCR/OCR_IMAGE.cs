using System;

namespace HikExternalCall.MvbOCR;

public struct OCR_IMAGE
{
	public IntPtr pImgData;

	public uint nImgDataLen;

	public uint nImgWidth;

	public uint nImgHeight;

	public uint nImgFormat;
}
