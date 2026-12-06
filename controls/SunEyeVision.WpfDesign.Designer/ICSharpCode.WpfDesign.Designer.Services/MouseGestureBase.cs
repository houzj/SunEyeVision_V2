using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// Base class for classes handling mouse gestures on the design surface.
/// </summary>
public abstract class MouseGestureBase
{
	public static class MouseButtonHelper
	{
		private static readonly uint k_DoubleClickSpeed;

		private const double k_MaxMoveDistance = 10.0;

		private static long _LastClickTicks;

		private static Point _LastPosition;

		private static WeakReference _LastSender;

		[DllImport("user32.dll")]
		private static extern uint GetDoubleClickTime();

		static MouseButtonHelper()
		{
			_LastClickTicks = 0L;
			k_DoubleClickSpeed = GetDoubleClickTime();
		}

		internal static bool IsDoubleClick(object sender, MouseButtonEventArgs e)
		{
			Point position = e.GetPosition(null);
			long ticks = DateTime.Now.Ticks;
			long num = ticks - _LastClickTicks;
			long num2 = num / 10000;
			bool flag = num2 <= k_DoubleClickSpeed;
			bool flag2 = _LastSender != null && sender.Equals(_LastSender.Target);
			if ((flag2 & flag) && Distance(position, _LastPosition) <= 10.0)
			{
				_LastClickTicks = 0L;
				_LastSender = null;
				return true;
			}
			_LastClickTicks = ticks;
			_LastPosition = position;
			if (!flag)
			{
				_LastSender = new WeakReference(sender);
			}
			return false;
		}

		private static double Distance(Point pointA, Point pointB)
		{
			double num = pointA.X - pointB.X;
			double num2 = pointA.Y - pointB.Y;
			return Math.Sqrt(num * num + num2 * num2);
		}
	}

	protected IDesignPanel designPanel;

	protected ServiceContainer services;

	protected bool canAbortWithEscape = true;

	private bool isStarted;

	/// <summary>
	/// Checks if <paramref name="button" /> is the only button that is currently pressed.
	/// </summary>
	public static bool IsOnlyButtonPressed(MouseEventArgs e, MouseButton button)
	{
		return e.LeftButton == ((button == MouseButton.Left) ? MouseButtonState.Pressed : MouseButtonState.Released) && e.MiddleButton == ((button == MouseButton.Middle) ? MouseButtonState.Pressed : MouseButtonState.Released) && e.RightButton == ((button == MouseButton.Right) ? MouseButtonState.Pressed : MouseButtonState.Released) && e.XButton1 == ((button == MouseButton.XButton1) ? MouseButtonState.Pressed : MouseButtonState.Released) && e.XButton2 == ((button == MouseButton.XButton2) ? MouseButtonState.Pressed : MouseButtonState.Released);
	}

	public void Start(IDesignPanel designPanel, MouseButtonEventArgs e)
	{
		if (designPanel == null)
		{
			throw new ArgumentNullException("designPanel");
		}
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		if (isStarted)
		{
			throw new InvalidOperationException("Gesture already was started");
		}
		isStarted = true;
		this.designPanel = designPanel;
		services = designPanel.Context.Services;
		if (designPanel.CaptureMouse())
		{
			RegisterEvents();
			OnStarted(e);
		}
		else
		{
			Stop();
		}
	}

	private void RegisterEvents()
	{
		designPanel.LostMouseCapture += OnLostMouseCapture;
		designPanel.MouseDown += OnMouseDown;
		designPanel.MouseMove += OnMouseMove;
		designPanel.MouseUp += OnMouseUp;
		designPanel.KeyDown += OnKeyDown;
		designPanel.PreviewMouseLeftButtonDown += OnPreviewMouseLeftButtonDown;
		designPanel.PreviewMouseLeftButtonUp += OnPreviewMouseLeftButtonUp;
		designPanel.PreviewMouseRightButtonDown += OnPreviewMouseRightButtonDown;
		designPanel.PreviewMouseRightButtonUp += OnPreviewMouseRightButtonUp;
	}

	private void UnRegisterEvents()
	{
		designPanel.LostMouseCapture -= OnLostMouseCapture;
		designPanel.MouseDown -= OnMouseDown;
		designPanel.MouseMove -= OnMouseMove;
		designPanel.MouseUp -= OnMouseUp;
		designPanel.KeyDown -= OnKeyDown;
		designPanel.PreviewMouseLeftButtonDown -= OnPreviewMouseLeftButtonDown;
		designPanel.PreviewMouseLeftButtonUp -= OnPreviewMouseLeftButtonUp;
		designPanel.PreviewMouseRightButtonDown -= OnPreviewMouseRightButtonDown;
		designPanel.PreviewMouseRightButtonUp -= OnPreviewMouseRightButtonUp;
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		if (canAbortWithEscape && e.Key == Key.Escape)
		{
			e.Handled = true;
			Stop();
		}
	}

	private void OnLostMouseCapture(object sender, MouseEventArgs e)
	{
		Stop();
	}

	protected virtual void OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (MouseButtonHelper.IsDoubleClick(sender, e))
		{
			OnMouseDoubleClick(sender, e);
		}
	}

	protected virtual void OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
	}

	protected virtual void OnPreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
	}

	protected virtual void OnPreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
	{
	}

	protected virtual void OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
	}

	protected virtual void OnMouseDown(object sender, MouseButtonEventArgs e)
	{
	}

	protected virtual void OnMouseMove(object sender, MouseEventArgs e)
	{
	}

	protected virtual void OnMouseUp(object sender, MouseButtonEventArgs e)
	{
		Stop();
	}

	protected void Stop()
	{
		if (isStarted)
		{
			isStarted = false;
			designPanel.ReleaseMouseCapture();
			UnRegisterEvents();
			OnStopped();
		}
	}

	protected virtual void OnStarted(MouseButtonEventArgs e)
	{
	}

	protected virtual void OnStopped()
	{
	}
}
