using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using SunEyeVision.Core;
using SunEyeVision.GateWay.Server;
using Xunit;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// T135：双进程读设备桥。覆盖键解析、协议往返（fake 服务端与真实本机服务）、
/// 通道缺失/网关拒绝的失败语义。
///
/// 键格式证据：原厂内核 <c>ReadData-%d#%d</c>（<c>ReadDatasModule.dll</c> 字符串表
/// <c>ReadData-%d#</c>/<c>ReadData-%d</c>，ReadDatasModule.cs:18）；平台取数入口
/// <c>GetBinaryDataForDataqueue(ID, nDataSize, "ReadData-设备#地址")</c>。
/// </summary>
public class SevCommReadBridgeTests
{
	private const int InvalidParam = unchecked((int)0xE0000001);

	[Fact]
	public void IsCommReadKey_RecognizesOnlyReadDataPrefix()
	{
		Assert.True(SevCommReadBridge.IsCommReadKey("ReadData-5#-1"));
		Assert.True(SevCommReadBridge.IsCommReadKey("ReadData-5"));
		// 前缀识别与写桥同口径；键是否成形由服务端 TryParseReadKey 判定。
		Assert.True(SevCommReadBridge.IsCommReadKey("ReadData-"));
		Assert.False(SevCommReadBridge.IsCommReadKey("WriteBytes-5#-1"));
		Assert.False(SevCommReadBridge.IsCommReadKey("DataQueue-1"));
		Assert.False(SevCommReadBridge.IsCommReadKey(null));
	}

	[Fact]
	public void TryParseReadKey_ParsesDeviceAndAddress()
	{
		Assert.True(SevGatewayWriteService.TryParseReadKey("ReadData-5#-1", out uint device, out int address));
		Assert.Equal(5u, device);
		Assert.Equal(-1, address);

		Assert.True(SevGatewayWriteService.TryParseReadKey("ReadData-7", out device, out address));
		Assert.Equal(7u, device);
		Assert.Equal(-1, address);

		Assert.True(SevGatewayWriteService.TryParseReadKey("ReadData-5#3", out device, out address));
		Assert.Equal(5u, device);
		Assert.Equal(3, address);

		Assert.False(SevGatewayWriteService.TryParseReadKey("ReadData-", out _, out _));
		Assert.False(SevGatewayWriteService.TryParseReadKey("ReadData-abc#1", out _, out _));
		Assert.False(SevGatewayWriteService.TryParseReadKey("ReadData-5#abc", out _, out _));
		Assert.False(SevGatewayWriteService.TryParseReadKey("ReadData-5#1#2", out _, out _));
		Assert.False(SevGatewayWriteService.TryParseReadKey("WriteBytes-5#-1", out _, out _));
	}

	[Fact]
	public void TryRead_NoEndpointFile_ReturnsFalse()
	{
		string path = NewTempFile();
		using (new EnvironmentScope(path))
		{
			Assert.False(SevCommReadBridge.TryRead("ReadData-5#-1", out byte[] data, out _));
			Assert.Null(data);
		}
	}

	[Fact]
	public void TryRead_FakeServer_ReturnsGatewayBytes()
	{
		string path = NewTempFile();
		using FakeGatewayServer server = new FakeGatewayServer("{\"Code\":0,\"Data\":\"AQID\"}");
		WriteEndpointFile(path, server.Port, "token-1");
		using (new EnvironmentScope(path))
		{
			bool channel = SevCommReadBridge.TryRead("ReadData-5#-1", out byte[] data, out int code);

			Assert.True(channel);
			Assert.Equal(0, code);
			Assert.Equal(new byte[] { 1, 2, 3 }, data);
			Assert.True(server.WaitRequest(out string request));
			using JsonDocument document = JsonDocument.Parse(request);
			Assert.Equal("Read", document.RootElement.GetProperty("Op").GetString());
			Assert.Equal("ReadData-5#-1", document.RootElement.GetProperty("Key").GetString());
			Assert.Equal(1024, document.RootElement.GetProperty("Size").GetInt32());
			Assert.Equal("token-1", document.RootElement.GetProperty("Token").GetString());
		}
	}

	[Fact]
	public void TryRead_FakeServer_GatewayRejected_TransfersCode()
	{
		string path = NewTempFile();
		using FakeGatewayServer server = new FakeGatewayServer("{\"Code\":-536870911}");
		WriteEndpointFile(path, server.Port, "token-1");
		using (new EnvironmentScope(path))
		{
			bool channel = SevCommReadBridge.TryRead("ReadData-999#-1", out byte[] data, out int code);

			Assert.True(channel);
			Assert.Equal(InvalidParam, code);
			Assert.Null(data);
		}
	}

	[Fact]
	public void TryRead_FakeServer_CodeWithoutData_ReturnsFalse()
	{
		string path = NewTempFile();
		using FakeGatewayServer server = new FakeGatewayServer("{\"Code\":0}");
		WriteEndpointFile(path, server.Port, "token-1");
		using (new EnvironmentScope(path))
		{
			Assert.False(SevCommReadBridge.TryRead("ReadData-5#-1", out byte[] data, out _));
			Assert.Null(data);
		}
	}

	[Fact]
	public void TryRead_FakeServer_NoResponse_ReturnsFalse()
	{
		string path = NewTempFile();
		using FakeGatewayServer server = new FakeGatewayServer(null);
		WriteEndpointFile(path, server.Port, "token-1");
		using (new EnvironmentScope(path))
		{
			Assert.False(SevCommReadBridge.TryRead("ReadData-5#-1", out byte[] data, out _));
			Assert.Null(data);
		}
	}

	[Fact]
	public void RealService_ReadUnknownModule_RejectedAndNoFakeData()
	{
		string path = NewTempFile();
		using (new EnvironmentScope(path))
		{
			SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
			runtime.DeInit();
			runtime.Init(false, "127.0.0.1", 0);
			try
			{
				(string port, string token) = ReadEndpointFile(path);

				// 客户端桥：通道可用，网关拒绝（模块不存在），必须透传非 0 且无数据。
				bool channel = SevCommReadBridge.TryRead("ReadData-999999#-1", out byte[] data, out int code);
				Assert.True(channel);
				Assert.Equal(InvalidParam, code);
				Assert.Null(data);

				// 服务端：错误令牌/非法键一律拒绝，不应答成功。
				Assert.Equal(InvalidParam, SendReadRequest(port, "wrong-token", "ReadData-999999#-1", 1024));
				Assert.Equal(InvalidParam, SendReadRequest(port, token, "ReadData-abc", 1024));
			}
			finally
			{
				runtime.DeInit();
			}
		}
	}

	// ---------- 辅助 ----------

	private static string NewTempFile()
	{
		return Path.Combine(Path.GetTempPath(), "sev-read-bridge-" + Guid.NewGuid().ToString("N") + ".json");
	}

	private static void WriteEndpointFile(string path, int port, string token)
	{
		File.WriteAllText(path,
			JsonSerializer.Serialize(new { Port = port, Token = token, ProcessId = Environment.ProcessId }),
			new UTF8Encoding(false));
	}

	private static (string Port, string Token) ReadEndpointFile(string path)
	{
		using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
		return (
			document.RootElement.GetProperty("Port").GetInt32().ToString(),
			document.RootElement.GetProperty("Token").GetString());
	}

	private static int SendReadRequest(string port, string token, string key, int size)
	{
		using TcpClient client = new TcpClient("127.0.0.1", int.Parse(port));
		using NetworkStream stream = client.GetStream();
		using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, leaveOpen: true)
		{
			AutoFlush = true
		};
		using StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 1024, leaveOpen: true);
		writer.WriteLine(JsonSerializer.Serialize(new { Token = token, Op = "Read", Key = key, Size = size }));
		string response = reader.ReadLine();
		Assert.False(string.IsNullOrEmpty(response), "本机读服务未应答");
		using JsonDocument document = JsonDocument.Parse(response);
		return document.RootElement.GetProperty("Code").GetInt32();
	}

	/// <summary>覆盖端口文件环境变量，退出时恢复并删除临时文件。</summary>
	private sealed class EnvironmentScope : IDisposable
	{
		private readonly string _path;

		private readonly string _previous;

		internal EnvironmentScope(string path)
		{
			_path = path;
			_previous = Environment.GetEnvironmentVariable(SevCommReadBridge.FilePathEnvironmentVariable);
			Environment.SetEnvironmentVariable(SevCommReadBridge.FilePathEnvironmentVariable, path);
		}

		public void Dispose()
		{
			Environment.SetEnvironmentVariable(SevCommReadBridge.FilePathEnvironmentVariable, _previous);
			try
			{
				if (File.Exists(_path))
				{
					File.Delete(_path);
				}
			}
			catch (IOException)
			{
				// 临时文件清理失败不影响断言。
			}
		}
	}

	/// <summary>进程内 fake 网关：接受一条请求，按预置内容应答（null=不应答直接断开）。</summary>
	private sealed class FakeGatewayServer : IDisposable
	{
		private readonly TcpListener _listener;

		private readonly Task _task;

		private string _request;

		internal FakeGatewayServer(string responseJson)
		{
			_listener = new TcpListener(IPAddress.Loopback, 0);
			_listener.Start();
			Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
			_task = Task.Run(() =>
			{
				try
				{
					using TcpClient client = _listener.AcceptTcpClient();
					using NetworkStream stream = client.GetStream();
					using StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 1024, leaveOpen: true);
					_request = reader.ReadLine();
					if (responseJson == null)
					{
						return;
					}
					byte[] response = Encoding.UTF8.GetBytes(responseJson + "\n");
					stream.Write(response, 0, response.Length);
					stream.Flush();
				}
				catch (SocketException)
				{
					// 监听已停止（用例提前结束）：由断言体现，不抛后台异常。
				}
				catch (ObjectDisposedException)
				{
					// 同上。
				}
			});
		}

		internal int Port { get; }

		internal bool WaitRequest(out string request)
		{
			try
			{
				_task.Wait(TimeSpan.FromSeconds(5));
			}
			catch (AggregateException)
			{
				// 断开/超时路径由调用方断言，不在此抛。
			}
			request = _request;
			return !string.IsNullOrEmpty(request);
		}

		public void Dispose()
		{
			try
			{
				_listener.Stop();
			}
			catch (SocketException)
			{
				// 已停止。
			}
		}
	}
}
