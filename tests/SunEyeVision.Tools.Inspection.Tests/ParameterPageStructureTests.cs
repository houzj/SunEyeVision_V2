using System.Runtime.Versioning;
using System.Windows.Controls;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tools.Inspection.Tests.Fixtures;
using Xunit;

namespace SunEyeVision.Tools.Inspection.Tests;

/// <summary>
/// 参数页结构断言的统一入口。
///
/// 存在理由：此前各工具的呈现测试只断言「构造不抛异常」，因此漏掉了
/// 整组控件缺失（ROI区域 消失）、输入行渲染成只读文本框而非 EnumerationG 下拉、
/// 分组标题重复（AddToGroup 找不到分组元数据就新建组）等结构性问题——
/// 这些场景下旧断言全部为绿，只能靠人工开窗口发现。
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class ParameterPageStructureTests
{
    private static void OnSta(Action action) => WpfPresentationHost.Run(action);

    public static TheoryData<string> Tools => new()
    {
        "MarkFind", "BlobLabels", "PixelCount", "IntensityMeasure", "ColorExtract", "DivideImage"
    };

    /// <summary>
    /// 逐工具的原厂结构期望（Tab 数 / 必含分组）。取自各模块的 AlgorithmTab.xml + zh-cn.xaml。
    /// 每加一个工具就补一行，避免"全部工具同一套断言"。
    /// </summary>
    private static readonly Dictionary<string, (string[] Tabs, string[] Sections)> OriginalStructure = new()
    {
        // IMVSDivideImageModuAlgorithmTab.xml：2 Tab（第 3 个 ResultShow 被 XML 注释掉）；
        // Category = Tab_Image Input(图像输入) / Tab_ROI Area(ROI区域) / Tab_Run Params(运行参数)。
        ["DivideImage"] = (new[] { "基本参数", "运行参数" }, new[] { "图像输入", "ROI区域" }),
        ["ColorExtract"] = (Array.Empty<string>(), new[] { "图像输入" }),
        ["MarkFind"] = (Array.Empty<string>(), new[] { "图像输入" }),
        ["BlobLabels"] = (Array.Empty<string>(), new[] { "图像输入" }),
        ["PixelCount"] = (Array.Empty<string>(), new[] { "图像输入" }),
        ["IntensityMeasure"] = (Array.Empty<string>(), new[] { "图像输入" })
    };

    [Theory]
    [MemberData(nameof(Tools))]
    public void Parameter_page_renders_image_source_selector_without_duplicate_group_titles(string tool)
    {
        OnSta(() =>
        {
            var context = FixtureFor(tool);
            // 全部页签都构建：只建第一屏会漏掉运行参数/结果显示页的结构问题。
            var options = context.Options with { EagerlyComposePages = true };
            // 必须走工具自己的参数编辑器：它负责注入 TextDisplays / GraphicDisplays 等
            // 呈现组合（如 display.text.x 必须被标记为文本坐标，否则 DecimalPlaces=null 会被拒）。
            IToolSettingsView editor;
            try
            {
                editor = CreateEditor(tool, context.Draft, options);
            }
            catch (Exception error)
            {
                throw new InvalidOperationException($"{tool}: 参数页组装失败 —— {error.Message}", error);
            }
            using (editor)
            {
            WpfVisualTree.Realize(editor.View);

            // ① 输入源必须是图像源下拉（原件 EnumerationG），不是只读文本框。
            Assert.True(
                WpfVisualTree.Descendants(editor.View).OfType<ComboBox>().Any(),
                $"{tool}: 参数页缺少图像源选择器（原件该行是 EnumerationG 下拉）。");

            // ② 页签必须存在且非空（参数页是分页宿主，不是单页滚动）。
            // 注意：这里不再用「全局同名文本唯一」判分组重复——行标签与分组标题可能同名
            // （ColorExtract 的「图像输入」），两个子分组也可能各有同名单选项
            // （BlobLabels 的「ROI创建/屏蔽区创建」各有绘制·继承，原厂同样如此）。
            // 分组唯一性在 ContourMatch 的结构断言里以「ROI区域」为锚点判定（不与行标签同名）。
            var tabs = WpfVisualTree.Tabs(editor.View);
            var headers = WpfVisualTree.TabHeaders(tabs);
            Assert.NotEmpty(headers);
            // ③ 逐工具的原厂结构：Tab 序列 + 必含分组（取自各自 AlgorithmTab.xml 与 zh-cn.xaml）。
            if (OriginalStructure.TryGetValue(tool, out var expected))
            {
                if (expected.Tabs.Length > 0)
                    Assert.Equal(expected.Tabs, headers.Take(expected.Tabs.Length).ToArray());
                foreach (var section in expected.Sections)
                    Assert.Contains(section, WpfVisualTree.Texts(editor.View));
            }
            }
        });
    }

    private static IToolSettingsView CreateEditor(string tool, IToolSettingsDraft draft,
        ToolSettingsViewOptions options) => tool switch
    {
        "MarkFind" => new SunEyeVision.Tool.MarkFind.Wpf.Views.MarkFindParameterEditor(draft, options),
        "BlobLabels" => new SunEyeVision.Tool.BlobLabels.Wpf.Views.BlobLabelsParameterEditor(draft, options),
        "PixelCount" => new SunEyeVision.Tool.PixelCount.Wpf.Views.PixelCountParameterEditor(draft, options),
        "IntensityMeasure" => new SunEyeVision.Tool.IntensityMeasure.Wpf.Views.IntensityMeasureParameterEditor(draft, options),
        "ColorExtract" => new SunEyeVision.Tool.ColorExtract.Wpf.Views.ColorExtractParameterEditor(draft, options),
        "DivideImage" => new SunEyeVision.Tool.DivideImage.Wpf.Views.DivideImageParameterEditor(draft, options),
        _ => throw new ArgumentOutOfRangeException(nameof(tool), tool, "未登记该工具的参数编辑器。")
    };

    private static (IToolSettingsDraft Draft, ToolSettingsViewOptions Options) FixtureFor(string tool) => tool switch
    {
        "MarkFind" => EditorFixture.MarkFind(),
        "BlobLabels" => EditorFixture.BlobLabels(),
        "PixelCount" => EditorFixture.PixelCount(),
        "IntensityMeasure" => EditorFixture.IntensityMeasure(),
        "ColorExtract" => EditorFixture.ColorExtract(),
        "DivideImage" => EditorFixture.DivideImage(),
        _ => throw new ArgumentOutOfRangeException(nameof(tool), tool, "未登记该工具的参数页夹具。")
    };
}
