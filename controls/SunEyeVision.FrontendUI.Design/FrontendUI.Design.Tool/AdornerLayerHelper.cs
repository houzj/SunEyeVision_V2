using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using SunEyeVision.Frontend.Controls;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class AdornerLayerHelper
{
	private DragAdorner _dragAdorner = null;

	private AdornerLayer _layer = null;

	private UIElement _layerUI = null;

	public void InitializeAdornerLayer(UIElement itemToDraw, UIElement layerUI)
	{
		DestoryAdorner();
		VisualBrush brush = new VisualBrush(itemToDraw);
		_dragAdorner = new DragAdorner(layerUI, itemToDraw.RenderSize, brush);
		_dragAdorner.Opacity = 0.7;
		_layer = AdornerLayer.GetAdornerLayer(layerUI);
		if (_layer != null)
		{
			_layer.Add(_dragAdorner);
		}
		_layerUI = layerUI;
	}

	public void UpdateAdornerLocation()
	{
		if (_dragAdorner != null)
		{
			Point mousePosition = MouseUtilities.GetMousePosition(_layerUI);
			_dragAdorner.SetOffsets(mousePosition.X, mousePosition.Y);
		}
	}

	public void DestoryAdorner()
	{
		if (_layer != null && _dragAdorner != null)
		{
			_layer.Remove(_dragAdorner);
			_dragAdorner = null;
		}
	}

	public void HideAdorner()
	{
		if (_layer != null && _dragAdorner != null)
		{
			_dragAdorner.Visibility = Visibility.Hidden;
		}
	}

	public void ShowAdorner()
	{
		if (_layer != null && _dragAdorner != null)
		{
			_dragAdorner.Visibility = Visibility.Visible;
		}
	}
}
