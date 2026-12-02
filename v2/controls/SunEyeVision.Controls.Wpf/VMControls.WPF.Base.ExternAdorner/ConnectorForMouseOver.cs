using System.Windows;
using SunEyeVision.UIHelper.Service;
using SunEyeVision.Utility;

namespace SunEyeVision.Controls.Wpf.Base.ExternAdorner;

/// <summary>
/// 给Item加上4个锚点
/// </summary>
public class ConnectorForMouseOver : AdornerProvider
{
	private readonly AdornerPanel adornerPanel = null;

	private readonly AdornerPanel subAdornerPanel;

	public ConnectorForMouseOver()
	{
		adornerPanel = new AdornerPanelAttachToWorkArea();
		Adorners.Add(adornerPanel);
		subAdornerPanel = new AdornerPanel();
	}

	protected override void OnInitialized()
	{
		if (ExtendedItem is DiagramItem diagramItem)
		{
			ZoomArea parent = diagramItem.GetParent<ZoomArea>();
			adornerPanel.WorkAreaElement = parent;
			subAdornerPanel.Width = diagramItem.ActualWidth;
			subAdornerPanel.Height = diagramItem.ActualHeight;
			subAdornerPanel.HorizontalAlignment = HorizontalAlignment.Left;
			subAdornerPanel.VerticalAlignment = VerticalAlignment.Top;
			adornerPanel.Children.Add(subAdornerPanel);
		}
		base.OnInitialized();
	}

	protected override void OnRemove()
	{
		base.OnRemove();
	}
}
