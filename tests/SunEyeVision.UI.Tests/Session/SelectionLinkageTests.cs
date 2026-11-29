using System;
using System.Linq;
using SunEyeVision.UI.Features.WorkflowUI.Canvas;
using SunEyeVision.UI.Shell.Windows;
using Xunit;

namespace SunEyeVision.UI.Tests.Session;

/// <summary>
/// B0 选中联动链：画布选中是唯一上下文，图像源、当前结果、历史结果必须同步。
/// 原件 <c>ProcedureConfigControl.xaml.cs:886-937</c>（选中 → SelectedItem/SelectedModule）
/// 与 <c>MainViewControl.xaml.cs:336-343</c>（选中 → 宿主事件）。
/// 这里锁四件事：选 A、切 B、取消选中、删除当前节点。
/// </summary>
public sealed class SelectionLinkageTests
{
    [Fact, Trait("Scope", "Framework")]
    public void Selecting_switching_and_clearing_a_node_updates_history_together() => UiRuntime.Run(() =>
    {
        using var fixture = new DocumentUiFixture();
        var source = fixture.Add();
        var blob = fixture.Add("BlobAnalysis", 350, 240);
        fixture.ConfigureImage(source, fixture.Image(180, 8));
        fixture.Connect(source, blob);
        fixture.Run();
        fixture.Run();

        var historyNotifications = 0;
        fixture.Main.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainWindowViewModel.ResultHistory)) historyNotifications++;
        };

        fixture.Main.SelectedNode = source;
        UiRuntime.Pump();
        Assert.NotEmpty(fixture.Main.ResultHistory);
        Assert.True(historyNotifications > 0, "选中节点必须通知历史结果刷新。");
        var sourceHistory = fixture.Main.ResultHistory.Select(row => row.Content).ToArray();

        fixture.Main.SelectedNode = blob;
        UiRuntime.Pump();
        Assert.NotEmpty(fixture.Main.ResultHistory);
        Assert.NotEqual(sourceHistory, fixture.Main.ResultHistory.Select(row => row.Content).ToArray());

        fixture.Main.SelectedNode = null;
        UiRuntime.Pump();
        Assert.Empty(fixture.Main.ResultHistory);
    });

    [Fact, Trait("Scope", "Framework")]
    public void Removing_the_selected_node_clears_selection_and_history() => UiRuntime.Run(() =>
    {
        using var fixture = new DocumentUiFixture();
        var source = fixture.Add();
        var blob = fixture.Add("BlobAnalysis", 350, 240);
        fixture.ConfigureImage(source, fixture.Image(180, 8));
        fixture.Connect(source, blob);
        fixture.Run();

        fixture.Main.SelectedNode = blob;
        UiRuntime.Pump();
        Assert.Same(blob, fixture.Main.SelectedNode);

        var canvas = fixture.Main.WorkflowTabViewModel.SelectedTab!.DocumentCanvas!;
        var projection = canvas.Nodes.Single(node => node.Id == blob.Id);
        canvas.Delete(new[] { projection }, Array.Empty<CanvasConnectionProjection>());
        UiRuntime.Pump();

        Assert.True(fixture.Main.SelectedNode is null || fixture.Main.SelectedNode.Id != blob.Id,
            "删除当前节点后不得继续把已不存在的节点当作选中。");
        Assert.Empty(fixture.Main.ResultHistory);
    });
}
