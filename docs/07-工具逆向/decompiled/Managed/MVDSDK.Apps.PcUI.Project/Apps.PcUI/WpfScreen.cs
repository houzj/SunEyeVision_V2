using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;

namespace Apps.PcUI;

public class WpfScreen
{
	private readonly Screen _screen;

	public static WpfScreen Primary => new WpfScreen(Screen.PrimaryScreen);

	public Rect DeviceBounds => GetRect(_screen.Bounds);

	public Rect WorkingArea => GetRect(_screen.WorkingArea);

	public bool IsPrimary => _screen.Primary;

	public string DeviceName => _screen.DeviceName;

	public static IEnumerable<WpfScreen> AllScreens()
	{
		Screen[] allScreens = Screen.AllScreens;
		foreach (Screen screen in allScreens)
		{
			yield return new WpfScreen(screen);
		}
	}

	public static WpfScreen GetScreenFrom(Window window)
	{
		Screen screen = ((window == null) ? Screen.FromPoint(Cursor.Position) : Screen.FromHandle(new WindowInteropHelper(window).Handle));
		return new WpfScreen(screen);
	}

	public static WpfScreen GetScreenFrom(System.Windows.Point point)
	{
		int x = (int)Math.Round(point.X);
		int y = (int)Math.Round(point.Y);
		return new WpfScreen(Screen.FromPoint(new System.Drawing.Point(x, y)));
	}

	internal WpfScreen(Screen screen)
	{
		_screen = screen;
	}

	private Rect GetRect(Rectangle value)
	{
		return new Rect
		{
			X = value.X,
			Y = value.Y,
			Width = value.Width,
			Height = value.Height
		};
	}
}
