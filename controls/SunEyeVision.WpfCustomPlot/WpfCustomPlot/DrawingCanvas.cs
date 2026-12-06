using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.WpfCustomPlot;

public class DrawingCanvas : Canvas
{
	private List<Visual> visuals = new List<Visual>();

	protected override int VisualChildrenCount => visuals.Count;

	protected override Visual GetVisualChild(int index)
	{
		return visuals[index];
	}

	public void AddVisual(Visual visual)
	{
		visuals.Add(visual);
		AddVisualChild(visual);
		AddLogicalChild(visual);
	}

	public void DeleteVisual(Visual visual)
	{
		visuals.Remove(visual);
		RemoveVisualChild(visual);
		RemoveLogicalChild(visual);
	}

	public void ClearVisual()
	{
		foreach (Visual visual in visuals)
		{
			RemoveLogicalChild(visual);
			RemoveVisualChild(visual);
		}
		visuals.Clear();
	}

	public DrawingVisual GetVisual(Point point)
	{
		HitTestResult hitTestResult = VisualTreeHelper.HitTest(this, point);
		return hitTestResult.VisualHit as DrawingVisual;
	}
}
