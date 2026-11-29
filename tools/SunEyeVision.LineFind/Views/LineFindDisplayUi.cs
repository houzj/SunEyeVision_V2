using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.LineFind.Runtime;

namespace SunEyeVision.Tool.LineFind.Wpf.Views;

/// <summary>
/// 直线查找「结果显示」页的控件组合声明。原厂 Tab_Image Display 共 7 行（13.7）：
/// 线结果、贯穿线、轮廓点、检测区域、卡尺框、卡尺框检测区、屏蔽区多边形；
/// 位置修正开启后再加基准点、运行点（9 行），原厂没有「文本」行。
/// </summary>
public static class LineFindDisplayUi
{
    public static ToolSettingsViewOptions Configure(ToolSettingsViewOptions options)
    {
        string Id(string group, string role) => LineFindResultDisplay.Field(group, role);
        NativeGraphicDisplayOptions Graphic(string group)
            => new(group, Id(group, "visible"), Id(group, "ok"), Id(group, "ng"), Id(group, "opacity"), Id(group, "width"));

        var suppressed = new HashSet<string>(options.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal);
        // 原厂界面没有「文本」行：Show Text 的样式字段只作为渲染默认值，全部不进参数页。
        foreach (var role in new[] { "visible", "content", "ok", "ng", "size", "opacity", "x", "y" })
            suppressed.Add(Id(LineFindResultDisplay.Text, role));

        var parents = new Dictionary<string, IReadOnlyList<FieldCondition>>(StringComparer.Ordinal);
        if (options.ParentConditions is not null)
            foreach (var pair in options.ParentConditions) parents[pair.Key] = pair.Value;
        void WhenPositionCorrection(string group)
        {
            foreach (var role in new[] { "visible", "ok", "ng", "opacity", "width" })
                parents[Id(group, role)] = new[]
                {
                    new FieldCondition(LineFindFields.PositionCorrectionEnabled, true)
                };
        }
        WhenPositionCorrection(LineFindResultDisplay.ReferencePoint);
        WhenPositionCorrection(LineFindResultDisplay.RunPoint);

        return options with
        {
            SuppressedFieldRows = suppressed,
            ParentConditions = parents,
            GraphicDisplays = new[]
            {
                Graphic(LineFindResultDisplay.Line),
                Graphic(LineFindResultDisplay.ThroughLine),
                Graphic(LineFindResultDisplay.Outline),
                Graphic(LineFindResultDisplay.CheckZone),
                Graphic(LineFindResultDisplay.CaliperBox),
                Graphic(LineFindResultDisplay.DetectCaliperBox),
                Graphic(LineFindResultDisplay.ReferencePoint),
                Graphic(LineFindResultDisplay.RunPoint),
                Graphic(LineFindResultDisplay.BlindZone)
            }
        };
    }
}
