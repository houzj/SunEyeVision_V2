using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public class ExternalHost : ElementHost
{
	public static Queue<Action> SaveImageQue;

	private static DispatcherTimer timer;

	public static Dictionary<ExternalHost, RenderTargetBitmap> RenderDic;

	private static List<ExternalHost> _subHosts;

	public static List<ExternalHost> SubHosts => _subHosts;

	static ExternalHost()
	{
		SaveImageQue = new Queue<Action>();
		RenderDic = new Dictionary<ExternalHost, RenderTargetBitmap>();
		_subHosts = new List<ExternalHost>();
		timer = new DispatcherTimer();
		timer.Interval = TimeSpan.FromMilliseconds(500.0);
		timer.Tick += timer1_Tick;
		timer.Start();
	}

	private static void timer1_Tick(object sender, EventArgs e)
	{
		while (Enumerable.Count(SaveImageQue) > 0)
		{
			Action action = SaveImageQue.Dequeue();
			action();
		}
	}

	public static ExternalHost Genarate()
	{
		Root root = Root.Genarate();
		ExternalHost externalHost = new ExternalHost
		{
			Dock = DockStyle.Fill,
			Location = new Point(0, 0),
			TabIndex = 0
		};
		using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
		{
			float dpiX = graphics.DpiX;
			float dpiY = graphics.DpiY;
			float num = dpiX / 96f;
			float num2 = dpiY / 96f;
			if (root == null)
			{
				return externalHost;
			}
			externalHost.Size = new Size((int)(root.Width * (double)num), (int)(root.Height * (double)num2));
		}
		externalHost.Child = root;
		return externalHost;
	}

	public static List<ExternalHost> SubGenarate()
	{
		List<ExternalHost> result = new List<ExternalHost>();
		Root root = Root.Genarate();
		if (root == null)
		{
			return result;
		}
		_subHosts.Clear();
		RenderDic.Clear();
		using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
		{
			float dpiX = graphics.DpiX;
			float dpiY = graphics.DpiY;
			float num = dpiX / 96f;
			float num2 = dpiY / 96f;
		}
		return result;
	}

	protected override void WndProc(ref Message m)
	{
		base.WndProc(ref m);
		if (m.Msg == 1024)
		{
			switch ((int)m.LParam)
			{
			case 2:
				Dispose();
				GC.Collect();
				break;
			case 255:
				FrontendWindowInstanceHelper.AddHwnd((int)Handle);
				break;
			case 772:
				Visible = false;
				FrontendWindowInstanceHelper.RemoveHwnd((int)Handle);
				break;
			}
		}
	}
}
