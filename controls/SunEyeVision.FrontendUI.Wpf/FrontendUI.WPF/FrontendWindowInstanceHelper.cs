using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using SunEyeVision.Frontend.Base;
using SunEyeVision.FrontendUI.Wpf.Helper;
using SunEyeVision.Controls.Wpf;

namespace SunEyeVision.FrontendUI.Wpf;

public static class FrontendWindowInstanceHelper
{
	public static Action _showGlobalCameraManagerAction;

	public static Action _showGlobalCommunicationSetAction;

	public static Action _showGlobalLightSourceManagementAction;

	public static Action _showGlobalVariableManagementAction;

	public static Func<string, string> _globalvariableselectdlgFunction;

	public static ParamsConfigWithResultViewControl _paramsTabControl;

	private static readonly object _lock = new object();

	private static readonly List<FrontendWindow> _windows = new List<FrontendWindow>();

	private static bool _existing;

	private static readonly object _lock2 = new object();

	private static readonly List<int> _hwnds = new List<int>();

	private static bool _hasembed;

	public static bool Existing
	{
		get
		{
			return _existing;
		}
		private set
		{
			_existing = value;
			if (Existing)
			{
				if (!ServerManager.Instance.Refresh)
				{
					ServerManager.Instance.Refresh = true;
				}
			}
			else if (!HasEmbed && ServerManager.Instance.Refresh)
			{
				ServerManager.Instance.Refresh = false;
			}
		}
	}

	public static bool HasEmbed
	{
		get
		{
			return _hasembed;
		}
		private set
		{
			_hasembed = value;
			if (HasEmbed)
			{
				if (!ServerManager.Instance.Refresh)
				{
					ServerManager.Instance.Refresh = true;
				}
			}
			else if (!Existing && ServerManager.Instance.Refresh)
			{
				ServerManager.Instance.Refresh = false;
			}
		}
	}

	public static void Init()
	{
		DocumentManager.Instance().Init();
	}

	public static void LoadSolutionDesigner()
	{
		DocumentManager.Instance().LoadSolutionDesigner();
	}

	public static Window GetWindow()
	{
		lock (_lock)
		{
			return _windows.LastOrDefault();
		}
	}

	public static FrontendWindow GetFrontendWindow()
	{
		lock (_lock)
		{
			if (Enumerable.Count(_windows) > 0)
			{
				return _windows[0];
			}
			return null;
		}
	}

	internal static void Clear()
	{
		if (_paramsTabControl != null)
		{
			_paramsTabControl.Close();
			_paramsTabControl = null;
		}
		lock (_lock)
		{
			_windows.Clear();
		}
		if (Existing)
		{
			Existing = false;
		}
	}

	public static void ReLoad()
	{
		if (!Existing)
		{
			return;
		}
		lock (_lock)
		{
			_windows[0].ReLoad();
		}
	}

	internal static void AddWindow(FrontendWindow window)
	{
		lock (_lock)
		{
			_windows.Add(window);
		}
		if (!Existing)
		{
			Existing = true;
		}
	}

	public static FrontendWindow GetInstance()
	{
		if (Enumerable.Count(_windows) == 0)
		{
			return new FrontendWindow();
		}
		lock (_lock)
		{
			return _windows[0];
		}
	}

	internal static void AddHwnd(int hwnd)
	{
		if (hwnd == 0)
		{
			return;
		}
		lock (_lock2)
		{
			_hwnds.Add(hwnd);
			if (!HasEmbed)
			{
				HasEmbed = true;
			}
		}
	}

	internal static void RemoveHwnd(int hwnd)
	{
		if (hwnd == 0)
		{
			return;
		}
		lock (_lock2)
		{
			if (_hwnds.Contains(hwnd))
			{
				_hwnds.Remove(hwnd);
			}
			if (_hwnds.Count == 0 && HasEmbed)
			{
				HasEmbed = false;
			}
		}
	}
}
