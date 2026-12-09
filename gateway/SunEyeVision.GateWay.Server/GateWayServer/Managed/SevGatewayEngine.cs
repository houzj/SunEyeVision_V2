using System;
using System.Globalization;

namespace SunEyeVision.GateWay.Server;

/// <summary>
/// 通信网关引擎在平台进程内的接入口（原厂 <c>GateWayProxy</c>/<c>GateWayFrame</c> + 模块 11000 的接缝）。
///
/// 原厂口径（验收文档第 105 节）：网关不是独立进程，引擎随「通信管理模块 11000」在平台服务端进程内；
/// 平台内核 <c>CClientManager::PF_SetBinaryData</c> 把 <c>WriteString-/WriteInt-/WriteFloat-/WriteBytes-%d#%d</c>
/// 原样作为模块 11000 的二进制参数名下发，模块内直接调 <c>GP_WriteString/GP_WriteBytes/GP_ReadData</c>。
/// 因此平台后端（<c>SevCorePlatformBackend</c>）与本进程设备写读走这里，不经任何跨进程通道；
/// 界面侧才需要 <c>GW-PlatformSDK</c> 式的 TCP 客户端（阶段二），端口经模块 11000 参数
/// <see cref="ProxyInitPortParameterName"/> 读回。
/// </summary>
public static class SevGatewayEngine
{
	/// <summary>
	/// 模块 11000 上公布网关 cmd 端口的参数名（原厂同名参数，界面侧
	/// <c>GlobalCommunication.xaml.cs:621</c> 读它建客户端）。
	/// </summary>
	public const string ProxyInitPortParameterName = "GetProxyInitPort";

	/// <summary>
	/// 服务端进程启动：引擎随模块 11000 同进程初始化。
	/// <paramref name="cmdPort"/> 为网关 cmd 端口（界面侧经 <see cref="ProxyInitPortParameterName"/> 读回）。
	/// </summary>
	public static int Initialize(string ip, int cmdPort)
	{
		return SevGatewayRuntime.Instance.Init(true, ip, cmdPort);
	}

	/// <summary>服务端进程退出：注销引擎（释放传输与事件脚本）。</summary>
	public static int Shutdown()
	{
		return SevGatewayRuntime.Instance.DeInit();
	}

	/// <summary>本进程内引擎是否已初始化。</summary>
	public static bool IsInitialized => SevGatewayRuntime.Instance.IsInitialized;

	/// <summary>
	/// 取模块 11000 参数 <see cref="ProxyInitPortParameterName"/> 的值；
	/// 引擎未初始化或未分配端口时返回 null（调用方按「参数不存在」处理，不编造端口）。
	/// </summary>
	public static string GetProxyInitPort()
	{
		SevGatewayRuntime runtime = SevGatewayRuntime.Instance;
		int port = runtime.CmdPort;
		return runtime.IsInitialized && port > 0 ? port.ToString(CultureInfo.InvariantCulture) : null;
	}

	/// <summary>该参数键是否通信写命令（<c>WriteString-/WriteInt-/WriteFloat-/WriteBytes-</c>）。</summary>
	public static bool IsCommWriteKey(string key)
	{
		return SevCommParamKey.IsWriteKey(key);
	}

	/// <summary>该参数键是否通信读命令（<c>ReadData-</c>）。</summary>
	public static bool IsCommReadKey(string key)
	{
		return SevCommParamKey.IsReadKey(key);
	}

	/// <summary>
	/// 进程内写设备：键 <c>WriteXxx-{dev}#{addr}</c>，返回网关错误码（0=成功）。
	/// 非法键、模块不存在、设备未连接、传输失败均返回非 0，绝不伪造成功。
	/// </summary>
	public static int WriteCommKey(string key, byte[] value)
	{
		return SevGatewayRuntime.Instance.WriteCommKey(key, value);
	}

	/// <summary>进程内读设备：键 <c>ReadData-{dev}#{addr}</c>，按默认缓冲读；失败时 <paramref name="data"/> 为 null。</summary>
	public static int ReadCommKey(string key, out byte[] data)
	{
		return SevGatewayRuntime.Instance.ReadCommKey(key, SevCommParamKey.DefaultReadSize, out data);
	}
}
