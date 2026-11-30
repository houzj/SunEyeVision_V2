using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
internal class MVD_IMAGE_DATA_INFO_INNER
{
	public MVD_DATA_CHANNEL_INFO_INNER[] stDataChannel = new MVD_DATA_CHANNEL_INFO_INNER[4];

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	private uint[] nResvered;

	public MVD_IMAGE_DATA_INFO_INNER()
	{
		stDataChannel[0] = new MVD_DATA_CHANNEL_INFO_INNER();
		stDataChannel[1] = new MVD_DATA_CHANNEL_INFO_INNER();
		stDataChannel[2] = new MVD_DATA_CHANNEL_INFO_INNER();
		stDataChannel[3] = new MVD_DATA_CHANNEL_INFO_INNER();
	}
}
