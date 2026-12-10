using System;
using System.Diagnostics;
using System.Threading;

namespace SunEyeVision.Server;

/// <summary>
/// 宿主 PID 存活监测。对齐原厂 vServerApp 的 CheckTargetPid
/// （E:\逆向证据库\analysis\decompiled\vServerApp.Audit\...\VisionMasterServerForm.cs:202-222）：
/// 宿主进程消失时触发信号，让 Server 走 IMVS_DestroyHandleWithServer 优雅关停，
/// 而不是像托盘那样直接 Environment.Exit(0)——服务端需先释放句柄与网关。
/// 标识均为本产品独有（进程名 SunEyeVision.*、端口 15556），不与原厂 VisionMasterServer 冲突。
/// </summary>
internal sealed class HostPidWatcher : IDisposable
{
	private readonly int _hostPid;
	private readonly DateTime _hostStartUtc;
	private readonly ManualResetEventSlim _hostLost = new ManualResetEventSlim(false);
	private readonly Thread _thread;

	/// <summary>宿主失联信号：WaitForShutdown 等待它，触发后走优雅关停。</summary>
	public WaitHandle HostLost => _hostLost.WaitHandle;

	public HostPidWatcher(int hostPid)
	{
		_hostPid = hostPid;
		try
		{
			_hostStartUtc = Process.GetProcessById(hostPid).StartTime.ToUniversalTime();
		}
		catch (Exception)
		{
			_hostStartUtc = DateTime.MinValue;
		}
		_thread = new Thread(Loop)
		{
			IsBackground = true,
			Name = "Server.HostPidWatcher"
		};
	}

	public void Start() => _thread.Start();

	private void Loop()
	{
		while (!_hostLost.IsSet)
		{
			if (!IsHostAlive())
			{
				_hostLost.Set();
				return;
			}
			_hostLost.Wait(500);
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
			return false;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
	}

	public void Dispose()
	{
		_hostLost.Set();
		if (_thread.IsAlive)
		{
			_thread.Join(1000);
		}
		_hostLost.Dispose();
	}
}
