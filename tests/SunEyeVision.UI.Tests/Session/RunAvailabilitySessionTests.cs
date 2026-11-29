using SunEyeVision.Application;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 可运行判定的唯一性：结构问题与节点就绪问题都由 <c>GetWorkflowRunAvailability</c> 给出，
/// 文案按"流程:序号 节点名 原因"定位；页签与运行入口读同一份文本。
/// </summary>
[Collection("Canvas UI")]
public sealed class RunAvailabilitySessionTests
{
    [Fact]
    public void Empty_root_reports_a_structural_blocker_with_the_same_text_as_the_tab() => UiRuntime.Run(() =>
    {
        using var f = new DocumentUiFixture();

        var availability = f.Session.GetWorkflowRunAvailability(f.Root.Id);

        Assert.False(availability.CanRun);
        var blocker = Assert.Single(availability.Blockers);
        Assert.True(string.IsNullOrEmpty(blocker.NodeId));
        Assert.Contains("没有可执行节点", blocker.Reason, StringComparison.Ordinal);
        // 结构类问题没有节点，不带序号：流程名 + 原因。
        Assert.Equal($"{f.Root.Name} {blocker.Reason}", blocker.Text);
        Assert.Equal(blocker.Text, availability.Summary);

        var tab = f.Main.WorkflowTabViewModel.SelectedTab!;
        UiRuntime.Call(tab, "RefreshRootReadiness");
        Assert.Equal(new[] { blocker.Text }, tab.RootConfigurationErrors.ToArray());
        Assert.False(tab.IsRootConfigurationReady);
    });

    [Fact]
    public void Configured_root_is_runnable() => UiRuntime.Run(() =>
    {
        using var f = new DocumentUiFixture();
        var node = f.Add();
        f.ConfigureImage(node, f.Image());

        var availability = f.Session.GetWorkflowRunAvailability(f.Root.Id);

        Assert.True(availability.CanRun, availability.Summary);
        Assert.Empty(availability.Blockers);
        Assert.Equal(string.Empty, availability.Summary);
    });

    /// <summary>节点类问题的文案契约：流程:序号 名称 原因；多条用分号连接且每条自带定位。</summary>
    [Fact]
    public void Node_blocker_text_carries_flow_ordinal_and_name()
    {
        var blocker = new WorkflowRunBlocker("wf", "根流程", "node-1", 3, "圆查找1", "模块参数未配置完整");
        Assert.Equal("根流程:3 圆查找1 模块参数未配置完整", blocker.Text);

        var availability = new WorkflowRunAvailability("wf", new[]
        {
            blocker,
            new WorkflowRunBlocker("wf", "根流程", "node-2", 5, "直线查找1", "图像输入未连接")
        });
        Assert.False(availability.CanRun);
        Assert.Equal(
            "根流程:3 圆查找1 模块参数未配置完整；根流程:5 直线查找1 图像输入未连接",
            availability.Summary);
    }

    /// <summary>非根流程与未知流程的边界。</summary>
    [Fact]
    public void Unknown_workflow_is_rejected_explicitly() => UiRuntime.Run(() =>
    {
        using var f = new DocumentUiFixture();
        Assert.Throws<InvalidOperationException>(() => f.Session.GetWorkflowRunAvailability("no-such-workflow"));
    });
}
