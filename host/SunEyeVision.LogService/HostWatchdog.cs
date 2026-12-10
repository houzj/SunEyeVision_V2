using System;
using System.Diagnostics;
using System.Threading;

namespace SunEyeVision.LogService;

/// <summary>
/// 宿主 PID 保活看门狗。对齐原厂 vServerApp 的 CheckTargetPid
/// （E:\逆向证据库\analysis\decompiled\vServerApp.Audit\ServerBackgroundApp\VisionMasterServerForm.cs:202-222）：
/// 宿主进程存活则继续运行，宿主消失则本进程自退，避免闪退后伴随进程泄露。
/// </summary>
internal sealed class HostWatchdog : IDisposable
{
	private readonly int _hostPid;
	private readonly DateTime _hostStartUtc;
	private readonly Thread _thread;
	private readonly ManualResetEventSlim _stop = new ManualResetEventSlim(false);

	public HostWatchdog(int hostPid)
	{
		_hostPid = hostPid;
		// 记录宿主启动时间，防止 PID 被回收复用后误判为"宿主仍活着"。
		try
		{
			_hostStartUtc = Process.GetProcessById(hostPid).StartTime.ToUniversalTime();
		}
		catch (Exception)
		{
			// 宿主已不存在：构造即视为宿主失效，Run 循环会立刻自退。
			_hostStartUtc = DateTime.MinValue;
		}
		_thread = new Thread(Loop)
		{
			IsBackground = true,
			Name = "LogService.HostWatchdog"
		};
	}

	public void Start() => _thread.Start();

	private void Loop()
	{
		while (!_stop.IsSet)
		{
			if (!IsHostAlive())
			{
				// 原厂语义：宿主全部失效 → 伴随进程自退（Environment.Exit(0)）。
				Environment.Exit(0);
				return;
			}
			_stop.Wait(500);
		}
	}

	private bool IsHostAlive()
	{
		if (_hostPid <= 0 || _hostStartUtc == DateTime.MinValue)
		{
			return false;
		}
		try
		{
			using Process host = Process.GetProcessById(_hostPid);
			return host.StartTime.ToUniversalTime() == _hostStartUtc;
		}
		catch (ArgumentException)
		{
			return false; // PID 不存在
		}
		catch (InvalidOperationException)
		{
			return false; // 进程已退出
		}
	}

	public void Dispose()
	{
		_stop.Set();
		if (_thread.IsAlive)
		{
			_thread.Join(1000);
		}
		_stop.Dispose();
	}
}
