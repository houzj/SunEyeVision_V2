using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// 本机回环写服务（方案 3）：端口文件、令牌校验、键解析、错误码不假成功。
/// 证据：键格式 <c>WriteXxx-%d#%d</c>（iMVS-6000PlatformSDK.dll 的 CClientManager::PF_SetBinaryData），
/// 验收文档第 50/51 节。
/// </summary>
public class SevGatewayWriteServiceTests
{
	[Fact]
	public void ParseCommKey_WithAddress()
	{
		Assert.True(SevGatewayWriteService.TryParseCommKey("WriteString-5#-1", out string op, out uint dev, out int addr));
		Assert.Equal("WriteString", op);
		Assert.Equal(5u, dev);
		Assert.Equal(-1, addr);

		Assert.True(SevGatewayWriteService.TryParseCommKey("WriteBytes-7#3", out op, out dev, out addr));
		Assert.Equal("WriteBytes", op);
		Assert.Equal(7u, dev);
		Assert.Equal(3, addr);
	}

	[Fact]
	public void ParseCommKey_DeviceLevelDefaultsToMinusOne()
	{
		Assert.True(SevGatewayWriteService.TryParseCommKey("WriteInt-9", out string op, out uint dev, out int addr));
		Assert.Equal("WriteInt", op);
		Assert.Equal(9u, dev);
		Assert.Equal(-1, addr);
	}

	[Fact]
	public void ParseCommKey_RejectsUnknownOrMalformed()
	{
		Assert.False(SevGatewayWriteService.TryParseCommKey("ReadString-1#2", out _, out _, out _));
		Assert.False(SevGatewayWriteService.TryParseCommKey("WriteString-abc#1", out _, out _, out _));
		Assert.False(SevGatewayWriteService.TryParseCommKey("WriteString-1#2#3", out _, out _, out _));
		Assert.False(SevGatewayWriteService.TryParseCommKey("", out _, out _, out _));
	}

	[Fact]
	public void FormatNumbers_UseSemicolonSeparator()
	{
		byte[] ints = new byte[8];
		Array.Copy(BitConverter.GetBytes(1), 0, ints, 0, 4);
		Array.Copy(BitConverter.GetBytes(2), 0, ints, 4, 4);
		Assert.Equal("1;2", SevGatewayWriteService.FormatInts(ints));

		byte[] floats = new byte[8];
		Array.Copy(BitConverter.GetBytes(1.5f), 0, floats, 0, 4);
		Array.Copy(BitConverter.GetBytes(2.5f), 0, floats, 4, 4);
		Assert.Equal("1.5;2.5", SevGatewayWriteService.FormatFloats(floats));
	}

	[Fact]
	public void WriteService_ValidToken_ReturnsGatewayCode()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		try
		{
			Assert.True(SevGatewayWriteService.IsRunning);
			(string port, string token) = ReadServiceFile();

			// 模块不存在：网关返回 InvalidParam（非 0），不能假成功。
			int code = SendWriteRequest(port, token, "WriteString-999#-1", Encoding.UTF8.GetBytes("hi"));
			Assert.NotEqual(0, code);
		}
		finally
		{
			runtime.DeInit();
		}
		Assert.False(SevGatewayWriteService.IsRunning);
	}

	[Fact]
	public void WriteService_WrongToken_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		try
		{
			(string port, _) = ReadServiceFile();
			int code = SendWriteRequest(port, "wrong-token", "WriteString-1#-1", new byte[] { 0x41 });
			Assert.NotEqual(0, code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void WriteService_InvalidKey_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		try
		{
			(string port, string token) = ReadServiceFile();
			int code = SendWriteRequest(port, token, "Unknown-1#2", new byte[] { 0x41 });
			Assert.NotEqual(0, code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	private static (string Port, string Token) ReadServiceFile()
	{
		string path = SevGatewayWriteService.FilePath;
		Assert.False(string.IsNullOrEmpty(path), "写服务未生成端口文件");
		using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
		return (
			document.RootElement.GetProperty("Port").GetInt32().ToString(),
			document.RootElement.GetProperty("Token").GetString());
	}

	private static int SendWriteRequest(string port, string token, string key, byte[] value)
	{
		using TcpClient client = new TcpClient("127.0.0.1", int.Parse(port));
		using NetworkStream stream = client.GetStream();
		using StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, leaveOpen: true)
		{
			AutoFlush = true
		};
		using StreamReader reader = new StreamReader(stream, Encoding.UTF8, false, 1024, leaveOpen: true);
		writer.WriteLine(JsonSerializer.Serialize(new
		{
			Token = token,
			Key = key,
			Value = Convert.ToBase64String(value)
		}));
		string response = reader.ReadLine();
		Assert.False(string.IsNullOrEmpty(response), "写服务未应答");
		using JsonDocument document = JsonDocument.Parse(response);
		return document.RootElement.GetProperty("Code").GetInt32();
	}
}
