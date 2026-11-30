using System;

namespace SunEyeVision.SourceCommon.Shell.Shell.Interop;

internal struct SIZE
{
	public int Width { get; set; }

	public int Height { get; set; }

	public SIZE(int width, int height)
	{
		this = default;
		Width = width;
		Height = height;
	}

	public SIZE(double width, double height)
	{
		this = default;
		Width = Convert.ToInt32(width);
		Height = Convert.ToInt32(height);
	}
}
