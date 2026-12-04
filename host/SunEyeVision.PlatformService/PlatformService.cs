using System;
using System.IO;
using System.ServiceProcess;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.PlatformProtocol;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 平台主服务。形态对齐原厂 <c>VisionMasterServer</c>（Windows 服务 + 引擎宿主），
/// 服务名取 <see cref="ServiceConfig.ServiceName"/>，与原厂区分。
/// 引擎命令处理器在 <see cref="EngineCommands"/> 中逐步接入。
/// </summary>
internal sealed class PlatformService : ServiceBase
{
	private PlatformServer _server;

	public PlatformService()
	{
		ServiceName = ServiceConfig.DefaultServiceName;
		CanStop = true;
		CanShutdown = true;
		AutoLog = true;
	}

	protected override void OnStart(string[] args)
	{
		_server = PlatformRuntime.Start(PlatformRuntime.DefaultConfigPath);
	}

	protected override void OnStop()
	{
		_server?.Dispose();
		_server = null;
	}

	protected override void OnShutdown()
	{
		OnStop();
		base.OnShutdown();
	}
}

/// <summary>服务与控制台共用的启动逻辑。</summary>
internal static class PlatformRuntime
{
	public static string DefaultConfigPath =>
		Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ServiceConfig.ini");

	public static PlatformServer Start(string configPath)
	{
		ServiceConfig config = ServiceConfig.Load(configPath);
		PlatformServer server = new PlatformServer(config);
		// 服务端就是引擎宿主：注册对象图后端（客户端不注册，原厂同构）。
		SevPlatformHostBackend.Current = new SevCorePlatformBackend();
		EngineCommands.Register(server);
		// 结果主动上报：引擎产生结果 → 广播给所有已连接客户端（原厂服务端向上推送结果那一跳）。
		SevResultPush.Handler = (moduleId, executeCount, record) =>
			server.Broadcast(new PlatformResponse
			{
				Response = "ReportModuleResult",
				CommandId = 0,
				Body = System.Text.Json.JsonSerializer.SerializeToElement(
					EngineCommands.BuildPushBody(moduleId, executeCount, record))
			});
		server.Start();
		return server;
	}
}
