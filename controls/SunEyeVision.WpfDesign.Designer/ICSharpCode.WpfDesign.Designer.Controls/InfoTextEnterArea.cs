using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ICSharpCode.WpfDesign.Adorners;
using ICSharpCode.WpfDesign.Designer.Services;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A Info text area.
/// </summary>
public sealed class InfoTextEnterArea : FrameworkElement
{
	private Geometry activeAreaGeometry;

	private AdornerPanel adornerPanel;

	private IDesignPanel designPanel;

	public Geometry ActiveAreaGeometry
	{
		get
		{
			return activeAreaGeometry;
		}
		set
		{
			activeAreaGeometry = value;
		}
	}

	public InfoTextEnterArea()
	{
		IsHitTestVisible = false;
	}

	public static void Start(ref InfoTextEnterArea grayOut, ServiceContainer services, UIElement activeContainer, string text)
	{
		Start(ref grayOut, services, activeContainer, new Rect(activeContainer.RenderSize), text);
	}

	public static void Start(ref InfoTextEnterArea grayOut, ServiceContainer services, UIElement activeContainer, Rect activeRectInActiveContainer, string text)
	{
		DesignPanel designPanel = services.GetService<IDesignPanel>() as DesignPanel;
		OptionService service = services.GetService<OptionService>();
		if (designPanel != null && grayOut == null && service != null && service.GrayOutDesignSurfaceExceptParentContainerWhenDragging)
		{
			grayOut = new InfoTextEnterArea();
			grayOut.designPanel = designPanel;
			grayOut.adornerPanel = new AdornerPanel();
			grayOut.adornerPanel.Order = AdornerOrder.Background;
			grayOut.adornerPanel.SetAdornedElement(designPanel.Context.RootItem.View, null);
			grayOut.ActiveAreaGeometry = new RectangleGeometry(activeRectInActiveContainer, 0.0, 0.0, (Transform)activeContainer.TransformToVisual(grayOut.adornerPanel.AdornedElement));
			TextBlock textBlock = new TextBlock
			{
				Text = text
			};
			textBlock.FontSize = 10.0;
			textBlock.ClipToBounds = true;
			textBlock.Width = ((FrameworkElement)activeContainer).ActualWidth;
			textBlock.Height = ((FrameworkElement)activeContainer).ActualHeight;
			textBlock.VerticalAlignment = VerticalAlignment.Top;
			textBlock.HorizontalAlignment = HorizontalAlignment.Left;
			textBlock.RenderTransform = (Transform)activeContainer.TransformToVisual(grayOut.adornerPanel.AdornedElement);
			grayOut.adornerPanel.Children.Add(textBlock);
			designPanel.Adorners.Add(grayOut.adornerPanel);
		}
	}

	public static void Stop(ref InfoTextEnterArea grayOut)
	{
		if (grayOut != null)
		{
			IDesignPanel designPanel = grayOut.designPanel;
			AdornerPanel item = grayOut.adornerPanel;
			designPanel.Adorners.Remove(item);
			grayOut = null;
		}
	}
}
