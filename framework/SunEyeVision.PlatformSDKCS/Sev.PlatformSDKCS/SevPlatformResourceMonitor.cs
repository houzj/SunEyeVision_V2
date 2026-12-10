using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using SunEyeVision.Log;

namespace SunEyeVision.PlatformSDKCS;

/// <summary>
/// 资源占用采集与上报（原厂服务端插件 <c>PlugMonitorResource.dll</c> 的托管承接者）。
///
/// 原厂证据（<c>C:\Program Files\VisionMaster4.4.0\Applications\Server\PlugMonitorResource.dll</c>，
/// sha256 <c>711a00d34f28492815661cc40459b79c9008385fc343db4467520ff1bf0be375</c>）：
/// <list type="bullet">
/// <item><c>InitPluginInstance</c> 取到 <c>CMonitorResourceUsage</c> 单例后依次调
/// <c>LoadCfgParam</c>（配置）与 <c>StartMonitorThread</c>（起采集线程）。</item>
/// <item><c>LoadCfgParam</c>（<c>0x180022910</c>）：取服务端配置目录 → 打开
/// <c>ServerConfiguration.ini</c> → 读键 <c>ResourceMonitorInterval</c> → <c>atoi</c>，小于 1 按 1；
/// 取不到时记录 <c>Get config param[%s] from file fail, use default value.</c> 并置默认值 <b>5</b>。</item>
/// <item><c>StartMonitorThread</c>（<c>0x180021ec0</c>）：<c>_beginthreadex</c> 起线程，入口为 <c>DoMonitorRes</c>。</item>
/// <item><c>StopMonitorThead</c>（<c>0x180021fc0</c>）：置退出标志 <c>+0x10=1</c>，
/// <c>WaitForSingleObject</c> 等线程结束并关句柄。</item>
/// <item><c>DoMonitorRes</c>（<c>0x180022120</c>）：每轮先 20 次 <c>Sleep(0x32)</c>（共 1 秒，期间检查退出标志），
/// 再取内存 / CPU / 磁盘三项，累计到间隔秒数后调 <c>SendResourceUsage2PlugMgr</c>；
/// 报文由 <c>_snprintf(&amp;buf,0x7f,"%d-%d-%d-%d")</c> 拼成，四个实参在调用点
/// <c>0x180022649</c>/<c>0x180022645</c>/<c>0x180022641</c> 与 <c>r9d</c> 依次为
/// <c>0x7db</c>(=2011)、内存、CPU、磁盘，即载荷只有<b>三段</b>
/// （<c>2011-内存-CPU-磁盘</c>，第 4 段网络不存在）。</item>
/// </list>
///
/// 三项取数与口径（同文件逐个函数读出）：
/// <list type="bullet">
/// <item><c>GetOsMemoryUse</c>（<c>0x180025bc0</c>）：<c>GlobalMemoryStatusEx</c> 后返回
/// <c>dwMemoryLoad</c>，即内存使用<b>百分比</b>。</item>
/// <item><c>CalcCpuUsageRate</c>（内联于 <c>DoMonitorRes</c>）：<c>GetSystemTimes</c> 前后两帧求差，
/// <c>total = ΔUser + ΔKernel</c>；非 Win10 用 <c>(ΔUser - ΔIdle + ΔKernel) * 100 / total</c>，
/// Win10 及以上用 <c>offset - ΔIdle*100/total</c>（<c>offset</c> 按空闲率 60/75/90/95 分档取
/// 120/115/110/105/100）；结果大于 100 时记录 <c>CalcCpuUsageRate cpu [%u] &gt; 100</c> 并夹到 100。</item>
/// <item><c>DiskOnThisProcessFreeBytes</c>（<c>0x180025ca0</c>）：取模块所在目录 →
/// <c>GetDiskFreeSpaceExW</c> → 可用字节 <c>&gt;&gt; 0x14</c>，即<b>该盘可用 MB</b>。</item>
/// </list>
///
/// 本类是同一份能力的单进程承接者：仅由“服务端角色”的进程启动（模式 0 本地引擎 / 模式 1 自起服务端），
/// 模式 2（连远端服务端）由对端产生，本进程只负责接收推送。
/// </summary>
internal sealed class SevPlatformResourceMonitor : IDisposable
{
	/// <summary>原厂配置文件 <c>ServerConfiguration.ini</c>（<c>0x180002e40</c> 拼出的文件名）。</summary>
	private const string CONFIG_FILE_NAME = "ServerConfiguration.ini";

	/// <summary>原厂配置键（<c>LoadCfgParam</c> 的 <c>ResourceMonitorInterval</c>，长度 0x17）。</summary>
	private const string INTERVAL_KEY = "ResourceMonitorInterval";

	/// <summary>读不到配置时的默认间隔秒数（<c>LoadCfgParam</c> 失败分支的 <c>param_1+0x14 = 5</c>）。</summary>
	private const int DEFAULT_INTERVAL_SECONDS = 5;

	/// <summary>采样节拍（<c>Sleep(0x32)</c> 毫秒）。</summary>
	private const int SAMPLE_TICK_MILLISECONDS = 50;

	/// <summary>每秒采样次数（20 次 × 50ms = 1 秒）。</summary>
	private const int SAMPLE_TICKS_PER_SECOND = 20;

	private readonly Action<int, int, int> publish;

	private readonly int intervalSeconds;

	private readonly Thread worker;

	private volatile bool exitRequested;

	private SevPlatformResourceMonitor(Action<int, int, int> publish, int intervalSeconds)
	{
		this.publish = publish;
		this.intervalSeconds = intervalSeconds;
		worker = new Thread(Run)
		{
			IsBackground = true,
			Name = "SunEyeVision.ResourceMonitor"
		};
	}

	/// <summary>按原厂顺序读配置后起采集线程（<c>LoadCfgParam</c> → <c>StartMonitorThread</c>）。</summary>
	internal static SevPlatformResourceMonitor Start(Action<int, int, int> publish)
	{
		// 服务端进程用 ServerConfig.ResourceMonitorInterval 的校验值；其它进程维持原厂 ServerConfiguration.ini 读取。
		int interval = SevServerSettings.ResourceMonitorIntervalOverride ?? ReadIntervalSeconds();
		LogHelper.Info($"资源占用采集已启动，采样间隔 {interval} 秒（原配置键 {INTERVAL_KEY}）。");
		SevPlatformResourceMonitor monitor = new SevPlatformResourceMonitor(publish, interval);
		monitor.worker.Start();
		return monitor;
	}

	public void Dispose()
	{
		// 原厂 StopMonitorThead：置退出标志后等线程结束（线程每 50ms 检查一次）。
		exitRequested = true;
		if (!worker.Join(2000))
		{
			LogHelper.Error("资源占用采集线程未在 2 秒内退出。");
		}
	}

	/// <summary>
	/// 采集主循环，对应原厂 <c>DoMonitorRes</c>：每轮先睡 1 秒（分 20 次检查退出标志），
	/// 再取三项，累计到间隔秒数后上报一次。
	/// </summary>
	private void Run()
	{
		bool win10 = IsWindows10OrLater();
		ulong previousIdle = 0;
		ulong previousKernel = 0;
		ulong previousUser = 0;
		if (!GetSystemTimes(out previousIdle, out previousKernel, out previousUser))
		{
			// 原厂 GetCpuTimeFun start fail：记录后继续，首帧 CPU 按 0 处理。
			LogHelper.Error($"GetSystemTimes 取首帧失败，错误码 {Marshal.GetLastWin32Error()}。");
			previousIdle = 0;
			previousKernel = 0;
			previousUser = 0;
		}
		int sampledSeconds = 0;
		while (true)
		{
			for (int tick = 0; tick < SAMPLE_TICKS_PER_SECOND; tick++)
			{
				if (exitRequested)
				{
					LogHelper.Info("资源占用采集线程已退出。");
					return;
				}
				Thread.Sleep(SAMPLE_TICK_MILLISECONDS);
			}
			int memoryUsage = ReadMemoryUsagePercent();
			int cpuUsage = CalculateCpuUsageRate(win10, ref previousIdle, ref previousKernel, ref previousUser);
			int diskFreeMegabytes = ReadFreeDiskMegabytes();
			sampledSeconds++;
			if (sampledSeconds < intervalSeconds)
			{
				continue;
			}
			sampledSeconds = 0;
			publish(memoryUsage, cpuUsage, diskFreeMegabytes);
		}
	}

	/// <summary>
	/// 原厂 <c>SystemVersionMoreThanWin10</c>（<c>0x180022070</c>）：<c>major*100+minor &gt; 601</c>。
	/// 两套 CPU 公式就是按该判据选择的，因此必须保留同样的判定，不能统一成一种口径。
	/// </summary>
	private static bool IsWindows10OrLater()
	{
		Version version = Environment.OSVersion.Version;
		return version.Major * 100 + version.Minor > 601;
	}

	/// <summary>
	/// 原厂 <c>CalcCpuUsageRate</c>（内联于 <c>DoMonitorRes</c>，<c>0x1800224b1</c> 起）：
	/// 用前后两帧 <c>GetSystemTimes</c> 求差；非 Win10 用忙率公式，Win10 及以上用分档补偿公式。
	/// </summary>
	private static int CalculateCpuUsageRate(bool win10, ref ulong previousIdle, ref ulong previousKernel, ref ulong previousUser)
	{
		if (!GetSystemTimes(out ulong idle, out ulong kernel, out ulong user))
		{
			LogHelper.Error($"GetSystemTimes 采样失败，错误码 {Marshal.GetLastWin32Error()}。");
			return 0;
		}
		ulong userDelta = user - previousUser;
		ulong kernelDelta = kernel - previousKernel;
		ulong idleDelta = idle - previousIdle;
		previousIdle = idle;
		previousKernel = kernel;
		previousUser = user;
		ulong total = userDelta + kernelDelta;
		if (total == 0)
		{
			return 0;
		}
		long rate;
		if (!win10)
		{
			// 原厂写法 (ΔUser - ΔIdle) + ΔKernel：内核时间含空闲时间，减去空闲即忙时间。
			ulong busy = unchecked(userDelta - idleDelta) + kernelDelta;
			rate = (long)(busy * 100 / total);
		}
		else
		{
			ulong idlePercent = idleDelta * 100 / total;
			long offset = idlePercent > 95 ? 100
				: idlePercent > 90 ? 105
				: idlePercent > 75 ? 110
				: idlePercent > 60 ? 115
				: 120;
			rate = offset - (long)idlePercent;
		}
		// 原厂用无符号比较，负数同样落到“大于 100”分支，一并夹到 100。
		if (rate < 0 || rate > 100)
		{
			LogHelper.Error($"CPU 占用率算出 {rate}，超出 0-100，按原厂规则夹到 100。");
			rate = 100;
		}
		return (int)rate;
	}

	/// <summary>原厂 <c>GetOsMemoryUse</c>（<c>0x180025bc0</c>）：返回 <c>dwMemoryLoad</c> 百分比。</summary>
	private static int ReadMemoryUsagePercent()
	{
		MEMORYSTATUSEX status = new MEMORYSTATUSEX
		{
			dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX))
		};
		if (!GlobalMemoryStatusEx(ref status))
		{
			LogHelper.Error($"GlobalMemoryStatusEx 失败，错误码 {Marshal.GetLastWin32Error()}。");
			return 0;
		}
		return (int)status.dwMemoryLoad;
	}

	/// <summary>
	/// 原厂 <c>DiskOnThisProcessFreeBytes</c>（<c>0x180025ca0</c>）：取模块所在目录，
	/// <c>GetDiskFreeSpaceExW</c> 得到可用字节后 <c>&gt;&gt; 20</c> 转 MB。
	/// </summary>
	private static int ReadFreeDiskMegabytes()
	{
		string directory = AppContext.BaseDirectory;
		if (!GetDiskFreeSpaceExW(directory, out ulong freeBytesAvailable, out _, out _))
		{
			LogHelper.Error($"GetDiskFreeSpaceExW 取 {directory} 可用空间失败，错误码 {Marshal.GetLastWin32Error()}。");
			return 0;
		}
		return (int)(freeBytesAvailable >> 20);
	}

	/// <summary>
	/// 原厂 <c>LoadCfgParam</c>（<c>0x180022910</c>）：读 <c>ServerConfiguration.ini</c> 的
	/// <c>ResourceMonitorInterval</c>，<c>atoi</c> 后小于 1 按 1；读不到按默认 5。
	/// 文件为原厂同款格式：<c>#</c> 起始为注释，行为 <c>键 = 值</c>。
	/// </summary>
	private static int ReadIntervalSeconds()
	{
		string path = Path.Combine(AppContext.BaseDirectory, CONFIG_FILE_NAME);
		string text = null;
		try
		{
			if (File.Exists(path))
			{
				text = File.ReadAllText(path);
			}
		}
		catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
		{
			LogHelper.Error($"读取服务端配置文件 {path} 失败：{ex.Message}");
		}
		if (text == null)
		{
			LogHelper.Error($"未取到服务端配置文件 {path}，资源采集间隔按原厂默认值 {DEFAULT_INTERVAL_SECONDS} 秒。");
			return DEFAULT_INTERVAL_SECONDS;
		}
		foreach (string rawLine in text.Split('\n'))
		{
			string line = rawLine.Trim();
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}
			int separator = line.IndexOf('=');
			if (separator <= 0)
			{
				continue;
			}
			if (!string.Equals(line.Substring(0, separator).Trim(), INTERVAL_KEY, StringComparison.Ordinal))
			{
				continue;
			}
			string value = line.Substring(separator + 1).Trim();
			if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int seconds))
			{
				// 原厂读到的值走 atoi：非数字得 0，随后被 "< 1 按 1" 夹到 1（不是回落到默认 5）。
				LogHelper.Error($"配置项 {INTERVAL_KEY} 的值 \"{value}\" 不是整数，按原厂规则夹到 1 秒。");
				return 1;
			}
			return seconds < 1 ? 1 : seconds;
		}
		LogHelper.Error($"配置项 {INTERVAL_KEY} 缺失，资源采集间隔按原厂默认值 {DEFAULT_INTERVAL_SECONDS} 秒。");
		return DEFAULT_INTERVAL_SECONDS;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetSystemTimes(out ulong idleTime, out ulong kernelTime, out ulong userTime);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool GetDiskFreeSpaceExW(string directoryName, out ulong freeBytesAvailable, out ulong totalBytes, out ulong totalFreeBytes);

	[StructLayout(LayoutKind.Sequential)]
	private struct MEMORYSTATUSEX
	{
		internal uint dwLength;

		internal uint dwMemoryLoad;

		internal ulong ullTotalPhys;

		internal ulong ullAvailPhys;

		internal ulong ullTotalPageFile;

		internal ulong ullAvailPageFile;

		internal ulong ullTotalVirtual;

		internal ulong ullAvailVirtual;

		internal ulong ullAvailExtendedVirtual;
	}
}
