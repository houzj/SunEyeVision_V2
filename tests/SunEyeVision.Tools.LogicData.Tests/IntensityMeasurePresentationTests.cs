using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.IntensityMeasure.Runtime;
using SunEyeVision.Tool.IntensityMeasure.Wpf.Views;
using Xunit;

namespace SunEyeVision.Tools.LogicData.Tests;

/// <summary>亮度测量结果页只保留原厂 ResultShow 的检测区域、文本、扇环三行。</summary>
public sealed class IntensityMeasurePresentationTests
{
    [Fact]
    public void Result_page_hides_result_list_text_styles_and_inactive_fixture_points()
    {
        RunSta(() =>
        {
            var tool = new IntensityMeasureTool();
            var schema = ResultDisplayFields.EditorSchema(tool);
            var defaults = tool.ReadSettings(new IntensityMeasureSettings()).CopyValues()
                .Concat(tool.CreateDisplaySettings().CopyValues())
                .ToDictionary(pair => pair.Key, pair => (ParameterSetting)new ConstantSetting(pair.Value),
                    StringComparer.Ordinal);
            var draft = new FieldSettingsDraft(schema, new FieldSettings(schema.Inputs, defaults));
            var options = IntensityMeasureDisplayUi.Configure(new ToolSettingsViewOptions
            {
                EagerlyComposePages = true
            });
            using var view = new DeclaredSettingsView(draft, options);
            var window = new Window { Content = view, Width = 420, Height = 500, ShowInTaskbar = false };
            try
            {
                window.Show();
                window.UpdateLayout();
                view.SelectedPageIndex = 0;
                window.UpdateLayout();
                var fields = ((DeclaredFieldsView)view.Content).Fields;
                string Id(string group, string role) => group + "." + role;
                Assert.True(fields.Single(field => field.FieldId == Id(IntensityMeasureResultDisplay.Roi, "visible")).View.IsVisible);
                Assert.True(fields.Single(field => field.FieldId == IntensityMeasureResultDisplay.TextOverlayVisible).View.IsVisible);
                Assert.True(fields.Single(field => field.FieldId == Id(IntensityMeasureResultDisplay.Annulus, "visible")).View.IsVisible);
                Assert.False(fields.Single(field => field.FieldId == Id(IntensityMeasureResultDisplay.ResultList, "visible")).View.IsVisible);
                Assert.False(fields.Single(field => field.FieldId == Id(IntensityMeasureResultDisplay.Text, "content")).View.IsVisible);
                Assert.False(fields.Single(field => field.FieldId == Id(IntensityMeasureResultDisplay.ReferencePoint, "visible")).View.IsVisible);
                Assert.False(fields.Single(field => field.FieldId == Id(IntensityMeasureResultDisplay.RunPoint, "visible")).View.IsVisible);
                var labels = Visuals<TextBlock>(view).Where(item => item.IsVisible).Select(item => item.Text).ToArray();
                Assert.Contains("检测区域", labels);
                Assert.Contains("文本", labels);
                Assert.Contains("扇环检测区域", labels);
                Assert.DoesNotContain("亮度区域", labels);
                Assert.DoesNotContain("文本显示", labels);
                Assert.DoesNotContain("结果列表", labels);
                Assert.DoesNotContain("基准点", labels);
                Assert.DoesNotContain("运行点", labels);
            }
            finally { window.Close(); }
        });
    }

    private static IEnumerable<T> Visuals<T>(DependencyObject parent) where T : DependencyObject
    {
        if (parent is T match) yield return match;
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        foreach (var child in Visuals<T>(VisualTreeHelper.GetChild(parent, index)))
            yield return child;
    }

    private static void RunSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null) throw new Xunit.Sdk.XunitException(failure.ToString());
    }
}
