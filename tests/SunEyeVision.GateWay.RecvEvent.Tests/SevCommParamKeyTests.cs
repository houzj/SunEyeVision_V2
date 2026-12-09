using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SunEyeVision.GateWay.Server;
using Xunit;
using Def = SunEyeVision.GateWay.Server.GatewaySdkDefine;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// 模块 11000 通信参数键的**进程内**消费：键判定与解析、端口公布、错误码透传、
/// 非法键/未知模块/未连接设备的拒绝语义。
///
/// 原厂口径（验收文档第 105 节）：网关不是独立进程，引擎随模块 11000 在平台服务端进程内；
/// 平台内核 <c>CClientManager::PF_SetBinaryData</c> 把 <c>WriteXxx-%d#%d</c> 原样作为模块 11000
/// 的二进制参数名下发，模块内直接调 <c>GP_WriteString/GP_WriteBytes/GP_ReadData</c>。
/// 因此这里不使用任何回环服务/令牌/端口文件，全部走 <see cref="SevGatewayRuntime"/> 的同进程入口。
/// </summary>
public class SevCommParamKeyTests
{
	private const int InvalidParam = SevGatewayRuntime.InvalidParam;

	// ---------- 键判定 ----------

	[Fact]
	public void IsCommWriteKey_RecognizesFourTypes()
	{
		Assert.True(SevGatewayEngine.IsCommWriteKey("WriteString-1#-1"));
		Assert.True(SevGatewayEngine.IsCommWriteKey("WriteInt-1#2"));
		Assert.True(SevGatewayEngine.IsCommWriteKey("WriteFloat-1#2"));
		Assert.True(SevGatewayEngine.IsCommWriteKey("WriteBytes-1#2"));
		Assert.False(SevGatewayEngine.IsCommWriteKey("ReadData-1#2"));
		Assert.False(SevGatewayEngine.IsCommWriteKey("VarCount"));
		Assert.False(SevGatewayEngine.IsCommWriteKey(null));
	}

	[Fact]
	public void IsCommReadKey_RecognizesOnlyReadDataPrefix()
	{
		Assert.True(SevGatewayEngine.IsCommReadKey("ReadData-5#-1"));
		Assert.True(SevGatewayEngine.IsCommReadKey("ReadData-5"));
		// 前缀识别与写键同口径；键是否成形由解析函数判定。
		Assert.True(SevGatewayEngine.IsCommReadKey("ReadData-"));
		Assert.False(SevGatewayEngine.IsCommReadKey("WriteBytes-5#-1"));
		Assert.False(SevGatewayEngine.IsCommReadKey("DataQueue-1"));
		Assert.False(SevGatewayEngine.IsCommReadKey(null));
	}

	// ---------- 键解析 ----------

	[Fact]
	public void TryParseWriteKey_ParsesTypeDeviceAndAddress()
	{
		Assert.True(SevCommParamKey.TryParseWriteKey("WriteString-5#-1", out string op, out uint dev, out int addr));
		Assert.Equal("WriteString", op);
		Assert.Equal(5u, dev);
		Assert.Equal(-1, addr);

		Assert.True(SevCommParamKey.TryParseWriteKey("WriteBytes-7#3", out op, out dev, out addr));
		Assert.Equal("WriteBytes", op);
		Assert.Equal(7u, dev);
		Assert.Equal(3, addr);

		Assert.True(SevCommParamKey.TryParseWriteKey("WriteInt-9#2", out op, out dev, out addr));
		Assert.Equal("WriteInt", op);
		Assert.Equal(2, addr);

		Assert.True(SevCommParamKey.TryParseWriteKey("WriteFloat-9#2", out op, out dev, out addr));
		Assert.Equal("WriteFloat", op);
	}

	[Fact]
	public void TryParseWriteKey_DeviceLevelDefaultsToMinusOne()
	{
		// 脚本托管层的设备级写没有地址段；原厂 %d#%d 恒带地址，缺省按 -1 处理。
		Assert.True(SevCommParamKey.TryParseWriteKey("WriteInt-9", out string op, out uint dev, out int addr));
		Assert.Equal("WriteInt", op);
		Assert.Equal(9u, dev);
		Assert.Equal(-1, addr);
		Assert.Equal(-1, SevCommParamKey.DeviceLevelAddress);
	}

	[Fact]
	public void TryParseWriteKey_RejectsUnknownOrMalformed()
	{
		Assert.False(SevCommParamKey.TryParseWriteKey("ReadString-1#2", out _, out _, out _));
		Assert.False(SevCommParamKey.TryParseWriteKey("WriteString-abc#1", out _, out _, out _));
		Assert.False(SevCommParamKey.TryParseWriteKey("WriteString-1#abc", out _, out _, out _));
		Assert.False(SevCommParamKey.TryParseWriteKey("WriteString-1#2#3", out _, out _, out _));
		Assert.False(SevCommParamKey.TryParseWriteKey("WriteString-", out _, out _, out _));
		Assert.False(SevCommParamKey.TryParseWriteKey("", out _, out _, out _));
		Assert.False(SevCommParamKey.TryParseWriteKey(null, out _, out _, out _));
	}

	[Fact]
	public void TryParseReadKey_ParsesDeviceAndAddress()
	{
		Assert.True(SevCommParamKey.TryParseReadKey("ReadData-5#-1", out uint dev, out int addr));
		Assert.Equal(5u, dev);
		Assert.Equal(-1, addr);

		Assert.True(SevCommParamKey.TryParseReadKey("ReadData-7", out dev, out addr));
		Assert.Equal(7u, dev);
		Assert.Equal(-1, addr);

		Assert.True(SevCommParamKey.TryParseReadKey("ReadData-5#3", out dev, out addr));
		Assert.Equal(5u, dev);
		Assert.Equal(3, addr);

		Assert.False(SevCommParamKey.TryParseReadKey("ReadData-", out _, out _));
		Assert.False(SevCommParamKey.TryParseReadKey("ReadData-abc#1", out _, out _));
		Assert.False(SevCommParamKey.TryParseReadKey("ReadData-5#abc", out _, out _));
		Assert.False(SevCommParamKey.TryParseReadKey("ReadData-5#1#2", out _, out _));
		Assert.False(SevCommParamKey.TryParseReadKey("WriteBytes-5#-1", out _, out _));
	}

	[Fact]
	public void FormatNumbers_UseSemicolonSeparator()
	{
		byte[] ints = new byte[8];
		Array.Copy(BitConverter.GetBytes(1), 0, ints, 0, 4);
		Array.Copy(BitConverter.GetBytes(2), 0, ints, 4, 4);
		Assert.Equal("1;2", SevCommParamKey.FormatInts(ints));

		byte[] floats = new byte[8];
		Array.Copy(BitConverter.GetBytes(1.5f), 0, floats, 0, 4);
		Array.Copy(BitConverter.GetBytes(2.5f), 0, floats, 4, 4);
		Assert.Equal("1.5;2.5", SevCommParamKey.FormatFloats(floats));
	}

	// ---------- 模块 11000 的 GetProxyInitPort ----------

	[Fact]
	public void GetProxyInitPort_NotInitialized_ReturnsNull()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();

		Assert.False(SevGatewayEngine.IsInitialized);
		Assert.Null(SevGatewayEngine.GetProxyInitPort());
	}

	[Fact]
	public void GetProxyInitPort_ServerInitialized_ReturnsCmdPort()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		try
		{
			Assert.Equal(0, SevGatewayEngine.Initialize("127.0.0.1", 15000));
			Assert.True(SevGatewayEngine.IsInitialized);
			Assert.Equal(15000.ToString(System.Globalization.CultureInfo.InvariantCulture),
				SevGatewayEngine.GetProxyInitPort());
			Assert.Equal("GetProxyInitPort", SevGatewayEngine.ProxyInitPortParameterName);
		}
		finally
		{
			SevGatewayEngine.Shutdown();
		}
		Assert.Null(SevGatewayEngine.GetProxyInitPort());
	}

	// ---------- 进程内写设备 ----------

	[Fact]
	public void WriteCommKey_NotInitialized_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();

		int code = SevGatewayEngine.WriteCommKey("WriteString-1#-1", Encoding.UTF8.GetBytes("x"));

		Assert.Equal(InvalidParam, code);
	}

	[Fact]
	public void WriteCommKey_InvalidKey_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		try
		{
			Assert.Equal(InvalidParam, SevGatewayEngine.WriteCommKey("WriteText-1#2", new byte[] { 1 }));
			Assert.Equal(InvalidParam, SevGatewayEngine.WriteCommKey("", new byte[] { 1 }));
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void WriteCommKey_UnknownModule_PassesGatewayCode()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		try
		{
			// 键合法但模块不存在：网关拒绝，错误码原样透传（不是通道失败，也不假成功）。
			int code = SevGatewayEngine.WriteCommKey("WriteString-99999#-1", Encoding.UTF8.GetBytes("x"));

			Assert.Equal(InvalidParam, code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void WriteCommKey_UnconfiguredDevice_RejectedWithoutThrow()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		uint moduleId = 0;
		try
		{
			Assert.Equal(0, runtime.AddModule("TcpClientModule", "未配置设备", ref moduleId));

			// 模块没有 TargetIP/TargetPort：原厂取不到连接参数即失败，此处返回失败码而不是抛给平台命令线程。
			int code = SevGatewayEngine.WriteCommKey($"WriteString-{moduleId}#-1", Encoding.UTF8.GetBytes("x"));

			Assert.Equal(InvalidParam, code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void WriteCommKey_NotConnectedTcpDevice_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		uint moduleId = 0;
		try
		{
			Assert.Equal(0, runtime.AddModule("TcpClientModule", "未连接设备", ref moduleId));
			// 只配地址不拨 ConnectState：不建连接（原厂 ConnectState 是设备级连接开关）。
			SetModuleParams(runtime, moduleId, ("TargetIP", "127.0.0.1"), ("TargetPort", "1"));

			int code = SevGatewayEngine.WriteCommKey($"WriteString-{moduleId}#-1", Encoding.UTF8.GetBytes("x"));

			Assert.Equal(InvalidParam, code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void WriteCommKey_ConnectedTcpDevice_WritesPayload()
	{
		// 进程内整链：键解析 → 运行时模块表 → 真实 TCP 连接 → 设备收到原样字节。
		using LoopbackDevice device = new LoopbackDevice();
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		uint moduleId = 0;
		try
		{
			Assert.Equal(0, runtime.AddModule("TcpClientModule", "回环设备", ref moduleId));
			SetModuleParams(runtime, moduleId,
				("TargetIP", "127.0.0.1"),
				("TargetPort", device.Port.ToString(System.Globalization.CultureInfo.InvariantCulture)),
				("TimeoutMs", "3000"),
				("ConnectState", "true"));
			Assert.True(device.WaitAccepted(), "设备侧未收到网关连接");

			Assert.Equal(0, SevGatewayEngine.WriteCommKey(
				$"WriteString-{moduleId}#-1", Encoding.UTF8.GetBytes("hello")));

			Assert.Equal("hello", Encoding.UTF8.GetString(device.Receive(5)));
		}
		finally
		{
			runtime.DeInit();
		}
	}

	// ---------- 进程内读设备 ----------

	[Fact]
	public void ReadCommKey_InvalidKey_Rejected()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		try
		{
			Assert.Equal(InvalidParam, SevGatewayEngine.ReadCommKey("WriteString-1#2", out byte[] data));
			Assert.Null(data);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void ReadCommKey_UnknownModule_PassesGatewayCodeAndNoData()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		try
		{
			Assert.Equal(InvalidParam, SevGatewayEngine.ReadCommKey("ReadData-999999#-1", out byte[] data));
			Assert.Null(data);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void ReadCommKey_UnconfiguredDevice_RejectedWithoutThrow()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(true, "127.0.0.1", 0);
		uint moduleId = 0;
		try
		{
			Assert.Equal(0, runtime.AddModule("TcpClientModule", "未配置设备", ref moduleId));

			Assert.Equal(InvalidParam, SevGatewayEngine.ReadCommKey($"ReadData-{moduleId}#-1", out byte[] data));
			Assert.Null(data);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	// ---------- 辅助 ----------

	private static void SetModuleParams(SevGatewayRuntime runtime, uint moduleId,
		params (string Name, string Value)[] parameters)
	{
		Def.PARAM_VALUE_INFO_LIST list = new Def.PARAM_VALUE_INFO_LIST
		{
			nParamNum = parameters.Length,
			stModuleParam = new Def.GW_PF_PARAM_VALUE_INFO[128]
		};
		for (int i = 0; i < parameters.Length; i++)
		{
			list.stModuleParam[i].strParamName = Fixed(parameters[i].Name);
			list.stModuleParam[i].strParamValue = FixedBuffer(parameters[i].Value);
		}
		IntPtr ptr = Marshal.AllocHGlobal(Marshal.SizeOf(list));
		try
		{
			Marshal.StructureToPtr(list, ptr, false);
			// 设备级参数与 GetTransport 同口径（地址 -1）。
			Assert.Equal(0, runtime.SetModuleParam(moduleId, ptr, -1));
		}
		finally
		{
			Marshal.FreeHGlobal(ptr);
		}
	}

	private static byte[] Fixed(string value)
	{
		byte[] target = new byte[128];
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		Array.Copy(bytes, target, Math.Min(bytes.Length, target.Length - 1));
		return target;
	}

	private static byte[] FixedBuffer(string value)
	{
		byte[] target = new byte[512];
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		Array.Copy(bytes, target, Math.Min(bytes.Length, target.Length - 1));
		return target;
	}

	/// <summary>回环 TCP 设备：接受一条接入连接并按需读回网关发出的字节。</summary>
	private sealed class LoopbackDevice : IDisposable
	{
		private const int TimeoutMilliseconds = 5000;

		private readonly TcpListener _listener;

		private readonly Task<TcpClient> _acceptTask;

		internal LoopbackDevice()
		{
			_listener = new TcpListener(IPAddress.Loopback, 0);
			_listener.Start();
			Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
			_acceptTask = Task.Run(() => _listener.AcceptTcpClient());
		}

		internal int Port { get; }

		internal bool WaitAccepted()
		{
			try
			{
				return _acceptTask.Wait(TimeoutMilliseconds);
			}
			catch (AggregateException)
			{
				// 监听提前停止由断言体现，不在此抛后台异常。
				return false;
			}
		}

		internal byte[] Receive(int count)
		{
			using TcpClient client = _acceptTask.Result;
			using NetworkStream stream = client.GetStream();
			stream.ReadTimeout = TimeoutMilliseconds;
			byte[] buffer = new byte[count];
			int read = 0;
			while (read < count)
			{
				int chunk = stream.Read(buffer, read, count - read);
				if (chunk <= 0)
				{
					break;
				}
				read += chunk;
			}
			byte[] result = new byte[read];
			Array.Copy(buffer, result, read);
			return result;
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
