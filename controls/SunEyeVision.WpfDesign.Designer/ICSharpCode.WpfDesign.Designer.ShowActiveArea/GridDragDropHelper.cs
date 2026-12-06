using System;
using System.Windows;
using System.Windows.Input;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.ShowActiveArea;

public class GridDragDropHelper
{
	private ShowActiveAreaTool _showActiveAreaTool = new ShowActiveAreaTool();

	public event EventHandler<object> OnDrop;

	internal void designPanel_DragOver(object sender, object e)
	{
		designPanel_MouseOverMove(sender, e);
	}

	private void designPanel_MouseOverMove(object sender, object e)
	{
		if (!(sender is IDesignPanel))
		{
			return;
		}
		IDesignPanel designPanel = (IDesignPanel)sender;
		Point mousePosition = ((e is MouseEventArgs) ? (e as MouseEventArgs).GetPosition(designPanel) : (e as DragEventArgs).GetPosition(designPanel));
		DesignPanelHitTestResult result = default;
		designPanel.HitTest(mousePosition, testAdorners: false, testDesignSurface: true, (DesignPanelHitTestResult r) =>
		{
			if (r.ModelHit == null)
			{
				return true;
			}
			if (!(r.ModelHit.Component is ISubPanelRoot))
			{
				return true;
			}
			result = r;
			return false;
		}, HitTestType.Default);
		if (result.ModelHit != null)
		{
			DesignItem modelHit = result.ModelHit;
			Point point = ((e is MouseEventArgs) ? (e as MouseEventArgs).GetPosition(modelHit.View) : (e as DragEventArgs).GetPosition(modelHit.View));
			ServiceContainer services = modelHit.Context.Services;
			if (!(point.X < 0.0) && !(point.Y < 0.0))
			{
				showContainerArea(new Rect(point.X, point.Y, 1.0, 1.0), services, modelHit);
			}
		}
	}

	internal void designPanel_DragLeave(object sender, DragEventArgs e)
	{
		_showActiveAreaTool?.StopShow();
	}

	internal void designPanel_Drop(object sender, object e)
	{
		OnDrop?.Invoke(sender, e);
		_showActiveAreaTool?.StopShow();
	}

	private void showContainerArea(Rect rect, ServiceContainer services, DesignItem di)
	{
		_showActiveAreaTool.ShowActiveArea(rect, services, di);
	}
}
