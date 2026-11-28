namespace SunEyeVision.Execution;

/// <summary>Execution-versioned result ownership boundary. UI projections never own execution results.</summary>
public sealed class ResultStore<T> where T : class
{
    // 原厂由宿主下发 SetModuleResultBuffer(isMulti, 6)：结果按执行轮次缓存最近 6 份，
    // 第 7 份到达时淘汰最旧一份；当前轮仍由每个节点的发布槽单独指向。
    public const int RetainedRounds = 6;

    private readonly object _gate = new();
    private readonly Dictionary<Guid, T> _results = new();
    private readonly Dictionary<Guid, string> _slots = new();
    private readonly Dictionary<string, List<Guid>> _rounds = new(StringComparer.Ordinal);

    public event Action<Guid, T>? Published;
    public event Action<Guid>? Retired;

    public int Count { get { lock (_gate) return _results.Count; } }

    /// <summary>Publish one execution round for a node slot; the oldest round beyond the buffer depth is retired.</summary>
    public void Publish(string nodeKey, Guid version, T result)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nodeKey);
        ArgumentNullException.ThrowIfNull(result);
        List<Guid>? pruned = null;
        lock (_gate)
        {
            if (!_results.TryAdd(version, result)) throw new InvalidOperationException("结果版本重复发布：" + version);
            _slots[version] = nodeKey;
            if (!_rounds.TryGetValue(nodeKey, out var rounds)) _rounds[nodeKey] = rounds = new List<Guid>(RetainedRounds);
            rounds.Add(version);
            while (rounds.Count > RetainedRounds)
            {
                var oldest = rounds[0];
                rounds.RemoveAt(0);
                _results.Remove(oldest);
                _slots.Remove(oldest);
                (pruned ??= new List<Guid>()).Add(oldest);
            }
        }
        if (pruned is not null) foreach (var item in pruned) Retired?.Invoke(item);
        Published?.Invoke(version, result);
    }

    public bool TryGet(Guid version, out T? result) { lock (_gate) return _results.TryGetValue(version, out result); }

    public bool Retire(Guid version)
    {
        lock (_gate)
        {
            if (!_results.Remove(version)) return false;
            if (_slots.Remove(version, out var slot) && _rounds.TryGetValue(slot, out var rounds))
            {
                rounds.Remove(version);
                if (rounds.Count == 0) _rounds.Remove(slot);
            }
        }
        Retired?.Invoke(version);
        return true;
    }

    public void Clear()
    {
        Guid[] versions;
        lock (_gate)
        {
            versions = _results.Keys.ToArray();
            _results.Clear();
            _slots.Clear();
            _rounds.Clear();
        }
        foreach (var version in versions) Retired?.Invoke(version);
    }
}
