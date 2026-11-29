using SunEyeVision.Plugin.Runtime.Diagnostics;
using Xunit;

namespace SunEyeVision.Execution.Tests;

/// <summary>
/// 运行健康快照：只累计真的测到的量（批次成败/耗时、渲染耗时、结果显示准备耗时），
/// 失败率按有界窗口算，取消不算失败，非法耗时直接拒绝。
/// </summary>
public sealed class RuntimeHealthRecorderTests
{
    [Fact]
    public void Failures_accumulate_and_a_success_clears_the_streak()
    {
        var recorder = new RuntimeHealthRecorder();
        recorder.RecordRun(false, 10);
        recorder.RecordRun(false, 20);
        var failed = recorder.Snapshot();
        Assert.Equal(2, failed.FailedRuns);
        Assert.Equal(2, failed.ConsecutiveFailures);
        Assert.Equal(2, failed.Runs);
        Assert.Equal(20, failed.MaxRunMs);

        recorder.RecordRun(true, 5);
        var recovered = recorder.Snapshot();
        Assert.Equal(3, recovered.Runs);
        Assert.Equal(2, recovered.FailedRuns);
        Assert.Equal(0, recovered.ConsecutiveFailures);
        Assert.Equal(20, recovered.MaxRunMs);
        Assert.Equal(5, recovered.LastRunMs);
    }

    [Fact]
    public void Failure_rate_uses_only_the_bounded_window()
    {
        var recorder = new RuntimeHealthRecorder(failureWindow: 3);
        recorder.RecordRun(false, 1);
        recorder.RecordRun(false, 1);
        recorder.RecordRun(true, 1);
        Assert.Equal(2d / 3, recorder.Snapshot().FailureRate, 6);

        // 第四笔挤掉最早那笔失败：窗口内剩 失败+成功+成功。
        recorder.RecordRun(true, 1);
        Assert.Equal(1d / 3, recorder.Snapshot().FailureRate, 6);
    }

    [Fact]
    public void Cancellation_counts_separately_and_never_as_failure()
    {
        var recorder = new RuntimeHealthRecorder();
        recorder.RecordRun(true, 3);
        recorder.RecordCancelledRun(7);
        var snapshot = recorder.Snapshot();
        Assert.Equal(1, snapshot.Runs);
        Assert.Equal(0, snapshot.FailedRuns);
        Assert.Equal(1, snapshot.CancelledRuns);
        Assert.Equal(0, snapshot.FailureRate, 6);
        Assert.Equal(7, snapshot.LastRunMs);
    }

    [Fact]
    public void Display_timing_is_reported_as_measured()
    {
        var recorder = new RuntimeHealthRecorder();
        recorder.RecordResultDisplay(2.25);
        var snapshot = recorder.Snapshot();
        Assert.Equal(2.25, snapshot.LastDisplayMs);
    }

    [Fact]
    public void Format_keeps_the_documented_field_order()
    {
        var snapshot = new RuntimeHealthSnapshot(12, 2, 1, 0, 0.1667, 35.2, 120.4, 2.5, 0, 0,
            new DateTimeOffset(2026, 11, 29, 10, 0, 0, TimeSpan.Zero));
        Assert.Equal(
            "event=runtime-health at=2026-11-29T10:00:00.0000000+00:00 runs=12 failed=2 cancelled=1 " +
            "consecutive-failures=0 failure-rate=0.167 last-run-ms=35.2 max-run-ms=120.4 " +
            "last-display-ms=2.5 active-batches=0 active-execution-requests=0",
            RuntimeHealthRecorder.Format(snapshot));
    }

    [Fact]
    public void An_invalid_elapsed_value_is_rejected()
    {
        var recorder = new RuntimeHealthRecorder();
        Assert.Throws<ArgumentOutOfRangeException>(() => recorder.RecordRun(true, double.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => recorder.RecordResultDisplay(-1));
    }
}
