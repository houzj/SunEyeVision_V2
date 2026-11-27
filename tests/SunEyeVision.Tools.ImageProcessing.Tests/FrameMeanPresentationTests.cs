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
                Assert.Single(Visuals<NativeCommandSelector>(editor));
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
}
