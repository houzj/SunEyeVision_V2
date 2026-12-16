using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Interop;
using SunEyeVision.Frontend.Base;
using SunEyeVision.FrontendUI.WPF.Helper;
using SunEyeVision.Controls.Wpf;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.FrontendUI.WPF;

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

	static FrontendWindowInstanceHelper()
	{
		BindToBridge();
	}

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
		BindToBridge();
		DocumentManager.Instance().Init();
	}

	/// <summary>
	/// SDK 前端窗口门面（framework/SunEyeVision.PlatformSDKCS）与本仓前端窗口体系的注入点。
	/// 对应原厂 SDK 层经函数指针槽调用 UI 层主窗口的形态；framework 不引用 controls，
	/// 故这里把本仓现成方法（GetInstance/GetWindow/Show/Hide/Close/AddHwnd/RemoveHwnd）
	/// 绑到 FrontendWindowBridge 的槽位。首次访问本类或 Init() 时注入。
	/// </summary>
	internal static void BindToBridge()
	{
		FrontendWindowBridge.Bind(
			start: (handle, platformPath, waitTime) => OnUi(() =>
			{
				// 本仓无独立 VisionMaster.exe：原厂"启动主窗口"对应取得/创建前端窗口实例。
				FrontendWindow window = GetInstance();
				return window == null ? FrontendWindowBridge.NotSupported : 0;
			}),
			close: (handle) => OnUi(() =>
			{
				Window window = GetWindow();
				if (window == null)
				{
					return FrontendWindowBridge.NotSupported;
				}
				window.Close();
				Clear();
				return 0;
			}),
			show: (handle, showType) => OnUi(() =>
			{
				Window window = GetWindow() ?? GetInstance();
				if (window == null)
				{
					return FrontendWindowBridge.NotSupported;
				}
				if (showType == ImvsSdkPFDefine.IMVS_PF_STATUS_PLATFORM_SHOW)
				{
					window.Show();
				}
				else
				{
					window.Hide();
				}
				return 0;
			}),
			showModule: (handle, moduleId) => OnUiPtr(() =>
			{
				// 本仓只有一个承载所有模块的前端窗口，按 05229 的语义返回其原生窗口句柄。
				FrontendWindow window = GetInstance();
				return window == null ? IntPtr.Zero : new WindowInteropHelper(window).Handle;
			}),
			getStatus: (handle, out outStatus) =>
			{
				uint status = ImvsSdkPFDefine.IMVS_PF_STATUS_PLATFORM_HIDE;
				int result = OnUi(() =>
				{
					Window window = GetWindow();
					status = window != null && window.IsVisible
						? ImvsSdkPFDefine.IMVS_PF_STATUS_PLATFORM_SHOW
						: ImvsSdkPFDefine.IMVS_PF_STATUS_PLATFORM_HIDE;
					return 0;
				});
				outStatus = status;
				return result;
			},
			attachFrontedWnd: (handle, parent) => ChangeEmbed(parent, attach: true),
			unattachFrontedWnd: (handle, parent) => ChangeEmbed(parent, attach: false),
			attachSonFrontedWnds: (handle, ref list) => ChangeEmbedList(list, attach: true),
			unattachSonFrontedWnds: (handle, ref list) => ChangeEmbedList(list, attach: false),
			// 05272 与 Attach 同族：把父窗口句柄登记到本仓的嵌入簿记，路径参数保留给原厂语义。
			screenFrontedWnd: (handle, parent, path) => ChangeEmbed(parent, attach: true));
	}

	private static int OnUi(Func<int> action)
	{
		try
		{
			Application app = Application.Current;
			return app != null && !app.Dispatcher.CheckAccess()
				? app.Dispatcher.Invoke(action)
				: action();
		}
		catch
		{
			return FrontendWindowBridge.NotSupported;
		}
	}

	private static IntPtr OnUiPtr(Func<IntPtr> action)
	{
		try
		{
			Application app = Application.Current;
			return app != null && !app.Dispatcher.CheckAccess()
				? app.Dispatcher.Invoke(action)
				: action();
		}
		catch
		{
			return IntPtr.Zero;
		}
	}

	private static int ChangeEmbed(IntPtr parent, bool attach)
	{
		if (parent == IntPtr.Zero)
		{
			return FrontendWindowBridge.InvalidParam;
		}
		int hwnd = parent.ToInt32();
		if (attach)
		{
			AddHwnd(hwnd);
		}
		else
		{
			RemoveHwnd(hwnd);
		}
		return 0;
	}

	private static int ChangeEmbedList(ImvsSdkPFDefine.IMVS_PF_FRONTEDWND_HANDLE_LIST list, bool attach)
	{
		ImvsSdkPFDefine.IMVS_PF_FRONTEDWND_HANDLE_INFO[] items = list.stFrontHandleArray;
		if (items == null)
		{
			return FrontendWindowBridge.InvalidParam;
		}
		int count = Math.Min(list.nNum, items.Length);
		for (int i = 0; i < count; i++)
		{
			IntPtr item = items[i].pFrontHandle;
			if (item == IntPtr.Zero)
			{
				continue;
			}
			if (attach)
			{
				AddHwnd(item.ToInt32());
			}
			else
			{
				RemoveHwnd(item.ToInt32());
			}
		}
		return 0;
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
