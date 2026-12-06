using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Controls;
using ICSharpCode.WpfDesign.Extensions;

namespace ICSharpCode.WpfDesign.Designer.Extensions;

[ExtensionFor(typeof(FrameworkElement))]
[ExtensionServer(typeof(OnlyOneItemSelectedExtensionServer))]
public class CanvasPositionExtension : AdornerProvider
{
	private MarginHandle[] _handles;

	private MarginHandle _leftHandle;

	private MarginHandle _topHandle;

	private MarginHandle _rightHandle;

	private MarginHandle _bottomHandle;

	private Canvas _canvas;

	protected override void OnInitialized()
	{
		base.OnInitialized();
		if (ExtendedItem.Parent != null && ExtendedItem.Parent.ComponentType == typeof(Canvas))
		{
			FrameworkElement frameworkElement = (FrameworkElement)ExtendedItem.Component;
			AdornerPanel adornerPanel = new AdornerPanel();
			if (frameworkElement.LayoutTransform.Value == Matrix.Identity && frameworkElement.RenderTransform.Value == Matrix.Identity)
			{
				_canvas = ExtendedItem.Parent.View as Canvas;
				_handles = new MarginHandle[4]
				{
					(_leftHandle = new CanvasPositionHandle(ExtendedItem, adornerPanel, HandleOrientation.Left)),
					(_topHandle = new CanvasPositionHandle(ExtendedItem, adornerPanel, HandleOrientation.Top)),
					(_rightHandle = new CanvasPositionHandle(ExtendedItem, adornerPanel, HandleOrientation.Right)),
					(_bottomHandle = new CanvasPositionHandle(ExtendedItem, adornerPanel, HandleOrientation.Bottom))
				};
			}
			if (adornerPanel != null)
			{
				Adorners.Add(adornerPanel);
			}
		}
	}

	public void HideHandles()
	{
		if (_handles != null)
		{
			MarginHandle[] handles = _handles;
			foreach (MarginHandle marginHandle in handles)
			{
				marginHandle.ShouldBeVisible = false;
				marginHandle.Visibility = Visibility.Hidden;
			}
		}
	}

	public void ShowHandles()
	{
		if (_handles != null)
		{
			MarginHandle[] handles = _handles;
			foreach (MarginHandle marginHandle in handles)
			{
				marginHandle.ShouldBeVisible = true;
				marginHandle.Visibility = Visibility.Visible;
				marginHandle.DecideVisiblity(marginHandle.HandleLength);
			}
		}
	}
}
