using System;
using System.Collections.Generic;
using System.ComponentModel;
using SunEyeVision.Domain.Workflows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.UI.Features.WorkflowUI.Canvas;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 原厂节点模板绑定源的适配层：能如实映射的就映射，没建模的如实返回未启用，
/// 且底层投影变化时整对象通知，保证模板内绑定重读。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class CanvasNodeVisualAdapterTests
{
    private static CanvasNodeProjection Projection(string toolType = "TestTool")
    {
        var fields = new FieldSettings(Array.Empty<Port>(), new Dictionary<string, ParameterSetting>());
        var node = new NodeDefinition("n1", "圆查找1", toolType, new ToolConfiguration(toolType, fields));
        return new CanvasNodeProjection(node);
    }

    [Fact]
    public void Display_type_and_position_come_from_the_projection() => SunEyeVision.TestShared.WpfTestDispatcher.Invoke(() =>
    {
        var projection = Projection();
        var adapter = new CanvasNodeVisualAdapter(projection);

        Assert.Equal(projection.NodeDisplayType, adapter.DisplayType);
        Assert.Equal(projection.NodeDisplayType, adapter.TargetDisplayType);
        Assert.Equal(projection.Name, adapter.Name);
        Assert.Equal(projection.X, adapter.Position);
        Assert.Equal(projection.VisualWidth, adapter.Width);
        Assert.Equal(projection.VisualHeight, adapter.Height);
    });

    [Fact]
    public void Forbidden_state_follows_enabled_flag()
    {
        var projection = Projection();
        var adapter = new CanvasNodeVisualAdapter(projection);

        Assert.Equal(!projection.IsEnabled, adapter.IsForbidden);
        Assert.Equal(!projection.IsEnabled, adapter.IsModuleForbidden);

        // 未建模的两种失败态必须如实为 false，不能为了让界面"看起来正常"而点亮。
        Assert.False(adapter.IsLoadFailed);
        Assert.False(adapter.IsModuleFailed);
    }

    [Fact]
    public void Rename_state_tracks_editing_and_raises_a_whole_object_notification()
    {
        var projection = Projection();
        var adapter = new CanvasNodeVisualAdapter(projection);
        var notified = 0;
        adapter.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is null) notified++;
        };

        Assert.False(adapter.IsReName);
        projection.IsEditingName = true;
        Assert.True(adapter.IsReName);
        Assert.Equal(1, notified);
    }

    [Fact]
    public void Detach_stops_forwarding_projection_changes()
    {
        var projection = Projection();
        var adapter = new CanvasNodeVisualAdapter(projection);
        var notified = 0;
        adapter.PropertyChanged += (_, _) => notified++;
        adapter.Detach();

        projection.IsEditingName = true;

        Assert.Equal(0, notified);
    }
}
