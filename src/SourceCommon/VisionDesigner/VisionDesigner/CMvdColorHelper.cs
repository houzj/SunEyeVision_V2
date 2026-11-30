using System;

namespace SunEyeVision.SourceCommon.VisionDesigner;

[Serializable]
public class CMvdColorHelper
{
	public static int MVD_RGB(int r, int g, int b)
	{
		return (byte)r | ((byte)g << 8) | ((byte)b << 16);
	}

	public static byte MVD_GetR(int color)
	{
		return (byte)(color & 0xFF);
	}

	public static byte MVD_GetG(int color)
	{
		return (byte)((color >> 8) & 0xFF);
	}

	public static byte MVD_GetB(int color)
	{
		return (byte)((color >> 16) & 0xFF);
	}
}
