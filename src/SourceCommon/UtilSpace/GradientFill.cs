using System;
using System.Drawing;

namespace SunEyeVision.SourceCommon.UtilSpace;

public sealed class GradientFill
{
	public enum FillDirection
	{
		LeftToRight,
		TopToBottom
	}

	public static bool Fill(Graphics gr, Rectangle rc, Color startColor, Color endColor, FillDirection fillDir)
	{
		Win32Helper.TRIVERTEX[] array = new Win32Helper.TRIVERTEX[2]
		{
			new Win32Helper.TRIVERTEX(rc.X, rc.Y, startColor),
			new Win32Helper.TRIVERTEX(rc.Right, rc.Bottom, endColor)
		};
		Win32Helper.GRADIENT_RECT[] array2 = new Win32Helper.GRADIENT_RECT[1]
		{
			new Win32Helper.GRADIENT_RECT(0u, 1u)
		};
		IntPtr hdc = gr.GetHdc();
		bool result = Win32Helper.GradientFill(hdc, array, (uint)array.Length, array2, (uint)array2.Length, (uint)fillDir);
		gr.ReleaseHdc(hdc);
		return result;
	}
}
