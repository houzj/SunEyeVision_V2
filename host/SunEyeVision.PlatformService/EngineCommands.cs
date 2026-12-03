using SunEyeVision.PlatformProtocol;

namespace SunEyeVision.PlatformService;

/// <summary>
/// 引擎命令处理器注册点。每条命令对应原厂一个 <c>AddXxx</c>/<c>GetXxx</c> 命令名，
/// 参数从 <see cref="PlatformRequest.Body"/> 取，结果写入 <see cref="PlatformResponse.Body"/>。
///
/// 当前阶段：传输层与分派已完成，命令处理器逐条接入引擎（<c>SevCorePlatformBackend</c>）。
/// 未接入的命令由 <see cref="PlatformServer.Dispatch"/> 明确返回 0xE0000007，不做静默成功。
/// </summary>
internal static class EngineCommands
{
	public static void Register(PlatformServer server)
	{
		// 命令逐条接入；每条接入后在取证文档的对照表补一行“已实现 + 证据”。
	}
}
