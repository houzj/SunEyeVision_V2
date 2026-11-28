using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.DivideImage.Runtime;
using SunEyeVision.Tool.DivideImage.Wpf.Views;
using Xunit;

namespace SunEyeVision.Tools.ImageProcessing.Tests;

/// <summary>
/// 呈现层契约（P1/P2/P5）：参数页必须实现就绪信号、绑定前自行声明输入区、关闭走组合式释放。
/// 这些是宿主运行期的真实调用路径，缺一项会在打开参数页时抛异常。
/// </summary>
[Collection("Tool WPF")]
public sealed class DivideImagePresentationTests
{
    [Fact]
    public void Parameter_editor_supplies_the_input_section_itself_and_reports_readiness()
    {
        RunSta(() =>
        {
            // 宿主按页工厂提供输入区内容但没给分组名：参数页必须自己补"基本参数"，
            // 否则 DeclaredSettingsView 抛 "An input content section is required."（今日 4 次运行期崩溃之一）。
            using var editor = new DivideImageParameterEditor(CreateDraft(), new ToolSettingsViewOptions
            {
                InputContentFactory = _ => new Border()
            });
            // P1：宿主据此判定参数页就绪。
            var ready = Assert.IsAssignableFrom<IToolSettingsViewReady>(editor);
            Assert.True(ready.ReadyTask.IsCompletedSuccessfully);
            Assert.False(editor.HasInvalidInput);
            // 参数行在前；其后的 display.* 行是原厂 OutputBox 的样式声明（页面不显示，只供叠加取色）。
            Assert.Equal(new[]
            {
                DivideImageFields.RoiType,
                DivideImageFields.PositionCorrectionEnabled,
                DivideImageFields.Columns, DivideImageFields.Rows, DivideImageFields.OverlapX, DivideImageFields.OverlapY
            }, editor.CaptureAcceptedFields().Declarations.Keys.Take(6).ToArray());
        });
    }

    [Fact]
    public void Parameter_editor_keeps_a_host_supplied_input_section()
    {
        RunSta(() =>
        {
            using var editor = new DivideImageParameterEditor(CreateDraft(), new ToolSettingsViewOptions
            {
                InputSection = DivideImageFields.Section,
                InputContentFactory = _ => new Border()
            });
            Assert.False(editor.HasInvalidInput);
            Assert.Equal(ResultDisplayFields.EditorSchema(new DivideImageTool()).Inputs.Count,
                editor.CaptureAcceptedFields().Declarations.Count);
        });
    }

    [Fact]
    public void Parameter_editor_refuses_rebinding_after_dispose()
    {
        RunSta(() =>
        {
            var editor = new DivideImageParameterEditor(CreateDraft(), new ToolSettingsViewOptions());
            editor.Dispose();
            // P5：组合式释放后不再接受绑定或读取。
            Assert.Throws<ObjectDisposedException>(() => editor.Bind(CreateDraft(), new ToolSettingsViewOptions()));
            Assert.Throws<ObjectDisposedException>(() => editor.ReadNumericModels(NumericModelReadScope.All));
        });
    }

    private static FieldSettingsDraft CreateDraft()
    {
        var tool = new DivideImageTool();
        var schema = ResultDisplayFields.EditorSchema(tool);
        // 节点字段 = 参数默认值 + 显示默认值（宿主创建节点时同样合并两份声明）。
        var defaults = ((IToolSettingsFields)tool).ReadSettings(new DivideImageSettings()).CopyValues()
            .Concat(tool.CreateDisplaySettings().CopyValues())
            .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value),
                StringComparer.Ordinal);
        return new FieldSettingsDraft(schema, new FieldSettings(schema.Inputs, defaults));
    }

    private static void RunSta(Action action)
        => SunEyeVision.TestShared.WpfTestDispatcher.Invoke(action, loadShellResources: false);
}
