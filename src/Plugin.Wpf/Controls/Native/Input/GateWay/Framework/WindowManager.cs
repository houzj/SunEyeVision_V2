using System;
using System.Collections;
using System.Windows;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public static class WindowManager
{
	private static Hashtable _RegisterWindow = new Hashtable();

	private static Window OwnerWindow = null;

	public static void Regiter<T>(string key)
	{
		if (!_RegisterWindow.ContainsKey(key))
		{
			_RegisterWindow.Add(key, typeof(T));
		}
	}

	public static void Regiter(string key, Type t)
	{
		if (!_RegisterWindow.ContainsKey(key))
		{
			_RegisterWindow.Add(key, t);
		}
	}

	public static void Remove(string key)
	{
		if (_RegisterWindow.ContainsKey(key))
		{
			_RegisterWindow.Remove(key);
		}
	}

	public static void ShowDialog(string key, object VM)
	{
		if (!_RegisterWindow.ContainsKey(key))
		{
			throw new Exception("没有注册此键！");
		}
		BaseWindow baseWindow = (BaseWindow)Activator.CreateInstance((Type)_RegisterWindow[key]);
		if (Application.Current != null)
		{
			try
			{
				baseWindow.Owner = Application.Current.MainWindow;
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("Owner set is error:" + ex.ToString());
			}
		}
		baseWindow.DataContext = VM;
		if (baseWindow.Owner != null)
		{
			baseWindow.Topmost = true;
			baseWindow.ShowDialog();
		}
		else
		{
			baseWindow.Topmost = true;
			baseWindow.Show();
		}
	}

	public static object Show(string key, object VM)
	{
		if (!_RegisterWindow.ContainsKey(key))
		{
			throw new Exception("没有注册此键！");
		}
		BaseWindow baseWindow = (BaseWindow)Activator.CreateInstance((Type)_RegisterWindow[key]);
		if (Application.Current != null)
		{
			try
			{
				baseWindow.Owner = Application.Current.MainWindow;
			}
			catch (Exception ex)
			{
				LogHelper.objLog.Error("Owner set is error:" + ex.ToString());
			}
		}
		baseWindow.DataContext = VM;
		if (baseWindow.Owner != null)
		{
			baseWindow.Topmost = true;
			baseWindow.Show();
		}
		else
		{
			baseWindow.Topmost = true;
			baseWindow.Show();
		}
		return baseWindow;
	}
}
