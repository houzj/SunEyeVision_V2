using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.UIHelper.Service;

namespace SunEyeVision.Controls.Wpf.Base.ExternAdorner;

public class BorderForMouseOver : AdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	public BorderForMouseOver()
	{
		adornerPanel = new AdornerPanel();
		Adorners.Add(adornerPanel);
		Border border = new Border
		{
			BorderThickness = new Thickness(2.0),
			BorderBrush = Brushes.DodgerBlue,
			Margin = new Thickness(-2.0)
		};
		AdornerPanel.SetPlacement(border, AdornerPlacement.FillContent);
		adornerPanel.Children.Add(border);
	}
}
