using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.IntensityMeasure.Runtime;

namespace SunEyeVision.Tool.IntensityMeasure.Wpf.Views;

/// <summary>
/// 结果显示页的控件组合声明。原厂 ResultShow 只显示检测区域、文本、扇环检测区域；
/// Result List 与 Show Text 的样式只作为结果渲染默认值，不在页面上形成可编辑行。
/// 基准点/运行点随位置修正开关显隐。
/// </summary>
public static class IntensityMeasureDisplayUi
{
    public static ToolSettingsViewOptions Configure(ToolSettingsViewOptions options)
    {
        string Id(string group, string role) => IntensityMeasureResultDisplay.Field(group, role);
        NativeGraphicDisplayOptions Graphic(string group)
            => new(group, Id(group, "visible"), Id(group, "ok"), Id(group, "ng"), Id(group, "opacity"), Id(group, "width"));

        var suppressed = new HashSet<string>(options.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal);
        void Suppress(string group, params string[] roles)
        {
            foreach (var role in roles) suppressed.Add(Id(group, role));
        }
        // Result List 与 Show Text 是结果渲染对象，不是 ResultShow 的可编辑字段。
        Suppress(IntensityMeasureResultDisplay.ResultList, "visible", "ok", "ng", "opacity", "width");
        Suppress(IntensityMeasureResultDisplay.Text, "content", "ok", "ng", "size", "opacity", "x", "y");

        var parents = new Dictionary<string, IReadOnlyList<FieldCondition>>(StringComparer.Ordinal);
        if (options.ParentConditions is not null)
            foreach (var pair in options.ParentConditions) parents[pair.Key] = pair.Value;
        void WhenPositionCorrection(string group)
        {
            foreach (var role in new[] { "visible", "ok", "ng", "opacity", "width" })
                parents[Id(group, role)] = new[]
                {
                    new FieldCondition(IntensityMeasureFields.PositionCorrectionEnabled, true)
                };
        }
        WhenPositionCorrection(IntensityMeasureResultDisplay.ReferencePoint);
        WhenPositionCorrection(IntensityMeasureResultDisplay.RunPoint);

        return options with
        {
            SuppressedFieldRows = suppressed,
            ParentConditions = parents,
            VisibilityDisplays = new[]
            {
                new NativeVisibilityDisplayOptions(IntensityMeasureResultDisplay.TextOverlayVisible)
            },
            GraphicDisplays = new[]
            {
                Graphic(IntensityMeasureResultDisplay.ResultList),
                Graphic(IntensityMeasureResultDisplay.Roi),
                Graphic(IntensityMeasureResultDisplay.ReferencePoint),
                Graphic(IntensityMeasureResultDisplay.RunPoint),
                Graphic(IntensityMeasureResultDisplay.Annulus)
            },
            // 文本样式由 Display.xml 默认值渲染；组合保留用于契约校验，但七行全部抑制。
            TextDisplays = new[]
            {
                new NativeTextDisplayOptions(
                    Id(IntensityMeasureResultDisplay.Text, "content"),
                    Id(IntensityMeasureResultDisplay.Text, "ok"),
                    Id(IntensityMeasureResultDisplay.Text, "ng"),
                    Id(IntensityMeasureResultDisplay.Text, "size"),
                    Id(IntensityMeasureResultDisplay.Text, "opacity"),
                    Id(IntensityMeasureResultDisplay.Text, "x"),
                    Id(IntensityMeasureResultDisplay.Text, "y"))
            }
        };
    }
}
