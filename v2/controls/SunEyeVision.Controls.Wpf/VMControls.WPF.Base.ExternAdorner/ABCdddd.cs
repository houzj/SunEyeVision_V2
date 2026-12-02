using System;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.UIHelper.Service;

namespace SunEyeVision.Controls.Wpf.Base.ExternAdorner;

/// <summary>
/// 测试用
/// </summary>
public class ABCdddd : AdornerProvider
{
	private readonly AdornerPanel adornerPanel;

	public ABCdddd()
	{
		adornerPanel = new AdornerPanel();
		Adorners.Add(adornerPanel);
		adornerPanel.Children.Add(new Grid
		{
			Width = 60.0,
			Height = 60.0,
			Background = Brushes.Red
		});
		Console.WriteLine("BBBBBB");
	}
}
