using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public class MVD_DATA_CHANNEL_INFO
{
	public byte[] arrDataBytes;

	public uint nSize;

	public uint nLen;

	public uint nRowStep;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	private uint[] nResvered;
}
