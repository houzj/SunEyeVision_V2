using System.Reflection;
using SunEyeVision.Application;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Runtime;
using Xunit;

namespace SunEyeVision.Execution.Tests;

/// <summary>
/// 端到端场景 7（取消/停止后无残留运行态）的自动化部分：
/// 反复执行同一节点，批次/引擎/执行服务器/执行请求的存活计数必须每轮回到运行前的基线，
/// 一旦有泄漏，计数会单调增长——这正是"跑久了变慢/关不掉"的第一现场。
/// </summary>
public sealed class RuntimeLifecycleReleaseTests
{
    [Fact]
    public void Repeated_batches_return_every_runtime_count_to_its_baseline()
    {
        var registration = new ToolComponentRegistration(new ToolComponentMetadata("lifecycle-release", "ResultLifetime",
            ToolComponentRole.Runtime, FoundationContract.Major, FoundationContract.Minor), typeof(ResultLifetimeDefinition));
        var directory = (RuntimeDirectorySnapshot)typeof(RuntimeDirectorySnapshot).GetMethod("Prepare", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, new object[] { new[] { registration } })!;
        using var session = DocumentSession.CreateNew(directory);
        var flow = session.GetWorkflows().Single();
        var add = session.PrepareGraphEdit(flow.Id);
        session.CreateNode(add, "ResultLifetime", new CanvasPoint(0, 0));
        session.CommitGraphEdit(add, "添加生命周期节点");

        var baseline = (Batches: RuntimeLifecycleProbe.ActiveBatches, Engines: RuntimeLifecycleProbe.ActiveEngines,
            Servers: RuntimeLifecycleProbe.ActiveExecutionServers, Requests: RuntimeLifecycleProbe.ActiveExecutionRequests);
        for (var round = 0; round < 3; round++)
        {
            using (var batch = session.CaptureRunBatch(new[] { flow.Id }))
            using (var outcome = batch.RunAsync(_ => { }).GetAwaiter().GetResult())
                Assert.True(outcome.Workflows[flow.Id].Success);
            Assert.Equal(baseline.Batches, RuntimeLifecycleProbe.ActiveBatches);
            Assert.Equal(baseline.Engines, RuntimeLifecycleProbe.ActiveEngines);
            Assert.Equal(baseline.Servers, RuntimeLifecycleProbe.ActiveExecutionServers);
            Assert.Equal(baseline.Requests, RuntimeLifecycleProbe.ActiveExecutionRequests);
        }
    }
}
