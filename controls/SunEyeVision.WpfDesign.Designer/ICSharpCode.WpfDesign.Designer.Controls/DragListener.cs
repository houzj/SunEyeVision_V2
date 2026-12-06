using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Xaml;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class DragListener
{
	private static DragListener CurrentListener;

	public Transform Transform { get; set; }

	public IInputElement Target { get; private set; }

	public Point StartPoint { get; private set; }

	public Point CurrentPoint { get; private set; }

	public Vector DeltaDelta { get; private set; }

	public bool IsActive { get; private set; }

	public bool IsDown { get; private set; }

	public bool IsCanceled { get; private set; }

	public Vector Delta
	{
		get
		{
			if (Transform != null)
			{
				Matrix value = Transform.Value;
				value.Invert();
				return value.Transform(CurrentPoint - StartPoint);
			}
			return CurrentPoint - StartPoint;
		}
	}

	public event DragHandler MouseDown;

	public event DragHandler Started;

	public event DragHandler Changed;

	public event DragHandler Completed;

	static DragListener()
	{
		InputManager.Current.PostProcessInput += PostProcessInput;
	}

	public DragListener(IInputElement target)
	{
		Target = target;
		Target.PreviewMouseLeftButtonDown += Target_MouseDown;
		Target.PreviewMouseMove += Target_MouseMove;
		Target.PreviewMouseLeftButtonUp += Target_MouseUp;
	}

	public void ExternalStart()
	{
		Target_MouseDown(null, null);
	}

	public void ExternalMouseMove(MouseEventArgs e)
	{
		Target_MouseMove(null, e);
	}

	public void ExternalStop()
	{
		Target_MouseUp(null, null);
	}

	private static void PostProcessInput(object sender, ProcessInputEventArgs e)
	{
		if (CurrentListener != null && e.StagingItem.Input is KeyEventArgs { Key: Key.Escape })
		{
			Mouse.Capture(null);
			CurrentListener.IsDown = false;
			CurrentListener.IsCanceled = true;
			CurrentListener.Complete();
		}
	}

	public void ExternReleaseCapture()
	{
		Mouse.Capture(null);
		Target_MouseUp(null, null);
		if (CurrentListener != null)
		{
			CurrentListener.IsDown = false;
			CurrentListener.IsCanceled = true;
			CurrentListener.Complete();
		}
	}

	private void Target_MouseDown(object sender, MouseButtonEventArgs e)
	{
		StartPoint = Mouse.GetPosition(null);
		CurrentPoint = StartPoint;
		DeltaDelta = default;
		IsDown = true;
		IsCanceled = false;
		if (MouseDown != null)
		{
			MouseDown(this);
		}
	}

	private void Target_MouseMove(object sender, MouseEventArgs e)
	{
		if (!IsDown)
		{
			return;
		}
		if (sender is ResizeThumb && ((XamlDesignItem)(((AdornerPanel)((FrameworkElement)sender).Parent)?.AdornedDesignItem))?.Component is Grid)
		{
			string text = (((XamlDesignItem)(((XamlDesignItem)(((AdornerPanel)((FrameworkElement)sender).Parent)?.AdornedDesignItem))?.Parent))?.ComponentType)?.Name;
			if (text == "TabColumnItem" || text == "GroupBox")
			{
				return;
			}
		}
		DeltaDelta = e.GetPosition(null) - CurrentPoint;
		CurrentPoint += DeltaDelta;
		if (!IsActive && (Math.Abs(Delta.X) >= SystemParameters.MinimumHorizontalDragDistance || Math.Abs(Delta.Y) >= SystemParameters.MinimumVerticalDragDistance))
		{
			IsActive = true;
			CurrentListener = this;
			if (Started != null)
			{
				Started(this);
			}
		}
		if (IsActive && Changed != null)
		{
			Changed(this);
		}
	}

	private void Target_MouseUp(object sender, MouseButtonEventArgs e)
	{
		IsDown = false;
		if (IsActive)
		{
			Complete();
		}
	}

	private void Complete()
	{
		IsActive = false;
		CurrentListener = null;
		if (Completed != null)
		{
			Completed(this);
		}
	}
}
