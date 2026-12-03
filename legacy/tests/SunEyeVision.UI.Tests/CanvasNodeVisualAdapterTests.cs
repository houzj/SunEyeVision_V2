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

        // 模板与隐式 Style 按枚举值比较，故适配层给枚举；枚举名须与目录声明一致（未声明时为 DEFAULT）。
        Assert.Equal(projection.NodeDisplayType, adapter.DisplayType.ToString());
        Assert.Equal(projection.NodeDisplayType, adapter.TargetDisplayType.ToString());
        // 原厂模板显示的是显示名（DispName），不是内部 Name；测试节点未走流程赋显示名，故两者同为空串。
        Assert.Equal(projection.DispName, adapter.Name);
        // 原厂模板的 Position 是画布坐标点，不是单轴偏移。
        Assert.Equal(projection.X, adapter.Position.X);
        Assert.Equal(projection.Y, adapter.Position.Y);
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

    [Fact]
    public void Decoratesource_exposes_the_paths_the_native_template_style_reads()
    {
        var projection = Projection();
        var adapter = new CanvasNodeVisualAdapter(projection);

        // diagramitemtemplate.xaml:1119/1141/1762/1770 只读这四个成员。
        Assert.Equal(projection.GlobalIndex.ToString(), adapter.DecorateSource.ID);
        Assert.Equal(projection.DispName, adapter.DecorateSource.Name);
        Assert.Equal(!projection.HasUnconfiguredRequiredInputs, adapter.DecorateSource.IsReady);
        Assert.Null(adapter.DecorateSource.IsRunOK);

        projection.SetUnconfiguredRequiredInputs(true);
        Assert.False(adapter.DecorateSource.IsReady);
        Assert.False(adapter.IsModuleConfigCorrect);

        // 菜单命令通道尚未接（C3），如实为空而不是伪造 ICommand。
        Assert.Null(adapter.DeleteItemCommand);
    }

    [Fact]
    public void Icon_paths_are_pack_uris_so_the_template_can_bind_image_source()
    {
        var adapter = new CanvasNodeVisualAdapter(Projection());

        Assert.EndsWith("Resources/Toolbox/tool-generic.png", adapter.NormalImagePath);
        Assert.EndsWith("Resources/Toolbox/tool-generic-state.png", adapter.StateImagePath);
    }

    [Theory]
    [InlineData(CanvasNodeRunState.None, null)]
    [InlineData(CanvasNodeRunState.Running, null)]
    [InlineData(CanvasNodeRunState.Passed, true)]
    [InlineData(CanvasNodeRunState.Rejected, false)]
    [InlineData(CanvasNodeRunState.Failed, false)]
    public void Run_state_maps_to_the_three_value_flag(CanvasNodeRunState state, bool? expected)
    {
        var projection = Projection();
        projection.SetRunState(state);
        var adapter = new CanvasNodeVisualAdapter(projection);

        Assert.Equal(expected, adapter.RunState);
        Assert.Equal(expected, adapter.DecorateSource.IsRunOK);
    }
}
