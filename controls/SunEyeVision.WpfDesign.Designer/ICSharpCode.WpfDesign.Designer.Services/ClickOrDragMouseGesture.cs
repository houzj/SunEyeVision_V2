using System;
using System.Windows;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// Base class for mouse gestures that should start dragging only after a minimum drag distance.
/// </summary>
public abstract class ClickOrDragMouseGesture : MouseGestureBase
{
	protected Point startPoint;

	protected bool hasDragStarted;

	protected IInputElement positionRelativeTo;

	private const double MinimumDragDistance = 3.0;

	protected override void OnStarted(MouseButtonEventArgs e)
	{
		hasDragStarted = false;
		startPoint = e.GetPosition(positionRelativeTo);
	}

	protected override void OnMouseMove(object sender, MouseEventArgs e)
	{
		if (!hasDragStarted)
		{
			Vector vector = e.GetPosition(positionRelativeTo) - startPoint;
			if (Math.Abs(vector.X) >= SystemParameters.MinimumHorizontalDragDistance || Math.Abs(vector.Y) >= SystemParameters.MinimumVerticalDragDistance)
			{
				hasDragStarted = true;
				OnDragStarted(e);
			}
		}
	}

	protected override void OnStopped()
	{
		hasDragStarted = false;
	}

	protected virtual void OnDragStarted(MouseEventArgs e)
	{
	}
}
