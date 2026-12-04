using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.ServiceProcess;
using System.Text;
using System.Windows.Forms;

namespace SunEyeVision.Watchdog;

/// <summary>
/// 进程看护主窗体（无边框、隐藏、托盘常驻）。
/// 行为对齐原厂 <c>vServerApp</c>：单实例、托盘菜单（显示/接管/退出）、
/// 检测主程序与服务状态、监控目标进程是否全部消失、记录主程序崩溃。
/// </summary>
internal sealed class WatchdogForm : Form
{
	private readonly WatchdogConfig _config;

	private readonly NotifyIcon _tray;

	private readonly ToolStripMenuItem _showItem;

	private readonly ToolStripMenuItem _takeoverItem;

	private readonly ToolStripMenuItem _exitItem;

	private readonly System.Windows.Forms.Timer _timer;

	private Process _watched;

	public WatchdogForm(WatchdogConfig config)
	{
		_config = config;
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		WindowState = FormWindowState.Minimized;
		Visible = false;

		_showItem = new ToolStripMenuItem("显示主界面");
		_showItem.Click += (_, _) => ShowMainWindow();
		_takeoverItem = new ToolStripMenuItem("接管");
		_takeoverItem.Click += (_, _) => TakeOver();
		_exitItem = new ToolStripMenuItem("退出");
		_exitItem.Click += (_, _) => ExitAndKill();

		ContextMenuStrip menu = new ContextMenuStrip();
		menu.Items.Add(_showItem);
		menu.Items.Add(_takeoverItem);
		menu.Items.Add(new ToolStripSeparator());
		menu.Items.Add(_exitItem);

		_tray = new NotifyIcon
		{
			Icon = SystemIcons.Application,
			Text = "SunEyeVision 看护",
			Visible = true,
			ContextMenuStrip = menu
		};
		_tray.DoubleClick += (_, _) => ShowMainWindow();

		_timer = new System.Windows.Forms.Timer { Interval = config.CheckIntervalMs };
		_timer.Tick += (_, _) => Check();
		Load += (_, _) =>
		{
			Hide();
			WriteLog("看护已启动，主程序=" + config.MainProcess + "，服务=" + config.ServiceName);
			Check();
			_timer.Start();
		};
	}

	/// <summary>主程序是否在运行；顺带挂接退出事件以记录崩溃退出码。</summary>
	private bool CheckMainProcess()
	{
		Process[] processes = Process.GetProcessesByName(_config.MainProcess);
		if (processes.Length == 0)
		{
			_watched = null;
			return false;
		}
		Process current = processes[0];
		if (_watched == null || _watched.Id != current.Id)
		{
			_watched = current;
			try
			{
				current.EnableRaisingEvents = true;
				current.Exited += OnWatchedExited;
			}
			catch (InvalidOperationException)
			{
				// 进程已退出：不挂接，下一轮按“未运行”处理。
			}
		}
		return true;
	}

	private void OnWatchedExited(object sender, EventArgs e)
	{
		int exitCode = -1;
		try
		{
			exitCode = ((Process)sender).ExitCode;
		}
		catch (InvalidOperationException)
		{
		}
		if (_config.DumpEnabled)
		{
			WriteLog("主程序退出，退出码=" + exitCode + "，DumpType=" + _config.DumpType);
		}
	}

	/// <summary>服务状态：未安装 / 已停止 / 运行中。</summary>
	private string GetServiceState()
	{
		try
		{
			using ServiceController controller = new ServiceController(_config.ServiceName);
			return controller.Status == ServiceControllerStatus.Running ? "运行中" : controller.Status.ToString();
		}
		catch (InvalidOperationException)
		{
			return "未安装";
		}
		catch (System.ComponentModel.Win32Exception)
		{
			// 服务不存在时 .NET 在不同版本抛的异常类型不同（Win32 1060 等），
			// 托盘状态显示不能因此让看护程序崩溃。
			return "未安装";
		}
	}

	private void Check()
	{
		bool mainRunning = CheckMainProcess();
		_showItem.Enabled = mainRunning;
		_takeoverItem.Enabled = !mainRunning;
		_tray.Text = "SunEyeVision 看护（主程序" + (mainRunning ? "运行中" : "未运行")
			+ "，服务" + GetServiceState() + "）";

		if (_config.WatchProcesses.Length == 0)
		{
			return;
		}
		foreach (string name in _config.WatchProcesses)
		{
			if (Process.GetProcessesByName(name).Length > 0)
			{
				return;
			}
		}
		WriteLog("监控目标进程全部消失，看护程序退出");
		_timer.Stop();
		_tray.Visible = false;
		Application.Exit();
	}

	private void ShowMainWindow()
	{
		Process[] processes = Process.GetProcessesByName(_config.MainProcess);
		if (processes.Length == 0)
		{
			return;
		}
		IntPtr handle = processes[0].MainWindowHandle;
		if (handle == IntPtr.Zero)
		{
			return;
		}
		NativeMethods.ShowWindow(handle, 1);
		NativeMethods.SetForegroundWindow(handle);
	}

	private void TakeOver()
	{
		if (_config.MainExecutable == null || !File.Exists(_config.MainExecutable))
		{
			MessageBox.Show("主程序不存在：" + _config.MainExecutable, "接管失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
			return;
		}
		Process.Start(new ProcessStartInfo
		{
			FileName = _config.MainExecutable,
			WorkingDirectory = Path.GetDirectoryName(_config.MainExecutable)
		});
		WriteLog("已接管拉起主程序：" + _config.MainExecutable);
	}

	private void ExitAndKill()
	{
		foreach (Process process in Process.GetProcessesByName(_config.MainProcess))
		{
			try
			{
				process.Kill();
			}
			catch (InvalidOperationException)
			{
			}
		}
		WriteLog("用户选择退出，已停止主程序");
		_timer.Stop();
		_tray.Visible = false;
		Application.Exit();
	}

	private void WriteLog(string message)
	{
		string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _config.LogFile);
		File.AppendAllText(path,
			DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + message + Environment.NewLine,
			new UTF8Encoding(false));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_timer?.Dispose();
			if (_tray != null)
			{
				_tray.Visible = false;
				_tray.Dispose();
			}
		}
		base.Dispose(disposing);
	}
}

/// <summary>托盘“显示主界面”需要的最小窗口 API。</summary>
internal static class NativeMethods
{
	[System.Runtime.InteropServices.DllImport("user32.dll")]
	internal static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	internal static extern bool SetForegroundWindow(IntPtr hWnd);
}
