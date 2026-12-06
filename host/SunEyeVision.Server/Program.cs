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
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.Log;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.Server;

internal static class Program
{
	private static int Main(string[] args)
	{
		LogHelper.Info("[Server] 服务端进程启动");
		try
		{
			ServerConfig config = ServerConfig.Load();
			LogHelper.Info(
				$"[Server] 配置：ServiceName={config.ServiceName} ClientRepAddress={config.ClientRepAddress}"
				+ $" 端口池=[{config.PortPoolMin},{config.PortPoolMax}]"
				+ $" 流程上限={config.ManageProcedureMaxCount} 内存阈值={config.MemoryUseThreshold}%"
				+ $" 公共库={config.PublicFilePath}");

			(int ipInteger, ushort port) = config.ParseListenAddress();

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

			WaitForShutdown();

			int destroyCode = ServerSDKAPI.IMVS_DestroyHandleWithServer(serverHandle);
			LogHelper.Info($"[Server] 服务端对象已回收：IMVS_DestroyHandleWithServer -> 0x{destroyCode:X8}，进程退出");
			return 0;
		}
		catch (Exception ex)
		{
			LogHelper.Error($"[Server] 启动失败：{ex}");
			return 2;
		}
	}

	/// <summary>长驻：Ctrl+C（CancelKeyPress）或控制台输入 exit 优雅关停。
	/// 服务进程不自带超时退出（与往返测试台不同——那是验证用例，等客户端标记即退）。</summary>
	private static void WaitForShutdown()
	{
		using ManualResetEvent shutdown = new ManualResetEvent(false);
		Console.CancelKeyPress += (sender, e) =>
		{
			e.Cancel = true;
			shutdown.Set();
		};
		LogHelper.Info("[Server] 服务运行中：Ctrl+C 或输入 exit 关停");
		Task.Factory.StartNew(() =>
		{
			while (true)
			{
				string line = Console.ReadLine();
				if (line != null && line.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
				{
					shutdown.Set();
					break;
				}
			}
		}, TaskCreationOptions.LongRunning);
		shutdown.WaitOne();
	}
}
