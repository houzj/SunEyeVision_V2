using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows;
using System.Windows.Interop;

namespace SunEyeVision.Frontend.Controls;

public class TransitBaseWindow : BaseWindow
{
	private enum MonitorOptions : uint
	{
		MONITOR_DEFAULTTONULL,
		MONITOR_DEFAULTTOPRIMARY,
		MONITOR_DEFAULTTONEAREST
	}

	internal new struct WindowMinMax
	{
		internal double minWidth;

		internal double maxWidth;

		internal double minHeight;

		internal double maxHeight;

		internal WindowMinMax(double minSize, double maxSize)
		{
			minWidth = minSize;
			maxWidth = maxSize;
			minHeight = minSize;
			maxHeight = maxSize;
		}
	}

	private HwndSource _hs;

	private double _trackMinWidthDeviceUnits = 0.0;

	private double _trackMinHeightDeviceUnits = 0.0;

	private double _trackMaxWidthDeviceUnits = double.PositiveInfinity;

	private double _trackMaxHeightDeviceUnits = double.PositiveInfinity;

	private double _windowMaxWidthDeviceUnits = double.PositiveInfinity;

	private double _windowMaxHeightDeviceUnits = double.PositiveInfinity;

	private int cx;

	private int cy;

	internal new IntPtr CriticalHandle
	{
		[SecurityCritical]
		get
		{
			if (_hs != null)
			{
				return _hs.Handle;
			}
			return IntPtr.Zero;
		}
	}

	private Rect ClientBounds
	{
		get
		{
			_GetClientRect(CriticalHandle, out var lpRect);
			return lpRect;
		}
	}

	internal new Rect WindowBounds
	{
		[SecurityCritical]
		[SecurityTreatAsSafe]
		get
		{
			Rect lpRect = new Rect(0, 0, 0, 0);
			GetWindowRect(CriticalHandle, ref lpRect);
			return lpRect;
		}
	}

	public TransitBaseWindow()
	{
		SourceInitialized += WsInitialized;
	}

	private void WsInitialized(object sender, EventArgs e)
	{
		_hs = PresentationSource.FromVisual(this) as HwndSource;
		if (_hs != null)
		{
			MethodInfo method = typeof(BaseWindow).GetMethod("WindowProc", BindingFlags.Instance | BindingFlags.NonPublic);
			if (!(method == null))
			{
				HwndSourceHook hook = method.CreateDelegate(typeof(HwndSourceHook), this) as HwndSourceHook;
				_hs.RemoveHook(hook);
				_hs.AddHook(WindowProc);
			}
		}
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetWindowRect(IntPtr hWnd, ref Rect lpRect);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr MonitorFromPoint(Point pt, MonitorOptions dwFlags);

	[DllImport("user32")]
	internal new static extern bool GetMonitorInfo(IntPtr hMonitor, Monitorinfo lpmi);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr MonitorFromWindow(IntPtr hwnd, MonitorOptions dwFlags);

	[DllImport("user32.dll", EntryPoint = "GetClientRect", SetLastError = true)]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool _GetClientRect(IntPtr hwnd, out Rect lpRect);

	internal new System.Windows.Point DeviceToLogicalUnits(System.Windows.Point ptDeviceUnits)
	{
		if (_hs == null || _hs.CompositionTarget == null)
		{
			return new System.Windows.Point(0.0, 0.0);
		}
		return _hs.CompositionTarget.TransformFromDevice.Transform(ptDeviceUnits);
	}

	internal new virtual WindowMinMax GetWindowMinMax()
	{
		WindowMinMax result = default;
		double x = _trackMaxWidthDeviceUnits;
		double y = _trackMaxHeightDeviceUnits;
		if (WindowState == WindowState.Maximized)
		{
			x = Math.Max(_trackMaxWidthDeviceUnits, _windowMaxWidthDeviceUnits);
			y = Math.Max(_trackMaxHeightDeviceUnits, _windowMaxHeightDeviceUnits);
		}
		System.Windows.Point point = DeviceToLogicalUnits(new System.Windows.Point(x, y));
		System.Windows.Point point2 = DeviceToLogicalUnits(new System.Windows.Point(_trackMinWidthDeviceUnits, _trackMinHeightDeviceUnits));
		result.minWidth = Math.Max(MinWidth, point2.X);
		if (MinWidth > MaxWidth)
		{
			result.maxWidth = Math.Min(MinWidth, point.X);
		}
		else if (!double.IsPositiveInfinity(MaxWidth))
		{
			result.maxWidth = Math.Min(MaxWidth, point.X);
		}
		else
		{
			result.maxWidth = point.X;
		}
		result.minHeight = Math.Max(MinHeight, point2.Y);
		if (MinHeight > MaxHeight)
		{
			result.maxHeight = Math.Min(MinHeight, point.Y);
		}
		else if (!double.IsPositiveInfinity(MaxHeight))
		{
			result.maxHeight = Math.Min(MaxHeight, point.Y);
		}
		else
		{
			result.maxHeight = point.Y;
		}
		return result;
	}

	internal new System.Windows.Point LogicalToDeviceUnits(System.Windows.Point ptLogicalUnits)
	{
		if (_hs != null && _hs.CompositionTarget != null)
		{
			return _hs.CompositionTarget.TransformToDevice.Transform(ptLogicalUnits);
		}
		return new System.Windows.Point(0.0, 0.0);
	}

	private void WmGetMinMaxInfo(IntPtr lParam, IntPtr winPtr)
	{
		IntPtr hMonitor = MonitorFromPoint(new Point(0, 0), MonitorOptions.MONITOR_DEFAULTTOPRIMARY);
		Monitorinfo monitorinfo = new Monitorinfo();
		if (GetMonitorInfo(hMonitor, monitorinfo))
		{
			Minmaxinfo structure = (Minmaxinfo)Marshal.PtrToStructure(lParam, typeof(Minmaxinfo));
			IntPtr intPtr = MonitorFromWindow(winPtr, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			if (hMonitor.Equals(intPtr))
			{
				structure.ptMaxPosition.x = monitorinfo.rcWork.left;
				structure.ptMaxPosition.y = monitorinfo.rcWork.top;
				structure.ptMaxSize.x = monitorinfo.rcWork.right - monitorinfo.rcWork.left;
				structure.ptMaxSize.y = monitorinfo.rcWork.bottom - monitorinfo.rcWork.top;
			}
			else
			{
				structure.ptMaxPosition.x = monitorinfo.rcMonitor.left;
				structure.ptMaxPosition.y = monitorinfo.rcMonitor.top;
				structure.ptMaxSize.x = monitorinfo.rcMonitor.right - monitorinfo.rcMonitor.left;
				structure.ptMaxSize.y = monitorinfo.rcMonitor.bottom - monitorinfo.rcMonitor.top;
			}
			_trackMinWidthDeviceUnits = structure.ptMinTrackSize.x;
			_trackMinHeightDeviceUnits = structure.ptMinTrackSize.y;
			_trackMaxWidthDeviceUnits = structure.ptMaxTrackSize.x;
			_trackMaxHeightDeviceUnits = structure.ptMaxTrackSize.y;
			_windowMaxWidthDeviceUnits = structure.ptMaxSize.x;
			_windowMaxHeightDeviceUnits = structure.ptMaxSize.y;
			if (_hs != null && _hs.CompositionTarget != null)
			{
				WindowMinMax windowMinMax = GetWindowMinMax();
				System.Windows.Point point = LogicalToDeviceUnits(new System.Windows.Point(windowMinMax.minWidth, windowMinMax.minHeight));
				System.Windows.Point point2 = LogicalToDeviceUnits(new System.Windows.Point(windowMinMax.maxWidth, windowMinMax.maxHeight));
				structure.ptMinTrackSize.x = DoubleUtil.DoubleToInt(point.X);
				structure.ptMinTrackSize.y = DoubleUtil.DoubleToInt(point.Y);
				structure.ptMaxTrackSize.x = DoubleUtil.DoubleToInt(point2.X);
				structure.ptMaxTrackSize.y = DoubleUtil.DoubleToInt(point2.Y);
			}
			Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
		}
	}

	private IntPtr WindowProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
	{
		switch (msg)
		{
		case 24:
		{
			Rect lpRect = default;
			if (!GetWindowRect(hwnd, ref lpRect))
			{
				break;
			}
			Point pt2 = new Point(lpRect.left, lpRect.top);
			IntPtr hMonitor2 = MonitorFromPoint(pt2, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			Monitorinfo monitorinfo2 = new Monitorinfo();
			bool flag = false;
			if (GetMonitorInfo(hMonitor2, monitorinfo2))
			{
				if (pt2.x < monitorinfo2.rcWork.left)
				{
					pt2.x = monitorinfo2.rcWork.left;
					flag = true;
				}
				if (pt2.y < monitorinfo2.rcWork.top)
				{
					pt2.y = monitorinfo2.rcWork.top;
					if (!flag)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				WindowHelper.SetWindowPos(hwnd, 0, pt2.x, pt2.y, 0, 0, 1u);
			}
			break;
		}
		case 36:
			WmGetMinMaxInfo(lParam, hwnd);
			handled = true;
			break;
		case 70:
		{
			Windowpos structure = (Windowpos)Marshal.PtrToStructure(lParam, typeof(Windowpos));
			if (((ulong)structure.flags & 2uL) == 0)
			{
				HwndSource hwndSource = HwndSource.FromHwnd(hwnd);
				if (hwndSource != null)
				{
					Window window = hwndSource.RootVisual as Window;
					if (window == null)
					{
						return IntPtr.Zero;
					}
				}
				if ((double)structure.cx < MinWidth)
				{
					structure.cx = (int)MinWidth;
				}
				if ((double)structure.cy < MinHeight)
				{
					structure.cy = (int)MinHeight;
				}
				Point pt = new Point(structure.x, structure.y);
				IntPtr hMonitor = MonitorFromPoint(pt, MonitorOptions.MONITOR_DEFAULTTONEAREST);
				Monitorinfo monitorinfo = new Monitorinfo();
				if (GetMonitorInfo(hMonitor, monitorinfo))
				{
					if (structure.x < monitorinfo.rcWork.left)
					{
						structure.x = monitorinfo.rcWork.left;
					}
					if (structure.y < monitorinfo.rcWork.top)
					{
						structure.y = monitorinfo.rcWork.top;
					}
				}
			}
			if (WindowState == WindowState.Normal)
			{
				cy = structure.cy;
				cx = structure.cx;
			}
			Marshal.StructureToPtr(structure, lParam, fDeleteOld: true);
			handled = true;
			break;
		}
		case 5:
		{
			WINDOWPLACEMENT placement = new WINDOWPLACEMENT
			{
				length = Marshal.SizeOf(typeof(WINDOWPLACEMENT))
			};
			WindowHelper.HWND hWND = WindowHelper.HWND.Cast(hwnd);
			if (!WindowHelper.GetWindowPlacement(hWND, ref placement))
			{
				int num = placement.rcNormalPosition_right - placement.rcNormalPosition_left;
				int num2 = placement.rcNormalPosition_bottom - placement.rcNormalPosition_top;
				if ((double)num < 0.0 || (double)num2 < 0.0)
				{
					WINDOWPLACEMENT wp = placement;
					wp.rcNormalPosition_right = wp.rcNormalPosition_left + cx;
					wp.rcNormalPosition_bottom = wp.rcNormalPosition_top + cy;
					WindowHelper.SetWindowPlacement(hWND, ref wp);
				}
				else
				{
					cx = num;
					cy = num2;
				}
			}
			break;
		}
		}
		return (IntPtr)0;
	}

	internal new Size GetHwndNonClientAreaSizeInMeasureUnits()
	{
		Rect clientBounds = ClientBounds;
		Rect windowBounds = WindowBounds;
		System.Windows.Point point = new System.Windows.Point(windowBounds.right - windowBounds.left - (clientBounds.right - clientBounds.left), windowBounds.bottom - windowBounds.top - (clientBounds.bottom - clientBounds.top));
		if (_hs != null && _hs.CompositionTarget != null)
		{
			_ = _hs.CompositionTarget.TransformFromDevice;
			if (true)
			{
				point = _hs.CompositionTarget.TransformFromDevice.Transform(point);
			}
		}
		return new Size(Math.Max(0.0, point.X), Math.Max(0.0, point.Y));
	}

	private Size MeasureOverrideHelper(Size constraint)
	{
		if (_hs == null || _hs.CompositionTarget == null)
		{
			return new Size(0.0, 0.0);
		}
		if (VisualChildrenCount > 0 && GetVisualChild(0) is UIElement uIElement)
		{
			Size hwndNonClientAreaSizeInMeasureUnits = GetHwndNonClientAreaSizeInMeasureUnits();
			uIElement.Measure(new Size
			{
				Width = ((constraint.Width == double.PositiveInfinity) ? double.PositiveInfinity : Math.Max(0.0, constraint.Width - hwndNonClientAreaSizeInMeasureUnits.Width)),
				Height = ((constraint.Height == double.PositiveInfinity) ? double.PositiveInfinity : Math.Max(0.0, constraint.Height - hwndNonClientAreaSizeInMeasureUnits.Height))
			});
			Size desiredSize = uIElement.DesiredSize;
			return new Size(desiredSize.Width + hwndNonClientAreaSizeInMeasureUnits.Width, desiredSize.Height + hwndNonClientAreaSizeInMeasureUnits.Height);
		}
		return GetSizeFromHwndInMeasureUnits();
	}

	internal new Size GetSizeFromHwndInMeasureUnits()
	{
		System.Windows.Point point = new System.Windows.Point(0.0, 0.0);
		Rect windowBounds = WindowBounds;
		point.X = windowBounds.right - windowBounds.left;
		point.Y = windowBounds.bottom - windowBounds.top;
		if (_hs != null && _hs.CompositionTarget != null)
		{
			point = _hs.CompositionTarget.TransformFromDevice.Transform(point);
		}
		return new Size(point.X, point.Y);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		if (_hs == null || _hs.CompositionTarget == null)
		{
			return base.MeasureOverride(availableSize);
		}
		Size constraint = new Size(availableSize.Width, availableSize.Height);
		WindowMinMax windowMinMax = GetWindowMinMax();
		constraint.Width = Math.Max(windowMinMax.minWidth, Math.Min(constraint.Width, windowMinMax.maxWidth));
		constraint.Height = Math.Max(windowMinMax.minHeight, Math.Min(constraint.Height, windowMinMax.maxHeight));
		Size size = MeasureOverrideHelper(constraint);
		return new Size(Math.Max(size.Width, windowMinMax.minWidth), Math.Max(size.Height, windowMinMax.minHeight));
	}

	protected override Size ArrangeOverride(Size arrangeBounds)
	{
		if (_hs == null || _hs.CompositionTarget == null)
		{
			return arrangeBounds;
		}
		WindowMinMax windowMinMax = GetWindowMinMax();
		arrangeBounds.Width = Math.Max(windowMinMax.minWidth, Math.Min(arrangeBounds.Width, windowMinMax.maxWidth));
		arrangeBounds.Height = Math.Max(windowMinMax.minHeight, Math.Min(arrangeBounds.Height, windowMinMax.maxHeight));
		if (VisualChildrenCount > 0 && GetVisualChild(0) is UIElement uIElement)
		{
			Size hwndNonClientAreaSizeInMeasureUnits = GetHwndNonClientAreaSizeInMeasureUnits();
			uIElement.Arrange(new System.Windows.Rect(new Size
			{
				Width = Math.Max(0.0, arrangeBounds.Width - hwndNonClientAreaSizeInMeasureUnits.Width),
				Height = Math.Max(0.0, arrangeBounds.Height - hwndNonClientAreaSizeInMeasureUnits.Height)
			}));
		}
		return arrangeBounds;
	}
}
