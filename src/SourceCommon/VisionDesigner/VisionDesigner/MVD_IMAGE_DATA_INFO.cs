using System;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public class MVD_IMAGE_DATA_INFO
{
	public MVD_DATA_CHANNEL_INFO[] stDataChannel = new MVD_DATA_CHANNEL_INFO[4];

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
	private uint[] nResvered;

	public MVD_IMAGE_DATA_INFO()
	{
		stDataChannel[0] = new MVD_DATA_CHANNEL_INFO();
		stDataChannel[1] = new MVD_DATA_CHANNEL_INFO();
		stDataChannel[2] = new MVD_DATA_CHANNEL_INFO();
		stDataChannel[3] = new MVD_DATA_CHANNEL_INFO();
	}
}
