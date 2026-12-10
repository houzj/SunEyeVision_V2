// 版权所有（C）SunEyeVision。保留所有权利。
// 平台服务端进程入口（原厂 VisionMasterServer Windows 服务 / PlatformManager.dll 的等价物，T11a）。
// 原厂装配证据：
//   - Applications/Server/ServerConfiguration.ini（监听 tcp://127.0.0.1:5556、端口池 10000 起、流程上限 64）
//   - vServerApp.decompiled.cs:360-440（服务状态监视：服务名、看门狗、崩溃 dump——托盘不含引擎）
//   - 往返测试台 tests/SunEyeVision.PlatformRoundtripHarness/Program.cs:50-104（模式 1 引擎装配原型，21+ 命令已验证）
// 装配链（与测试台 server 角色一致）：
//   1. 触发 CSevObjectBase 静态构造（引擎侧后端就绪）；
//   2. IMVS_CreateHandle(nHandleType=1) 起 SevPlatformServer 监听（对外协议与原厂一致）；
//   3. 长驻等待关停信号（Console Ctrl+C / "exit"），退出走 IMVS_DestroyHandleWithServer
//      回收服务端对象（NativeMethods.cs:44 注释：先校验句柄再回收服务端对象）。
// 端口与原厂区分：默认 15556/端口池 15000 起（SunEyeVisionServer.ini 配置），同机与原厂共存。

using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.GateWay.Server;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Server;

internal static class Program
{
	private static int Main(string[] args)
	{
		// .NET 10 默认不含 GB2312 等 CodePages 编码；脚本工具可能经本进程使用 GB2312，先注册提供程序。
		System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
		LogHelper.Info("[Server] 服务端进程启动");
		try
		{
			ServerConfig config = ServerConfig.Load();
			// 把校验后的 ini 值交给实际使用者（资源采集线程在引擎侧，跨进程时由 SevServerSettings 自读 ini）。
			SevServerSettings.ResourceMonitorIntervalOverride = config.ResourceMonitorInterval;
			LogHelper.Info(
				$"[Server] 配置：ServiceName={config.ServiceName} ClientRepAddress={config.ClientRepAddress}"
				+ $" 端口池=[{config.PortPoolMin},{config.PortPoolMax}]"
				+ $" 流程上限={config.ManageProcedureMaxCount} 内存阈值={config.MemoryUseThreshold}%"
				+ $" 公共库={config.PublicFilePath} 资源间隔={config.ResourceMonitorInterval}s"
				+ $" 心跳开关={config.EnableHeartWithProxy} MQType={config.MQType}"
				+ $" 连续执行间隔={config.ProcessContinueExecuteInterval}ms"
				+ $" 方案超时=[{config.SolutionTimeoutMin},{config.SolutionTimeoutMax}]s");

			(int ipInteger, ushort port) = config.ParseListenAddress();

			// 通信网关引擎随模块 11000 在平台服务端进程内（原厂无独立网关进程，验收文档第 105 节）：
			// 引擎在此初始化，cmd 端口从模块代理端口池分配并公布到模块 11000 参数 GetProxyInitPort。
			// 必须早于监听启动与方案装载：首个客户端查询/首个脚本执行前引擎就绪。
			int gatewayCmdPort = ResolveGatewayCmdPort(config);
			int gatewayCode = SevGatewayEngine.Initialize("127.0.0.1", gatewayCmdPort);
			if (gatewayCode != 0)
			{
				LogHelper.Error($"[Server] 通信网关引擎初始化失败：0x{gatewayCode:X8}");
			}
			else if (gatewayCmdPort <= 0)
			{
				LogHelper.Error($"[Server] 端口池 [{config.PortPoolMin},{config.PortPoolMax}] 无可用端口，"
					+ "通信网关 cmd 端口未分配（模块 11000 参数 GetProxyInitPort 不可用）。");
			}
			else
			{
				LogHelper.Info($"[Server] 通信网关引擎已初始化：cmd 端口 {gatewayCmdPort}"
					+ $"（模块 11000 参数 {SevGatewayEngine.ProxyInitPortParameterName}）");
			}

			// 触发引擎侧静态构造（引擎后端就绪；与往返测试台 server 角色同链）。
			RuntimeHelpers.RunClassConstructor(typeof(CSevObjectBase).TypeHandle);

			ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO info = new ImvsSdkDefine.IMVS_PLATFORM_BASIC_INFO
			{
				nServerType = 0u,
				nHandleType = 1u,
				nPort = port,
				nIp = (uint)ipInteger,
				nReserved = new uint[16]
			};
			IntPtr serverHandle = IntPtr.Zero;
			int startCode = ServerSDKAPI.IMVS_CreateHandle(ref serverHandle, ref info);
			if (startCode != 0)
			{
				LogHelper.Error($"[Server] 监听启动失败：IMVS_CreateHandle -> 0x{startCode:X8}（端口 {port}）");
				return 2;
			}
			LogHelper.Info($"[Server] 监听已启动：{config.ClientRepAddress}（句柄 {serverHandle}）");

			// 宿主 PID 保活：主程序拉起时传 --host-pid，宿主消失则优雅关停（不直接 Exit）。
			// 无该参数时退化为旧行为（永久驻留），兼容手工启动 / 服务壳接入。
			// EnableHeartWithProxy=0 时关闭服务与宿主（代理侧）的心跳保活；1 时按 --host-pid 建立。
			using HostPidWatcher watcher = config.EnableHeartWithProxy == 1 ? CreateHostWatcher(args) : null;
			watcher?.Start();
			WaitForShutdown(watcher);

			int destroyCode = ServerSDKAPI.IMVS_DestroyHandleWithServer(serverHandle);
			SevGatewayEngine.Shutdown();
			LogHelper.Info($"[Server] 服务端对象已回收：IMVS_DestroyHandleWithServer -> 0x{destroyCode:X8}，进程退出");
			return 0;
		}
		catch (Exception ex)
		{
			LogHelper.Error($"[Server] 启动失败：{ex}");
			return 2;
		}
	}

	/// <summary>解析 --host-pid &lt;pid&gt;：有则建宿主看门狗，无则返回 null（旧行为）。</summary>
	private static HostPidWatcher CreateHostWatcher(string[] args)
	{
		for (int i = 0; i + 1 < args.Length; i++)
		{
			if (args[i].Equals("--host-pid", StringComparison.OrdinalIgnoreCase)
				&& int.TryParse(args[i + 1], out int pid) && pid > 0)
			{
				LogHelper.Info($"[Server] 宿主 PID 保活已启用：{pid}（宿主消失则优雅关停）");
				return new HostPidWatcher(pid);
			}
		}
		return null;
	}

	/// <summary>
	/// 后台进程无控制台（WinExe）：有宿主看门狗时等待失联信号后返回（调用方走优雅关停）；
	/// 无看门狗时长驻，等待进程被外部结束（任务管理器 / 服务壳 Stop，旧行为）。
	/// </summary>
	private static void WaitForShutdown(HostPidWatcher watcher)
	{
		if (watcher == null)
		{
			LogHelper.Info("[Server] 服务运行中：结束进程即退出（无宿主 PID，兼容手工/服务壳形态）");
			Thread.Sleep(Timeout.Infinite);
			return;
		}
		LogHelper.Info("[Server] 服务运行中：宿主失联将触发优雅关停（IMVS_DestroyHandleWithServer）");
		watcher.HostLost.WaitOne();
		LogHelper.Info("[Server] 宿主已失联，开始优雅关停");
	}

	/// <summary>
	/// 选通信网关 cmd 端口：原厂该端口由模块代理从端口池分配（ModuleProxy MinPort:10000，
	/// 网关 cmd 监听 127.0.0.1:10000，验收文档第 105 节），本产品取服务端 ini 端口池内首个可用端口。
	/// 池内无可用端口返回 0（由调用方报错，不编造端口）。
	/// </summary>
	private static int ResolveGatewayCmdPort(ServerConfig config)
	{
		for (int candidate = config.PortPoolMin; candidate <= config.PortPoolMax; candidate++)
		{
			if (IsLoopbackPortFree(candidate))
			{
				return candidate;
			}
		}
		return 0;
	}

	/// <summary>端口是否可绑定（仅探测端口占用，不保留监听：监听由阶段二的网关 cmd 服务建立）。</summary>
	private static bool IsLoopbackPortFree(int port)
	{
		TcpListener probe = null;
		try
		{
			probe = new TcpListener(IPAddress.Loopback, port);
			probe.Start();
			return true;
		}
		catch (SocketException)
		{
			return false;
		}
		finally
		{
			try
			{
				probe?.Stop();
			}
			catch (SocketException)
			{
				// 探测监听释放失败不影响结论：端口已被本次探测占用过，后续由阶段二真实监听接管。
			}
		}
	}
}
