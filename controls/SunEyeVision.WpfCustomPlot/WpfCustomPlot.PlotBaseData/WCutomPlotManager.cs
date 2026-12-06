using System;
using System.Collections.Generic;
using System.Windows.Threading;

namespace SunEyeVision.WpfCustomPlot.PlotBaseData;

public class WCutomPlotManager
{
	public static DispatcherTimer timer;

	private static readonly WCutomPlotManager _instance;

	public List<WCustomPlotControl> WCustomPlotControls = new List<WCustomPlotControl>();

	public static WCutomPlotManager Instance => _instance;

	static WCutomPlotManager()
	{
		timer = new DispatcherTimer();
		_instance = null;
		_instance = new WCutomPlotManager();
		timer.Tick += timer_out;
	}

	public void PlotDrawTimerStart()
	{
		if (!timer.IsEnabled)
		{
			timer.Interval = new TimeSpan(0, 0, 0, 0, 1000);
			timer.IsEnabled = true;
			timer.Start();
		}
	}

	public static void timer_out(object sender, EventArgs e)
	{
		foreach (WCustomPlotControl wCustomPlotControl in Instance.WCustomPlotControls)
		{
			if (wCustomPlotControl.isNeedTimerDraw)
			{
				wCustomPlotControl.Draw();
				wCustomPlotControl.isNeedTimerDraw = false;
			}
		}
	}
}
