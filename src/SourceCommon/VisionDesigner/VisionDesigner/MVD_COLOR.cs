using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public struct MVD_COLOR
{
	public byte nR;

	public byte nG;

	public byte nB;

	public byte nAlpha;

	public MVD_COLOR(byte nR, byte nG, byte nB)
	{
		this.nR = nR;
		this.nG = nG;
		this.nB = nB;
		nAlpha = byte.MaxValue;
	}

	public MVD_COLOR(byte nR, byte nG, byte nB, byte nAlpha)
	{
		this.nR = nR;
		this.nG = nG;
		this.nB = nB;
		this.nAlpha = nAlpha;
	}
}
