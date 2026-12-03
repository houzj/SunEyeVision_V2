using System;
using System.IO;
using System.ServiceProcess;

namespace SunEyeVision.LogService;

/// <summary>
/// 日志服务本体。形态对齐原厂 <c>MVDLogServer</c>（Windows 服务 + UDP 接收），
/// 服务名取 <see cref="LogConfig.ServiceName"/>，与原厂 <c>MVDLogServer</c> 区分。
/// </summary>
internal sealed class LogService : ServiceBase
{
	private LogRuntime _runtime;

	public LogService()
	{
		ServiceName = LogConfig.ServiceName;
		CanStop = true;
		CanShutdown = true;
		AutoLog = true;
	}

	protected override void OnStart(string[] args)
	{
		_runtime = LogRuntime.Start(LogRuntime.DefaultConfigPath);
	}

	protected override void OnStop()
	{
		_runtime?.Dispose();
		_runtime = null;
	}

	protected override void OnShutdown()
	{
		OnStop();
		base.OnShutdown();
	}
}

/// <summary>服务与控制台共用的启动逻辑。</summary>
internal sealed class LogRuntime : IDisposable
{
	private RotatingLogWriter _writer;

	private SyslogReceiver _receiver;

	public static string DefaultConfigPath =>
		Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LogConfig.ini");

	public static LogRuntime Start(string configPath)
	{
		LogConfig config = LogConfig.Load(configPath);
		LogRuntime runtime = new LogRuntime
		{
			_writer = new RotatingLogWriter(config.LogPath, config.FileSizeMb)
		};
		runtime._receiver = new SyslogReceiver(config.ListenPort, config.LogLevel, runtime._writer);
		runtime._receiver.Start();
		return runtime;
	}

	public void Dispose()
	{
		_receiver?.Dispose();
		_receiver = null;
		_writer?.Dispose();
		_writer = null;
	}
}
