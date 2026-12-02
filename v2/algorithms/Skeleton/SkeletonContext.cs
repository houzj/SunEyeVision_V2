using System.Collections.ObjectModel;
using SunEyeVision.Contracts;

namespace SunEyeVision.Algorithm.Skeleton;

/// <summary>
/// 骨架算法自带的最小执行上下文，供空跑与单元测试使用。
/// 宿主将来提供真实实现（接入方案图、图像与参数页），算法本身不感知差异。
/// </summary>
public sealed class SkeletonContext : IAlgorithmContext
{
    private readonly Dictionary<string, object?> _parameters = new(StringComparer.Ordinal);
    private readonly Dictionary<string, object?> _results = new(StringComparer.Ordinal);

    public SkeletonContext(string toolId, CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolId);
        ToolId = toolId;
        Cancellation = cancellation;
    }

    public string ToolId { get; }

    public CancellationToken Cancellation { get; }

    public IParameterReader Parameters => new Reader(_parameters);

    public IResultWriter Results => new Writer(_results);

    /// <summary>测试断言用：取出算法写下的结果快照。</summary>
    public IReadOnlyDictionary<string, object?> CapturedResults =>
        new ReadOnlyDictionary<string, object?>(_results);

    public SkeletonContext WithParameter(string name, object? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        _parameters[name] = value;
        return this;
    }

    private sealed class Reader(Dictionary<string, object?> values) : IParameterReader
    {
        public bool TryGet<T>(string name, out T value)
        {
            if (values.TryGetValue(name, out var raw) && raw is T typed)
            {
                value = typed;
                return true;
            }
            value = default!;
            return false;
        }

        public T Require<T>(string name) => TryGet<T>(name, out var value)
            ? value
            : throw new KeyNotFoundException("未声明的参数：" + name);
    }

    private sealed class Writer(Dictionary<string, object?> values) : IResultWriter
    {
        public void Write(string name, object? value)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            values[name] = value;
        }
    }
}
