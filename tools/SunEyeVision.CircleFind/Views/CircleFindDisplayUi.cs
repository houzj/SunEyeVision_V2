using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.CircleFind.Runtime;

namespace SunEyeVision.Tool.CircleFind.Wpf.Views;

/// <summary>
/// 圆查找「结果显示」页的控件组合声明。原厂 Tab_Image Display 共 11 行（13.7/13.12）：
/// 圆结果、圆心点、轮廓点、检测区域、卡尺框、卡尺框检测区、基准点、运行点、文本、
/// 屏蔽区多边形、扇环检测区域；基准点/运行点随位置修正开关显隐。
/// 文本样式只作为结果渲染默认值，不在页面上形成可编辑行。
/// </summary>
public static class CircleFindDisplayUi
{
    public static ToolSettingsViewOptions Configure(ToolSettingsViewOptions options)
    {
        string Id(string group, string role) => CircleFindResultDisplay.Field(group, role);
        NativeGraphicDisplayOptions Graphic(string group)
            => new(group, Id(group, "visible"), Id(group, "ok"), Id(group, "ng"), Id(group, "opacity"), Id(group, "width"));

        var suppressed = new HashSet<string>(options.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal);
        // 文本样式由 Display.xml 默认值渲染，页面上只保留「文本」眼睛行。
        foreach (var role in new[] { "content", "ok", "ng", "size", "opacity", "x", "y" })
            suppressed.Add(Id(CircleFindResultDisplay.Text, role));

        var parents = new Dictionary<string, IReadOnlyList<FieldCondition>>(StringComparer.Ordinal);
        if (options.ParentConditions is not null)
            foreach (var pair in options.ParentConditions) parents[pair.Key] = pair.Value;
        void WhenPositionCorrection(string group)
        {
            foreach (var role in new[] { "visible", "ok", "ng", "opacity", "width" })
                parents[Id(group, role)] = new[]
                {
                    new FieldCondition(CircleFindFields.PositionCorrectionEnabled, true)
                };
        }
        WhenPositionCorrection(CircleFindResultDisplay.ReferencePoint);
        WhenPositionCorrection(CircleFindResultDisplay.RunPoint);

        return options with
        {
            SuppressedFieldRows = suppressed,
            ParentConditions = parents,
            VisibilityDisplays = new[]
            {
                new NativeVisibilityDisplayOptions(Id(CircleFindResultDisplay.Text, "visible"))
            },
            GraphicDisplays = new[]
            {
                Graphic(CircleFindResultDisplay.Circle),
                Graphic(CircleFindResultDisplay.CentrePoint),
                Graphic(CircleFindResultDisplay.Outline),
                Graphic(CircleFindResultDisplay.CheckZone),
                Graphic(CircleFindResultDisplay.CaliperBox),
                Graphic(CircleFindResultDisplay.DetectCaliperBox),
                Graphic(CircleFindResultDisplay.ReferencePoint),
                Graphic(CircleFindResultDisplay.RunPoint),
                Graphic(CircleFindResultDisplay.BlindZone),
                Graphic(CircleFindResultDisplay.Annulus)
            }
        };
    }
}
