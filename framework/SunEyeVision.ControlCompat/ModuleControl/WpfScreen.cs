using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;

namespace SunEyeVision.ModuleControl;

/// <summary>
/// 屏幕工作区查询（原厂 <c>VM.ModuleControl.WpfScreen</c>，VM.ModuleControl.dll → WpfScreen.cs:1-72）。
/// <see cref="FullScreen"/> 用它在多屏环境下把窗口定位到宿主所在屏幕；按原厂逐行迁移。
/// </summary>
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
		Screen screen;
		if (window != null)
		{
			WindowInteropHelper windowInteropHelper = new WindowInteropHelper(window);
			screen = Screen.FromHandle(windowInteropHelper.Handle);
		}
		else
		{
			screen = Screen.FromPoint(Cursor.Position);
		}
		return new WpfScreen(screen);
	}

	public static WpfScreen GetScreenFrom(System.Windows.Point point)
	{
		int x = (int)Math.Round(point.X);
		int y = (int)Math.Round(point.Y);
		System.Drawing.Point point2 = new System.Drawing.Point(x, y);
		Screen screen = Screen.FromPoint(point2);
		return new WpfScreen(screen);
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
