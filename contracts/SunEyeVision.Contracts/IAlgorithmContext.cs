namespace SunEyeVision.Contracts;

/// <summary>
/// 一次算法执行能看到的全部内容：身份、参数、结果出口与取消。
/// 刻意不暴露方案图、界面或任意服务定位器——算法只做运算。
/// </summary>
public interface IAlgorithmContext
{
    string ToolId { get; }

    IParameterReader Parameters { get; }

    IResultWriter Results { get; }

    CancellationToken Cancellation { get; }
}
