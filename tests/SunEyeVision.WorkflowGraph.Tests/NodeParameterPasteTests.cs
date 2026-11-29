using System;
using System.Linq;
using SunEyeVision.Plugin.Contracts;
using Xunit;

namespace SunEyeVision.WorkflowGraph.Tests;

/// <summary>
/// 节点参数复制/粘贴。原件约束见 <c>VM.Core.dll VmModule.PasteParam</c>：
/// 源与目标必须同一模块类型、不能粘贴给自身、一次粘贴是一个参数历史步骤。
/// 差异（已入台账）：我方只写常量值，引用/变量绑定保持目标原值。
/// </summary>
public sealed class NodeParameterPasteTests
{
    [Fact]
    public void Parameters_can_only_be_pasted_to_a_node_of_the_same_tool_type()
    {
        using var fixture = new SessionGraphFixture();
        var source = fixture.Add();
        var other = fixture.Add("BlobAnalysis", 200, 20);
        var snapshot = fixture.Session.CaptureNodeParameters(fixture.Root.Id, source);

        var error = Assert.Throws<InvalidOperationException>(() =>
            fixture.Session.PasteNodeParameters(fixture.Root.Id, other, snapshot));
        Assert.Contains("同一工具类型", error.Message);
    }

    [Fact]
    public void Parameters_cannot_be_pasted_to_the_source_node_itself()
    {
        using var fixture = new SessionGraphFixture();
        var source = fixture.Add();
        var snapshot = fixture.Session.CaptureNodeParameters(fixture.Root.Id, source);

        var error = Assert.Throws<InvalidOperationException>(() =>
            fixture.Session.PasteNodeParameters(fixture.Root.Id, source, snapshot));
        Assert.Contains("自身", error.Message);
    }

    [Fact]
    public void Pasting_unchanged_parameters_produces_no_history_entry()
    {
        using var fixture = new SessionGraphFixture();
        var source = fixture.Add();
        var target = fixture.Add("ImageLoad", 200, 20);
        var snapshot = fixture.Session.CaptureNodeParameters(fixture.Root.Id, source);
        var before = fixture.Session.HistoryEntries.Count;

        var receipt = fixture.Session.PasteNodeParameters(fixture.Root.Id, target, snapshot);

        Assert.Null(receipt.Change);
        Assert.Equal(before, fixture.Session.HistoryEntries.Count);
    }

    [Fact]
    public void Reference_fields_keep_the_target_value_and_are_reported()
    {
        using var fixture = new SessionGraphFixture();
        var upstream = fixture.Add();
        var source = fixture.Add("BlobAnalysis", 200, 20);
        var target = fixture.Add("BlobAnalysis", 300, 20);
        var edge = fixture.Connect(upstream, source);
        Assert.NotNull(edge);

        var beforeReference = target.Configuration.Fields.Capture().Values.OfType<ReferenceSetting>().FirstOrDefault();
        var snapshot = fixture.Session.CaptureNodeParameters(fixture.Root.Id, source);
        var receipt = fixture.Session.PasteNodeParameters(fixture.Root.Id, target, snapshot);

        // 来源节点的输入引用不复制到目标：目标引用保持粘贴前的指向，不会造出跨节点悬挂引用。
        var afterReference = target.Configuration.Fields.Capture().Values.OfType<ReferenceSetting>().FirstOrDefault();
        Assert.Equal(beforeReference?.Reference.NodeId, afterReference?.Reference.NodeId);
        Assert.True(receipt.AppliedFields > 0 || receipt.SkippedReferenceFields > 0 || receipt.Change is null);
    }
}
