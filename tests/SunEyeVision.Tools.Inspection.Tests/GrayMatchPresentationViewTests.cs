using System.Runtime.Versioning;
using SunEyeVision.Tool.GrayMatch.Runtime;
using SunEyeVision.Tool.GrayMatch.Wpf.Views;
using SunEyeVision.Tools.Inspection.Tests.Fixtures;
using Xunit;

namespace SunEyeVision.Tools.Inspection.Tests;

/// <summary>
/// 呈现层契约的端到端验证：参数页必须能按正式声明组装（输入区、图形分组完整消费、文本坐标注册），
/// 且 `EagerlyComposePages` 打开时**全部页签**（模板参数 / 运行参数 / 结果显示）都能构建；
/// 结果页必须能用正式输出声明构建。历史上这几类缺一项都会在宿主里抛异常导致参数页组装失败。
/// </summary>
[SupportedOSPlatform("windows")]
public sealed class GrayMatchPresentationViewTests
{
    private static void OnSta(Action action) => WpfPresentationHost.Run(action);

    [Fact]
    public void Parameter_view_binds_the_formal_draft_without_throwing()
    {
        OnSta(() =>
        {
            var context = EditorFixture.GrayMatch();
            var editor = new GrayMatchParameterEditor(context.Draft, context.Options);
            try
            {
                Assert.True(editor.ReadyTask.IsCompleted);
                Assert.NotNull(editor.View);
                Assert.False(editor.HasInvalidInput);
            }
            finally
            {
                editor.Dispose();
            }
        });
    }

    /// <summary>
    /// 参数页 UI 结构必须与原厂 IMVSGrayMatchModuAlgorithmTab.xml 一致。
    /// 旧断言只查「构造不抛异常」，漏掉整组缺失、控件类型退化、分组标题重复。
    /// </summary>
    [Fact]
    public void Parameter_view_structure_matches_original_categories()
    {
        OnSta(() =>
        {
            var context = EditorFixture.GrayMatch();
            var editor = new GrayMatchParameterEditor(context.Draft, context.Options);
            try
            {
                WpfVisualTree.Realize(editor.View);
                var tabs = WpfVisualTree.Tabs(editor.View);
                // 原件 4 个 Tab：Basic Params / Gray Scale Template / Run Params / ResultShow。
                Assert.Equal(4, tabs.Items.Count);
                Assert.Equal(new[] { "基本参数", "灰度模板", "运行参数", "结果显示" },
                    WpfVisualTree.TabHeaders(tabs));
                // 输入源必须是图像源下拉（原件 EnumerationG），不是只读文本框。
                Assert.True(WpfVisualTree.Descendants(editor.View).OfType<System.Windows.Controls.ComboBox>().Any(),
                    "参数页缺少图像源选择器（原件该行是 EnumerationG 下拉）。");
                // 分组标题不得重复：组装层找不到分组元数据会新建组，标题会重复渲染。
                Assert.Equal(1, WpfVisualTree.CountText(editor.View, "灰度模板"));
            }
            finally
            {
                editor.Dispose();
            }
        });
    }

    [Fact]
    public void Parameter_view_composes_every_page_when_all_pages_are_requested()
    {
        OnSta(() =>
        {
            var context = EditorFixture.GrayMatch();
            var options = context.Options with { EagerlyComposePages = true };
            var editor = new GrayMatchParameterEditor(context.Draft, options);
            try
            {
                Assert.True(editor.ReadyTask.IsCompleted);
                Assert.NotNull(editor.View);
            }
            finally
            {
                editor.Dispose();
            }
        });
    }

    [Fact]
    public void Result_view_builds_from_the_formal_output_declaration()
    {
        OnSta(() =>
        {
            var tool = new GrayMatchTool();
            var view = new GrayMatchResultView(tool.ResultSchema, tool.ResultProjection);
            try
            {
                Assert.NotNull(view.View);
                Assert.NotEmpty(view.Sources);
            }
            finally
            {
                view.Dispose();
            }
        });
    }
}
