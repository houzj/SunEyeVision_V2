using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace SunEyeVision.Plugin.Runtime.Diagnostics;

/// <summary>
/// 一次运行健康快照。只包含"已经真的测到"的量：
/// 批次成败与耗时、结果显示准备耗时，以及当前存活批次/执行请求数。
/// 渲染各阶段耗时不在其中——它由 <c>result-render-timing.log</c> 按 <c>stage=…elapsedMs=…</c> 记录，
/// 那是唯一在绘制层内部测到的位置；这里不复制一份二手数字。
/// </summary>
public sealed record RuntimeHealthSnapshot(long Runs,long FailedRuns,long CancelledRuns,int ConsecutiveFailures,
    double FailureRate,double LastRunMs,double MaxRunMs,double LastDisplayMs,
    int ActiveBatches,int ActiveExecutionRequests,DateTimeOffset At);

/// <summary>
/// 运行健康累计器。执行层只写批次成败，绘制层只写渲染耗时，结果显示层只写准备耗时；
/// 三处互不推断对方的指标。进程内用 <see cref="Shared"/>，测试用独立实例。
/// </summary>
public sealed class RuntimeHealthRecorder
{
    public const int DefaultFailureWindow = 50;

    private readonly object _gate = new();
    private readonly int _window;
    private readonly Queue<bool> _recent = new();
    private long _runs, _failedRuns, _cancelledRuns;
    private int _consecutiveFailures;
    private double _lastRunMs, _maxRunMs, _lastDisplayMs;

    public RuntimeHealthRecorder(int failureWindow = DefaultFailureWindow)
    {
        if (failureWindow <= 0) throw new ArgumentOutOfRangeException(nameof(failureWindow));
        _window = failureWindow;
    }

    /// <summary>进程级唯一实例。跨层共享只用于写各自测到的量，不承担调度或缓存职责。</summary>
    public static RuntimeHealthRecorder Shared { get; } = new();

    /// <summary>记录一次已结束的批次：成功清零连续失败计数，失败累计失败数与连续失败数。</summary>
    public void RecordRun(bool success,double elapsedMs)
    {
        RequireElapsed(elapsedMs);
        lock (_gate)
        {
            _runs++;
            if (success) _consecutiveFailures = 0;
            else { _failedRuns++; _consecutiveFailures++; }
            _recent.Enqueue(!success);
            while (_recent.Count > _window) _recent.Dequeue();
            _lastRunMs = elapsedMs;
            if (elapsedMs > _maxRunMs) _maxRunMs = elapsedMs;
        }
    }

    /// <summary>取消是用户/调度动作，不计入失败率，只单独计数并刷新最近耗时。</summary>
    public void RecordCancelledRun(double elapsedMs)
    {
        RequireElapsed(elapsedMs);
        lock (_gate) { _cancelledRuns++; _lastRunMs = elapsedMs; }
    }

    /// <summary>一次结果显示的准备耗时（从发布值取到场景交接）。</summary>
    public void RecordResultDisplay(double elapsedMs)
    {
        RequireElapsed(elapsedMs);
        lock (_gate) _lastDisplayMs = elapsedMs;
    }

    public RuntimeHealthSnapshot Snapshot()
    {
        lock (_gate)
        {
            var failures = 0;
            foreach (var failed in _recent) if (failed) failures++;
            var rate = _recent.Count == 0 ? 0d : (double)failures / _recent.Count;
            return new(_runs,_failedRuns,_cancelledRuns,_consecutiveFailures,rate,_lastRunMs,_maxRunMs,
                _lastDisplayMs,RuntimeLifecycleProbe.ActiveBatches,RuntimeLifecycleProbe.ActiveExecutionRequests,
                DateTimeOffset.Now);
        }
    }

    /// <summary>
    /// 日志单行格式（字段顺序固定，数值恒用不变文化）：<c>event=runtime-health at=… runs=… failed=…
    /// cancelled=… consecutive-failures=… failure-rate=… last-run-ms=… max-run-ms=…
    /// last-display-ms=… active-batches=… active-execution-requests=…</c>。
    /// 现场按 <c>event=</c> 检索，键名不随版本改名。
    /// </summary>
    public static string Format(RuntimeHealthSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        return string.Create(CultureInfo.InvariantCulture,
            $"event=runtime-health at={snapshot.At:O} runs={snapshot.Runs} failed={snapshot.FailedRuns} cancelled={snapshot.CancelledRuns} consecutive-failures={snapshot.ConsecutiveFailures} failure-rate={snapshot.FailureRate:0.###} last-run-ms={snapshot.LastRunMs:0.###} max-run-ms={snapshot.MaxRunMs:0.###} last-display-ms={snapshot.LastDisplayMs:0.###} active-batches={snapshot.ActiveBatches} active-execution-requests={snapshot.ActiveExecutionRequests}");
    }

    private static void RequireElapsed(double elapsedMs)
    {
        if (!double.IsFinite(elapsedMs) || elapsedMs < 0)
            throw new ArgumentOutOfRangeException(nameof(elapsedMs),"耗时必须是有限非负毫秒。");
    }
}
