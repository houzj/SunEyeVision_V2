using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.FrameMean.Runtime;
using SunEyeVision.Tool.FrameMean.Wpf.Views;
using Xunit;

namespace SunEyeVision.Tools.ImageProcessing.Tests;

/// <summary>帧平均参数页保持原厂三页顺序和 CommandSelecter_Frame 组合。</summary>
[Collection("Tool WPF")]
public sealed class FrameMeanPresentationTests
{
    [Fact]
    public void Parameter_editor_keeps_original_tab_order_and_shared_command_selector()
    {
        RunSta(() =>
        {
            var draft = CreateDraft();
            using var editor = new FrameMeanParameterEditor(draft, new ToolSettingsViewOptions
            {
                InputContentFactory = _ => new Border(),
                EagerlyComposePages = true
            });
            var window = new Window { Content = editor, Width = 600, Height = 500, ShowInTaskbar = false };
            try
            {
                window.Show();
                window.UpdateLayout();
                var declared = Assert.IsType<DeclaredSettingsView>(editor.FindName("Editor"));
                var fields = Assert.IsType<DeclaredFieldsView>(declared.Content);
                var tabs = Assert.IsType<TabControl>(fields.Content);
                Assert.Equal(new[] { "基本参数", "运行参数", "结果显示" },
                    tabs.Items.Cast<TabItem>().Select(item => item.Header?.ToString()).ToArray());
                tabs.SelectedIndex = 1;
                window.UpdateLayout();
                var selector = Assert.Single(Visuals<NativeCommandSelector>(editor));
                // 原厂 CommandSelecter.LangCurrentImageWidth：中文 116、English 150；按钮按该固定宽排列，不随面板拉伸。
                var expected = SunEyeVision.Plugin.Wpf.Native.Common.Localization.AppLocalizationService
                    .GetLang("Language") == "English" ? 150 : 116;
                Assert.Equal(expected, selector.CommandButtonWidth);
                var commandWidths = Visuals<RadioButton>(selector)
                    .Select(button => button.ActualWidth)
                    .Where(width => width > 40)
                    .ToArray();
                Assert.Equal(2, commandWidths.Length);
                Assert.All(commandWidths, width => Assert.Equal(expected, width, 0));
            }
            finally { window.Close(); }
        });
    }

    private static FieldSettingsDraft CreateDraft()
    {
        var tool = new FrameMeanTool();
        var schema = ResultDisplayFields.EditorSchema(tool);
        var defaults = tool.ReadSettings(new FrameMeanSettings()).CopyValues()
            .Concat(tool.CreateDisplaySettings().CopyValues())
            .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value),
                StringComparer.Ordinal);
        return new FieldSettingsDraft(schema, new FieldSettings(schema.Inputs, defaults));
    }

    private static IEnumerable<T> Visuals<T>(DependencyObject parent) where T : DependencyObject
    {
        if (parent is T match) yield return match;
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        foreach (var child in Visuals<T>(VisualTreeHelper.GetChild(parent, index)))
            yield return child;
    }

    private static void RunSta(Action action)
        => SunEyeVision.TestShared.WpfTestDispatcher.Invoke(action, loadShellResources: false);

    /// <summary>
    /// 原厂 <c>IMVSFrameMeanModuDisplay.xml</c> 的图像对象 <c>Object Name="OutImage"</c>
    /// （<c>Applications/Lang/zh-cn.xaml:1967</c>「输出图像数据」）决定结果区图像下拉的条目名，
    /// 与结果树里的通道名「均值图像」是两份声明。
    /// </summary>
    [Fact]
    public void Result_image_object_uses_the_original_display_object_name()
    {
        var image = Assert.Single(new FrameMeanTool().ResultSchema.ImageObjects);
        Assert.Equal(FrameMeanOutput.Image, image.PortId);
        Assert.Equal("输出图像数据", image.ObjectName);
        Assert.False(image.IsMask);
    }
}
