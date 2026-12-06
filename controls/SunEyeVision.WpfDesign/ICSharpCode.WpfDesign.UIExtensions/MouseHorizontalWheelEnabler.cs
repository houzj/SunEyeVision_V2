using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;

namespace ICSharpCode.WpfDesign.UIExtensions;

public static class MouseHorizontalWheelEnabler
{
	private static class Win32
	{
		public const int WM_MOUSEHWHEEL = 526;

		public static int GetIntUnchecked(IntPtr value)
		{
			return (int)((IntPtr.Size == 8) ? value.ToInt64() : value.ToInt32());
		}

		public static int HiWord(IntPtr ptr)
		{
			return (short)(GetIntUnchecked(ptr) >>> 16);
		}
	}

	/// <summary>
	///   When true it will try to enable Horizontal Wheel support on parent windows/popups/context menus automatically
	///   so the programmer does not need to call it.
	///   Defaults to true.
	/// </summary>
	public static bool AutoEnableMouseHorizontalWheelSupport = true;

	private static readonly HashSet<IntPtr> _HookedWindows = new HashSet<IntPtr>();

	public static readonly RoutedEvent MouseHorizontalWheelEvent = EventManager.RegisterRoutedEvent("MouseHorizontalWheel", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(MouseHorizontalWheelEnabler));

	public static readonly RoutedEvent PreviewMouseHorizontalWheelEvent = EventManager.RegisterRoutedEvent("PreviewMouseHorizontalWheel", RoutingStrategy.Tunnel, typeof(RoutedEventHandler), typeof(MouseHorizontalWheelEnabler));

	/// <summary>
	///   Enable Horizontal Wheel support for all the controls inside the window.
	///   This method does not need to be called if AutoEnableMouseHorizontalWheelSupport is true.
	///   This does not include popups or context menus.
	///   If it was already enabled it will do nothing.
	/// </summary>
	/// <param name="window">Window to enable support for.</param>
	public static void EnableMouseHorizontalWheelSupport(Window window)
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		if (window.IsLoaded)
		{
			IntPtr handle = new WindowInteropHelper(window).Handle;
			EnableMouseHorizontalWheelSupport(handle);
			return;
		}
		window.Loaded += (object sender, RoutedEventArgs args) =>
		{
			IntPtr handle2 = new WindowInteropHelper(window).Handle;
			EnableMouseHorizontalWheelSupport(handle2);
		};
	}

	/// <summary>
	///   Enable Horizontal Wheel support for all the controls inside the popup.
	///   This method does not need to be called if AutoEnableMouseHorizontalWheelSupport is true.
	///   This does not include sub-popups or context menus.
	///   If it was already enabled it will do nothing.
	/// </summary>
	/// <param name="popup">Popup to enable support for.</param>
	public static void EnableMouseHorizontalWheelSupport(Popup popup)
	{
		if (popup == null)
		{
			throw new ArgumentNullException("popup");
		}
		if (popup.IsOpen)
		{
			EnableMouseHorizontalWheelSupport(GetObjectParentHandle(popup.Child).Value);
		}
		popup.Opened += (object sender, EventArgs args) =>
		{
			EnableMouseHorizontalWheelSupport(GetObjectParentHandle(popup.Child).Value);
		};
	}

	/// <summary>
	///   Enable Horizontal Wheel support for all the controls inside the context menu.
	///   This method does not need to be called if AutoEnableMouseHorizontalWheelSupport is true.
	///   This does not include popups or sub-context menus.
	///   If it was already enabled it will do nothing.
	/// </summary>
	/// <param name="contextMenu">Context menu to enable support for.</param>
	public static void EnableMouseHorizontalWheelSupport(ContextMenu contextMenu)
	{
		if (contextMenu == null)
		{
			throw new ArgumentNullException("contextMenu");
		}
		if (contextMenu.IsOpen)
		{
			EnableMouseHorizontalWheelSupport(GetObjectParentHandle(contextMenu).Value);
		}
		contextMenu.Opened += (object sender, RoutedEventArgs args) =>
		{
			EnableMouseHorizontalWheelSupport(GetObjectParentHandle(contextMenu).Value);
		};
	}

	private static IntPtr? GetObjectParentHandle(DependencyObject depObj)
	{
		if (depObj == null)
		{
			throw new ArgumentNullException("depObj");
		}
		return (!(PresentationSource.FromDependencyObject(depObj) is HwndSource hwndSource)) ? ((IntPtr?)null) : new IntPtr?(hwndSource.Handle);
	}

	/// <summary>
	///   Enable Horizontal Wheel support for all the controls inside the HWND.
	///   This method does not need to be called if AutoEnableMouseHorizontalWheelSupport is true.
	///   This does not include popups or sub-context menus.
	///   If it was already enabled it will do nothing.
	/// </summary>
	/// <param name="handle">HWND handle to enable support for.</param>
	/// <returns>True if it was enabled or already enabled, false if it couldn't be enabled.</returns>
	public static bool EnableMouseHorizontalWheelSupport(IntPtr handle)
	{
		if (_HookedWindows.Contains(handle))
		{
			return true;
		}
		_HookedWindows.Add(handle);
		HwndSource hwndSource = HwndSource.FromHwnd(handle);
		if (hwndSource == null)
		{
			return false;
		}
		hwndSource.AddHook(WndProcHook);
		return true;
	}

	/// <summary>
	///   Disable Horizontal Wheel support for all the controls inside the HWND.
	///   This method does not need to be called in most cases.
	///   This does not include popups or sub-context menus.
	///   If it was already disabled it will do nothing.
	/// </summary>
	/// <param name="handle">HWND handle to disable support for.</param>
	/// <returns>True if it was disabled or already disabled, false if it couldn't be disabled.</returns>
	public static bool DisableMouseHorizontalWheelSupport(IntPtr handle)
	{
		if (!_HookedWindows.Contains(handle))
		{
			return true;
		}
		HwndSource hwndSource = HwndSource.FromHwnd(handle);
		if (hwndSource == null)
		{
			return false;
		}
		hwndSource.RemoveHook(WndProcHook);
		_HookedWindows.Remove(handle);
		return true;
	}

	/// <summary>
	///   Disable Horizontal Wheel support for all the controls inside the window.
	///   This method does not need to be called in most cases.
	///   This does not include popups or sub-context menus.
	///   If it was already disabled it will do nothing.
	/// </summary>
	/// <param name="window">Window to disable support for.</param>
	/// <returns>True if it was disabled or already disabled, false if it couldn't be disabled.</returns>
	public static bool DisableMouseHorizontalWheelSupport(Window window)
	{
		if (window == null)
		{
			throw new ArgumentNullException("window");
		}
		IntPtr handle = new WindowInteropHelper(window).Handle;
		return DisableMouseHorizontalWheelSupport(handle);
	}

	/// <summary>
	///   Disable Horizontal Wheel support for all the controls inside the popup.
	///   This method does not need to be called in most cases.
	///   This does not include popups or sub-context menus.
	///   If it was already disabled it will do nothing.
	/// </summary>
	/// <param name="popup">Popup to disable support for.</param>
	/// <returns>True if it was disabled or already disabled, false if it couldn't be disabled.</returns>
	public static bool DisableMouseHorizontalWheelSupport(Popup popup)
	{
		if (popup == null)
		{
			throw new ArgumentNullException("popup");
		}
		IntPtr? objectParentHandle = GetObjectParentHandle(popup.Child);
		if (!objectParentHandle.HasValue)
		{
			return false;
		}
		return DisableMouseHorizontalWheelSupport(objectParentHandle.Value);
	}

	/// <summary>
	///   Disable Horizontal Wheel support for all the controls inside the context menu.
	///   This method does not need to be called in most cases.
	///   This does not include popups or sub-context menus.
	///   If it was already disabled it will do nothing.
	/// </summary>
	/// <param name="contextMenu">Context menu to disable support for.</param>
	/// <returns>True if it was disabled or already disabled, false if it couldn't be disabled.</returns>
	public static bool DisableMouseHorizontalWheelSupport(ContextMenu contextMenu)
	{
		if (contextMenu == null)
		{
			throw new ArgumentNullException("contextMenu");
		}
		IntPtr? objectParentHandle = GetObjectParentHandle(contextMenu);
		if (!objectParentHandle.HasValue)
		{
			return false;
		}
		return DisableMouseHorizontalWheelSupport(objectParentHandle.Value);
	}

	/// <summary>
	///   Enable Horizontal Wheel support for all that control and all controls hosted by the same window/popup/context menu.
	///   This method does not need to be called if AutoEnableMouseHorizontalWheelSupport is true.
	///   If it was already enabled it will do nothing.
	/// </summary>
	/// <param name="uiElement">UI Element to enable support for.</param>
	public static void EnableMouseHorizontalWheelSupportForParentOf(UIElement uiElement)
	{
		if (uiElement is Window)
		{
			EnableMouseHorizontalWheelSupport((Window)uiElement);
			return;
		}
		if (uiElement is Popup)
		{
			EnableMouseHorizontalWheelSupport((Popup)uiElement);
			return;
		}
		if (uiElement is ContextMenu)
		{
			EnableMouseHorizontalWheelSupport((ContextMenu)uiElement);
			return;
		}
		IntPtr? objectParentHandle = GetObjectParentHandle(uiElement);
		if (objectParentHandle.HasValue)
		{
			EnableMouseHorizontalWheelSupport(objectParentHandle.Value);
		}
		PresentationSource.AddSourceChangedHandler(uiElement, PresenationSourceChangedHandler);
	}

	private static void PresenationSourceChangedHandler(object sender, SourceChangedEventArgs sourceChangedEventArgs)
	{
		if (sourceChangedEventArgs.NewSource is HwndSource hwndSource)
		{
			EnableMouseHorizontalWheelSupport(hwndSource.Handle);
		}
	}

	private static void HandleMouseHorizontalWheel(IntPtr wParam)
	{
		int num = Win32.HiWord(wParam);
		if (num == 0)
		{
			return;
		}
		IInputElement inputElement = Mouse.DirectlyOver;
		if (inputElement == null)
		{
			return;
		}
		if (!(inputElement is UIElement))
		{
			inputElement = UIHelpers.FindAncestor<UIElement>(inputElement as DependencyObject);
		}
		if (inputElement != null)
		{
			MouseHorizontalWheelEventArgs e = new MouseHorizontalWheelEventArgs(Mouse.PrimaryDevice, Environment.TickCount, num)
			{
				RoutedEvent = PreviewMouseHorizontalWheelEvent
			};
			inputElement.RaiseEvent(e);
			if (!e.Handled)
			{
				e.RoutedEvent = MouseHorizontalWheelEvent;
				inputElement.RaiseEvent(e);
			}
		}
	}

	private static IntPtr WndProcHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		if (msg == 526)
		{
			HandleMouseHorizontalWheel(wParam);
		}
		return IntPtr.Zero;
	}

	public static void AddMouseHorizontalWheelHandler(DependencyObject d, RoutedEventHandler handler)
	{
		if (d is UIElement uIElement)
		{
			uIElement.AddHandler(MouseHorizontalWheelEvent, handler);
			if (AutoEnableMouseHorizontalWheelSupport)
			{
				EnableMouseHorizontalWheelSupportForParentOf(uIElement);
			}
		}
	}

	public static void RemoveMouseHorizontalWheelHandler(DependencyObject d, RoutedEventHandler handler)
	{
		if (d is UIElement uIElement)
		{
			uIElement.RemoveHandler(MouseHorizontalWheelEvent, handler);
		}
	}

	public static void AddPreviewMouseHorizontalWheelHandler(DependencyObject d, RoutedEventHandler handler)
	{
		if (d is UIElement uIElement)
		{
			uIElement.AddHandler(PreviewMouseHorizontalWheelEvent, handler);
			if (AutoEnableMouseHorizontalWheelSupport)
			{
				EnableMouseHorizontalWheelSupportForParentOf(uIElement);
			}
		}
	}

	public static void RemovePreviewMouseHorizontalWheelHandler(DependencyObject d, RoutedEventHandler handler)
	{
		if (d is UIElement uIElement)
		{
			uIElement.RemoveHandler(PreviewMouseHorizontalWheelEvent, handler);
		}
	}
}
