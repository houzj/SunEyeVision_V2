using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace SunEyeVision.Watchdog;

/// <summary>
/// 入口。对齐原厂 <c>vServerApp</c>：单实例，已在运行则不再启动第二个。
/// </summary>
internal static class Program
{
	private const string MutexName = @"Local\SunEyeVision.Watchdog.SingleInstance";

	[STAThread]
	private static void Main()
	{
		using Mutex mutex = new Mutex(true, MutexName, out bool createdNew);
		if (!createdNew)
		{
			return;
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Watchdog.ini");
		try
		{
			WatchdogConfig config = WatchdogConfig.Load(configPath);
			Application.Run(new WatchdogForm(config));
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "看护程序启动失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}
}
