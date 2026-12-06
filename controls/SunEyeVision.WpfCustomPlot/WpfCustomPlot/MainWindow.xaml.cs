using System.Windows;
using System.Windows.Markup;

namespace SunEyeVision.WpfCustomPlot;

public partial class MainWindow : Window, IComponentConnector
{
	public MainWindow()
	{
		InitializeComponent();
	}

	public void complete(double time, int count)
	{
		showlog.Text = "耗时：" + time.ToString("0.0");
		showlog12.Text = "个数：" + count;
	}

	public void ShowMouseClosePoint(double x, double y)
	{
		showlog3.Text = "当前点:" + x;
	}

	private void btn_point_Click(object sender, RoutedEventArgs e)
	{
	}

	private void btn_update_Click(object sender, RoutedEventArgs e)
	{
		WPlot.Draw();
	}
}
