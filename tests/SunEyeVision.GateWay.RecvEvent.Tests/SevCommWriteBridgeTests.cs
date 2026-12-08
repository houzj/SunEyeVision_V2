using System;
using System.Text;
using SunEyeVision.Core;
using SunEyeVision.GateWay.Server;
using Xunit;

namespace SunEyeVision.GateWay.RecvEvent.Tests;

/// <summary>
/// 11000 通信写键的跨进程桥：键判定、通道可用/不可用、不伪造成功。
/// 证据与方案见验收文档第 50/51 节（平台内核拼 <c>WriteXxx-%d#%d</c>；本侧用本机回环写服务）。
/// </summary>
public class SevCommWriteBridgeTests
{
	[Fact]
	public void IsCommWriteKey_RecognizesFourTypes()
	{
		Assert.True(SevCommWriteBridge.IsCommWriteKey("WriteString-1#-1"));
		Assert.True(SevCommWriteBridge.IsCommWriteKey("WriteInt-1#2"));
		Assert.True(SevCommWriteBridge.IsCommWriteKey("WriteFloat-1#2"));
		Assert.True(SevCommWriteBridge.IsCommWriteKey("WriteBytes-1#2"));
		Assert.False(SevCommWriteBridge.IsCommWriteKey("ReadData-1#2"));
		Assert.False(SevCommWriteBridge.IsCommWriteKey("VarCount"));
		Assert.False(SevCommWriteBridge.IsCommWriteKey(null));
	}

	[Fact]
	public void TryWrite_ChannelDown_ReturnsFalse()
	{
		// 未启动写服务（或客户端已退出）：通道不可用必须返回 false，不能当成功。
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();

		bool ok = SevCommWriteBridge.TryWrite("WriteString-1#-1", Encoding.UTF8.GetBytes("x"), out int code);

		Assert.False(ok);
		Assert.NotEqual(0, code);
	}

	[Fact]
	public void TryWrite_ChannelUp_ReturnsGatewayCode()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		try
		{
			// 通道可达，网关侧模块不存在 → 返回非 0 错误码（通道成功、业务失败）。
			bool ok = SevCommWriteBridge.TryWrite("WriteString-99999#-1", Encoding.UTF8.GetBytes("x"), out int code);

			Assert.True(ok);
			Assert.NotEqual(0, code);
		}
		finally
		{
			runtime.DeInit();
		}
	}

	[Fact]
	public void TryWrite_InvalidKey_ReturnsFalse()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		runtime.DeInit();
		runtime.Init(false, "127.0.0.1", 0);
		try
		{
			bool ok = SevCommWriteBridge.TryWrite("WriteText-1#2", new byte[] { 1 }, out _);

			Assert.False(ok);
		}
		finally
		{
			runtime.DeInit();
		}
	}
}
