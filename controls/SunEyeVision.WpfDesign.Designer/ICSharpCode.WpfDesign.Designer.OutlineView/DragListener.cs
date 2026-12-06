using System;
using System.Windows;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public class DragListener
{
	private FrameworkElement target;

	private Point startPoint;

	private bool ready;

	private MouseButtonEventArgs args;

	public event MouseButtonEventHandler DragStarted;

	public DragListener(FrameworkElement target)
	{
		this.target = target;
		target.AddHandler(Mouse.MouseDownEvent, new MouseButtonEventHandler(MouseButtonDown), handledEventsToo: true);
		target.PreviewMouseMove += MouseMove;
		target.PreviewMouseLeftButtonUp += MouseLeftButtonUp;
	}

	private void MouseButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left && Mouse.Captured == null)
		{
			ready = true;
			startPoint = e.GetPosition(target);
			args = e;
			target.CaptureMouse();
		}
	}

	private void MouseMove(object sender, MouseEventArgs e)
	{
		if (!ready)
		{
			return;
		}
		Point position = e.GetPosition(target);
		if (Math.Abs(position.X - startPoint.X) >= SystemParameters.MinimumHorizontalDragDistance || Math.Abs(position.Y - startPoint.Y) >= SystemParameters.MinimumVerticalDragDistance)
		{
			ready = false;
			if (DragStarted != null)
			{
				DragStarted(this, args);
			}
		}
	}

	private void MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ready = false;
		target.ReleaseMouseCapture();
	}
}
