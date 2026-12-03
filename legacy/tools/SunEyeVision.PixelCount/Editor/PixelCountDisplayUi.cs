using SunEyeVision.Plugin.Wpf.Presenters.Display;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.PixelCount.Runtime;

namespace SunEyeVision.Tool.PixelCount.Wpf;

/// <summary>
/// PixelCount 的结果显示只提供原厂分组与字段身份，具体行模板和生命周期由
/// DisplayOptionsFactory/DeclaredSettingsView 统一创建。
/// </summary>
internal static class PixelCountDisplayUi
{
    private sealed class Declaration : IDisplayDeclaration
    {
        // 原厂 VA 的 ResultShow 图像显示只有 ROI / 基准点 / 运行点 / 文本四项，
        // 其中基准点与运行点标 CustomVisible="False"（参数页不显示该行，对象仍绘制）。
        public IReadOnlyList<string> GraphicGroups { get; } = new[]
        {
            PixelCountResultDisplay.Roi,
            PixelCountResultDisplay.ReferencePoint,
            PixelCountResultDisplay.RunPoint
        };
        // 原厂 ResutlText 标 PanVisible="False"：这一行仍在「图像显示」里，但只出眼睛开关，
        // 不出样式画笔；文本的七行样式在 TextDisplayGroup（文本显示）。
        public IReadOnlyList<string> VisibilityGroups { get; } = new[] { PixelCountResultDisplay.Text };
        public string? TextGroup => PixelCountResultDisplay.Text;
        public IReadOnlyList<string> GraphicRoles { get; } = new[] { "visible", "ok", "ng", "opacity", "width" };
        public IReadOnlyList<string> TextRoles { get; } = new[] { "content", "ok", "ng", "size", "opacity", "x", "y" };
        public string FieldId(string group, string role) => PixelCountResultDisplay.Field(group, role);
    }

    private static readonly IDisplayDeclaration Display = new Declaration();

    internal static ToolSettingsViewOptions Configure(ToolSettingsViewOptions options)
    {
        var suppressed = new HashSet<string>(options.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal);
        // 原厂 FixtureInitPoint / FixtureRunPoint 标 CustomVisible="False"：
        // 参数页不出这两行；显示对象仍在 Display.xml 里（结果区照常绘制）。
        foreach (var group in new[] { PixelCountResultDisplay.ReferencePoint, PixelCountResultDisplay.RunPoint })
            foreach (var role in new[] { "visible", "ok", "ng", "opacity", "width" })
                suppressed.Add(PixelCountResultDisplay.Field(group, role));
        return DisplayOptionsFactory.Apply(options with { SuppressedFieldRows = suppressed }, Display);
    }
}
