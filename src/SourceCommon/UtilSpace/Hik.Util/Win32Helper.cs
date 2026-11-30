using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace SunEyeVision.SourceCommon.UtilSpace;

public sealed class Win32Helper
{
	public struct TRIVERTEX
	{
		public int x;

		public int y;

		public ushort Red;

		public ushort Green;

		public ushort Blue;

		public ushort Alpha;

		public TRIVERTEX(int x, int y, Color color)
			: this(x, y, color.R, color.G, color.B, color.A)
		{
		}

		public TRIVERTEX(int x, int y, ushort red, ushort green, ushort blue, ushort alpha)
		{
			this.x = x;
			this.y = y;
			Red = (ushort)(red << 8);
			Green = (ushort)(green << 8);
			Blue = (ushort)(blue << 8);
			Alpha = (ushort)(alpha << 8);
		}
	}

	public struct GRADIENT_RECT(uint ul, uint lr)
	{
		public uint UpperLeft = ul;

		public uint LowerRight = lr;
	}

	private const string DLL_NAME = "Msimg32.dll";

	public const int GRADIENT_FILL_RECT_H = 0;

	public const int GRADIENT_FILL_RECT_V = 1;

	[DllImport("Msimg32.dll", SetLastError = true)]
	public static extern bool GradientFill(IntPtr hdc, TRIVERTEX[] pVertex, uint dwNumVertex, GRADIENT_RECT[] pMesh, uint dwNumMesh, uint dwMode);

	[DllImport("USER32.DLL")]
	public static extern bool SetForegroundWindow(IntPtr hWnd);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	public static extern int ShowWindow(IntPtr hwnd, int nCmdShow);
}
