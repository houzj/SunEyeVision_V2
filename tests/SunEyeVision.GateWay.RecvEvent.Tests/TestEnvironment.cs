using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using SunEyeVision.GateWay.Server;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>测试进程级隔离：本机写服务的端口文件写到临时目录，避免与真实运行的主程序互相干扰。</summary>
internal static class TestEnvironment
{
	[ModuleInitializer]
	internal static void Initialize()
	{
		string directory = Path.Combine(Path.GetTempPath(), "SevGatewayWriteTests");
		Directory.CreateDirectory(directory);
		string path = Path.Combine(directory, "gateway-write-" + Environment.ProcessId + ".json");
		Environment.SetEnvironmentVariable(SevGatewayWriteService.FilePathEnvironmentVariable, path);
	}
}
