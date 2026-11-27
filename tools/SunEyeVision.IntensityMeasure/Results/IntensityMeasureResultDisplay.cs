using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.IntensityMeasure.Runtime;

/// <summary>
/// 原件「结果显示」页的图像/文本显示项。原件该页由 5 个 <c>ImageViewConfig</c> 组成
/// （<c>SensorFiled</c>、<c>FixtureInitPoint</c>、<c>FixtureRunPoint</c>、<c>ResutlText</c>、
/// <c>CheckZoneAnnular</c>，见 docs/07-工具逆向/tools/imvsintensitymeasuremodu/ui-preview.json:67-86）。
/// 原厂截图只显示「结果判断」→「图像显示」的检测区域、文本、扇环检测区域三行；
/// 基准点/运行点在未启用位置修正时隐藏。结果列表与文本样式属于结果渲染的默认外观，
/// 不作为可编辑行；本类只保留它们的稳定身份。
/// </summary>
public static class IntensityMeasureResultDisplay
{
    /// <summary>原件 Display.xml 的 Result List 主图形样式；不作为结果页字段行。</summary>
    public const string ResultList = "display.result-list";
    public const string Roi = "display.roi";
    /// <summary>原件 Show Text 的默认文本样式；不作为结果页字段行。</summary>
    public const string Text = "display.text";
    public const string ReferencePoint = "display.reference-point";
    public const string RunPoint = "display.run-point";
    public const string Annulus = "display.annulus";
    /// <summary>原厂「图像显示 → 文本」行：只控制文字叠加可见性。</summary>
    public const string TextOverlayVisible = "display.text-overlay.visible";
    public static string Field(string group, string role) => group + "." + role;

    public const string ResultListTitle = "结果列表";
    public const string RoiTitle = "检测区域";

    /// <summary>原厂文本项默认模板：模块状态与五项统计量，占位符由结果文本表达式解析。</summary>
    public const string DefaultTextContent = "模块状态:{模块状态}最小值:{最小值} 最大值:{最大值} 均值:{均值} 标准差:{标准差} 对比度:{对比度}";
}
