using SunEyeVision.Contracts;

namespace SunEyeVision.Algorithm.Skeleton;

/// <summary>
/// 骨架算法：只按名字读一个参数、按名字写一个结果。
/// 它是「算法 dll 只依赖契约」的最小样例，不接任何产品工具。
/// </summary>
public sealed class SkeletonAlgorithm : IToolAlgorithm
{
    public const string Id = "Skeleton";
    public const string ValueParameter = "input.value";
    public const string ValueResult = "output.value";

    public string ToolId => Id;

    public void Execute(IAlgorithmContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Cancellation.ThrowIfCancellationRequested();

        var value = context.Parameters.TryGet<long>(ValueParameter, out var read) ? read : 0L;
        context.Results.Write(ValueResult, value);
    }

    public void Dispose()
    {
    }
}
