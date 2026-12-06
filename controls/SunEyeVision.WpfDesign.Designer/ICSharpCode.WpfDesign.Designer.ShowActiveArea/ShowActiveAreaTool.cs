using System.Windows;
using System.Windows.Controls;
using ICSharpCode.WpfDesign.Designer.Controls;

namespace ICSharpCode.WpfDesign.Designer.ShowActiveArea;

public class ShowActiveAreaTool
{
	private GrayOutDesignerExceptActiveArea grayOut;

	private Rect _lastShowRect;

	private DesignItem _lastDi = null;

	private ShowActiveAreaBase getActiveArea(DesignItem di)
	{
		if (di.View is IShowActiveArea showActiveArea)
		{
			return showActiveArea.GetShowActiveArea();
		}
		if (di.View is Grid)
		{
			return new GridShowActiveArea();
		}
		if (di.View is Canvas)
		{
			return new CanvasShowActiveArea();
		}
		return null;
	}

	public void ShowActiveArea(Rect rect, ServiceContainer services, DesignItem di)
	{
		ShowActiveAreaBase activeArea = getActiveArea(di);
		if (activeArea == null)
		{
			_lastShowRect = default;
			return;
		}
		Rect activeRect = activeArea.GetActiveRect(rect, di);
		if (_lastShowRect != activeRect)
		{
			_lastShowRect = activeRect;
			GrayOutDesignerExceptActiveArea.Stop(ref grayOut);
			GrayOutDesignerExceptActiveArea.Start(ref grayOut, services, di.View, activeRect);
		}
	}

	public void StopShow()
	{
		GrayOutDesignerExceptActiveArea.Stop(ref grayOut);
		_lastShowRect = default;
	}
}
