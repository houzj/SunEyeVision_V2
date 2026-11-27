using SunEyeVision.Plugin.Wpf.Presenters.Display;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.ColorExtract.Runtime;

namespace SunEyeVision.Tool.ColorExtract.Wpf;

/// <summary>颜色抽取结果页显示声明：原厂 ResultShow 的四个 ImageViewConfig。</summary>
internal static class ColorExtractDisplayUi
{
    private sealed class Declaration : IDisplayDeclaration
    {
        public IReadOnlyList<string> GraphicGroups { get; } = new[]
        {
            ColorExtractResultDisplay.CheckZone,
            ColorExtractResultDisplay.FixtureInitPoint,
            ColorExtractResultDisplay.FixtureRunPoint,
            ColorExtractResultDisplay.CheckZoneAnnular
        };
        public IReadOnlyList<string> VisibilityGroups { get; } = Array.Empty<string>();
        public string? TextGroup => ColorExtractResultDisplay.Text;
        public IReadOnlyList<string> GraphicRoles { get; } = new[] { "visible", "ok", "ng", "opacity", "width" };
        public IReadOnlyList<string> TextRoles { get; } = Array.Empty<string>();
        public string FieldId(string group, string role) => group + "." + role;
    }

    private static readonly IDisplayDeclaration Display = new Declaration();

    internal static ToolSettingsViewOptions Configure(ToolSettingsViewOptions options)
    {
        var suppressed = new HashSet<string>(options.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal);
        // 原厂 FixtureInitPoint / FixtureRunPoint 标 CustomVisible="False"：
        // 参数页不出这两行；显示对象仍在 Display.xml 里（结果区照常绘制）。
        foreach (var group in new[] { ColorExtractResultDisplay.FixtureInitPoint, ColorExtractResultDisplay.FixtureRunPoint })
            foreach (var role in new[] { "visible", "ok", "ng", "opacity", "width" })
                suppressed.Add(group + "." + role);
        return DisplayOptionsFactory.Apply(options with { SuppressedFieldRows = suppressed }, Display);
    }
}
