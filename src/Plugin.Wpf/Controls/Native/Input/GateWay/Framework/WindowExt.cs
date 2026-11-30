using System;
using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public static class WindowExt
{
	public static ResourceDictionary ColorResources { get; set; }

	public static void Register(this Window win, string key)
	{
		WindowManager.Regiter(key, win.GetType());
	}

	public static void Register(this Window win, string key, Type t)
	{
		WindowManager.Regiter(key, t);
	}

	public static void Register<T>(this Window win, string key)
	{
		WindowManager.Regiter<T>(key);
	}

	public static void Register<T>(this UserControl control, string key)
	{
		WindowManager.Regiter<T>(key);
	}
}
