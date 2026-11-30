using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
internal class MVD_DATA_CHANNEL_INFO_INNER
{
	public byte[] arrDataBytes;

	public uint nSize;

	public uint nLen;

	public uint nRowStep;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	private uint[] nResvered;

	public IntPtr DataIntPtr { get; set; }

	public GCHandle DataHandle { get; set; }
}
