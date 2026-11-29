using System.Reflection;
using SunEyeVision.Application;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Runtime;
using Xunit;

namespace SunEyeVision.Execution.Tests;

/// <summary>
/// 禁用节点的驱动语义：禁用只是"不执行"，不是失败也不是分支未命中。
/// 它的下游拿不到数据，只能同样记为 NotExecuted；整轮不因禁用判失败，
/// 更不允许因为"有节点永远不可派发"把整轮打成异常。
/// </summary>
public sealed class DisabledNodeFlowTests
{
    private static RuntimeDirectorySnapshot PrepareDirectory()
    {
        var plain = new ToolComponentMetadata("plain-probe", "PlainProbe",
            ToolComponentRole.Runtime, FoundationContract.Major, FoundationContract.Minor);
        var branch = new ToolComponentMetadata("branch-probe", "BranchProbe",
            ToolComponentRole.Runtime, FoundationContract.Major, FoundationContract.Minor);
        return (RuntimeDirectorySnapshot)typeof(RuntimeDirectorySnapshot)
            .GetMethod("Prepare", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, new object[]
            {
                new[] { new ToolComponentRegistration(plain, typeof(PlainProbeDefinition)),
                        new ToolComponentRegistration(branch, typeof(BranchProbeDefinition)) }
            })!;
    }

    private static DocumentRunResult Run(DocumentSession session, string workflowId)
    {
        var context = SynchronizationContext.Current;
        DocumentRunBatch batch;
        try { SynchronizationContext.SetSynchronizationContext(null); batch = session.CaptureRunBatch(new[] { workflowId }); }
        finally { SynchronizationContext.SetSynchronizationContext(context); }
        using (batch) return batch.RunAsync(_ => { }).GetAwaiter().GetResult();
    }

    [Fact]
    public void Disabled_node_with_a_successor_does_not_abort_the_run()
    {
        using var session = DocumentSession.CreateNew(PrepareDirectory());
        var flow = session.GetWorkflows().Single();
        var edit = session.PrepareGraphEdit(flow.Id);
        var source = session.CreateNode(edit, "PlainProbe", new CanvasPoint(0, 0));
        var target = session.CreateNode(edit, "PlainProbe", new CanvasPoint(0, 100));
        edit.AddConnection(new ConnectionDefinition("edge-data", source.Id, target.Id, "RightPort", "LeftPort"));
        edit.SetNodeEnabled(source, false);
        session.CommitGraphEdit(edit, "禁用上游");

        using var result = Run(session, flow.Id);
        var workflow = result.Workflows[flow.Id];
        var byNode = workflow.DeclaredOutputs.ToDictionary(output => output.Identity.NodeId, StringComparer.Ordinal);
        Assert.Equal(2, byNode.Count);
        Assert.Equal(ExecutionStatus.NotExecuted, byNode[source.Id].Status);
        Assert.Equal(ExecutionStatus.NotExecuted, byNode[target.Id].Status);
        // 禁用不是失败：整轮保持合格，错误为空。
        Assert.True(workflow.Success, string.Join(";", workflow.Errors));
        Assert.Empty(workflow.Errors);
    }

    [Fact]
    public void Disabled_middle_node_leaves_every_successor_not_executed()
    {
        using var session = DocumentSession.CreateNew(PrepareDirectory());
        var flow = session.GetWorkflows().Single();
        var edit = session.PrepareGraphEdit(flow.Id);
        var first = session.CreateNode(edit, "PlainProbe", new CanvasPoint(0, 0));
        var middle = session.CreateNode(edit, "PlainProbe", new CanvasPoint(0, 100));
        var last = session.CreateNode(edit, "PlainProbe", new CanvasPoint(0, 200));
        edit.AddConnection(new ConnectionDefinition("edge-0", first.Id, middle.Id, "RightPort", "LeftPort"));
        edit.AddConnection(new ConnectionDefinition("edge-1", middle.Id, last.Id, "RightPort", "LeftPort"));
        edit.SetNodeEnabled(middle, false);
        session.CommitGraphEdit(edit, "禁用中间节点");

        using var result = Run(session, flow.Id);
        var workflow = result.Workflows[flow.Id];
        var byNode = workflow.DeclaredOutputs.ToDictionary(output => output.Identity.NodeId, StringComparer.Ordinal);
        Assert.Equal(ExecutionStatus.Success, byNode[first.Id].Status);
        Assert.Equal(ExecutionStatus.NotExecuted, byNode[middle.Id].Status);
        Assert.Equal(ExecutionStatus.NotExecuted, byNode[last.Id].Status);
        Assert.True(workflow.Success, string.Join(";", workflow.Errors));
    }

    [Fact]
    public void Disabled_leaf_node_keeps_its_siblings_running()
    {
        BranchProbeDefinition.Selected = 0;
        using var session = DocumentSession.CreateNew(PrepareDirectory());
        var flow = session.GetWorkflows().Single();
        var edit = session.PrepareGraphEdit(flow.Id);
        var source = session.CreateNode(edit, "BranchProbe", new CanvasPoint(0, 0));
        var kept = session.CreateNode(edit, "PlainProbe", new CanvasPoint(0, 100));
        var disabled = session.CreateNode(edit, "PlainProbe", new CanvasPoint(0, 200));
        edit.AddConnection(new ConnectionDefinition("edge-0", source.Id, kept.Id, "RightPort", "LeftPort"));
        edit.AddConnection(new ConnectionDefinition("edge-1", source.Id, disabled.Id, "RightPort", "LeftPort"));
        edit.SetNodeEnabled(disabled, false);
        session.CommitGraphEdit(edit, "禁用一条分支");

        using var result = Run(session, flow.Id);
        var workflow = result.Workflows[flow.Id];
        var byNode = workflow.DeclaredOutputs.ToDictionary(output => output.Identity.NodeId, StringComparer.Ordinal);
        Assert.Equal(ExecutionStatus.Success, byNode[source.Id].Status);
        Assert.Equal(ExecutionStatus.Success, byNode[kept.Id].Status);
        Assert.Equal(ExecutionStatus.NotExecuted, byNode[disabled.Id].Status);
        Assert.True(workflow.Success, string.Join(";", workflow.Errors));
    }
}
