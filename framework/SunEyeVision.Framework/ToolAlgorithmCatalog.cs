using SunEyeVision.Contracts;

namespace SunEyeVision.Framework;

/// <summary>
/// 按 <see cref="IToolAlgorithm.ToolId"/> 登记与解析算法。
/// 框架不知道任何具体工具：新增工具只需注册一次，这里一行都不用改。
/// 未登记的身份直接报错，不做名称猜测或默认实现。
/// </summary>
public sealed class ToolAlgorithmCatalog : IDisposable
{
    private readonly Dictionary<string, Func<IToolAlgorithm>> _factories = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IToolAlgorithm> _instances = new(StringComparer.Ordinal);
    private readonly object _gate = new();
    private bool _disposed;

    public void Register(string toolId, Func<IToolAlgorithm> factory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolId);
        ArgumentNullException.ThrowIfNull(factory);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (!_factories.TryAdd(toolId, factory))
                throw new InvalidOperationException("工具身份重复登记：" + toolId);
        }
    }

    public bool Contains(string toolId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolId);
        lock (_gate)
            return _factories.ContainsKey(toolId);
    }

    /// <summary>取该身份的算法实例；同一次登记内复用同一实例，由本目录负责释放。</summary>
    public IToolAlgorithm Resolve(string toolId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(toolId);
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_instances.TryGetValue(toolId, out var existing))
                return existing;
            if (!_factories.TryGetValue(toolId, out var factory))
                throw new InvalidOperationException("工具未登记：" + toolId);
            var created = factory() ?? throw new InvalidOperationException("算法工厂返回空：" + toolId);
            if (created.ToolId != toolId)
                throw new InvalidOperationException(
                    $"算法身份与登记身份不一致：登记 {toolId}，实际 {created.ToolId}");
            _instances.Add(toolId, created);
            return created;
        }
    }

    public IReadOnlyCollection<string> ToolIds
    {
        get
        {
            lock (_gate)
                return _factories.Keys.ToArray();
        }
    }

    public void Dispose()
    {
        IToolAlgorithm[] instances;
        lock (_gate)
        {
            if (_disposed)
                return;
            _disposed = true;
            instances = _instances.Values.ToArray();
            _instances.Clear();
            _factories.Clear();
        }
        foreach (var algorithm in instances)
            algorithm.Dispose();
    }
}
