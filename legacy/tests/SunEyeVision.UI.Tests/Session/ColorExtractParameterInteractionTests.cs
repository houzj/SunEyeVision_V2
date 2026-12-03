using System.Windows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 颜色提取参数页与原件 <c>IMVSColorExtractModuAlgorithmTab.xml</c> 的对照回归：
/// 三个页签、ROI 创建/继承可切换（InheritWayGroup2 四模式）、位置修正联动 Assist 组、
/// 面积范围随「颜色面积判断」显隐。全部在真实节点会话里操作。
/// </summary>
[Collection("Editor commit UI")]
[Trait("Tool", "ColorExtract")]
public sealed class ColorExtractParameterInteractionTests
{
    [Fact]
    public void Parameter_page_keeps_the_three_original_tabs()
        => ParameterPageProbe.WithParameters("ColorExtract", session =>
            Assert.Equal(new[] { "基本参数", "运行参数", "结果显示" }, session.TabHeaders));

    [Fact]
    public void Roi_creation_switches_to_the_four_original_inheritance_modes()
        => ParameterPageProbe.WithParameters("ColorExtract", session =>
        {
            var creation = session.Row("roi-creation");
            Assert.Equal(0L, ((ConstantSetting)creation.Setting).Value);
            Assert.False(session.Row("roi-inheritance").IsVisible);

            session.AssertEditAccepted("roi-creation", 1L);

            var inherit = session.Row("roi-inheritance");
            Assert.True(inherit.IsVisible);
            // 原厂 InheritWayGroup2：按矩形区域 / 按矩形参数 / 按圆形区域 / 按圆形参数。
            Assert.Equal(4, ((FieldRowModel)inherit.Content).EnumEntrysA.Count);
            // 默认 0 = 按矩形区域 → 显示矩形来源行。
            Assert.True(session.Row("input.roi.rectangle").IsVisible);
            Assert.False(session.Row("input.roi.annulus").IsVisible);

            session.AssertEditAccepted("roi-inheritance", 2L);
            Assert.True(session.Row("input.roi.annulus").IsVisible);
        });

    /// <summary>
    /// 原厂 ResultShow 的分组顺序是 结果判断 → 图像显示 → 文本显示；
    /// 显示行的序号必须整体排在参数行之后，不能被自己的 0 起序号顶到前面。
    /// 图形组渲染成样式行（不是 <see cref="DeclaredFieldRow"/>），所以这里只核对
    /// 首行是结果判断、其余全是显示组行、且文本显示排在最后。
    /// </summary>
    [Fact]
    public void Result_page_lists_judgment_rows_before_display_groups()
        => ParameterPageProbe.WithParameters("ColorExtract", session =>
        {
            session.SelectPage(2);
            var ids = session.Rows.Select(row => row.FieldId).ToList();
            Assert.Equal("proc.area-limit-enabled", ids[0]);
            Assert.All(ids.Skip(1), id => Assert.StartsWith("display.", id));
            var firstText = ids.FindIndex(id => id.StartsWith("display.text.", StringComparison.Ordinal));
            Assert.True(firstText > 0, $"文本显示应在图像显示之后；实际顺序：{string.Join(",", ids)}");
            Assert.All(ids.Skip(firstText), id => Assert.StartsWith("display.text.", id));
        });

    /// <summary>
    /// 原厂运行参数模板（<c>paramusercontroldatatemplate.xaml:93</c>）在颜色空间与通道一之间
    /// 重挂了一份 RoiSelectControl，标签取条目 DisplayName（ColorAreaSelection = 颜色区域选择），
    /// 按钮按该条目的 ROISelection="Box" 过滤，因此只有矩形一个形状按钮。
    /// </summary>
    [Fact]
    public void Run_page_shows_the_color_area_selection_row()
        => ParameterPageProbe.WithParameters("ColorExtract", session =>
        {
            session.SelectPage(1);
            var row = UiRuntime.Visuals<NativeRoiShapeRow>(session.Window.Editor).SingleOrDefault()
                ?? throw new InvalidOperationException("运行参数页缺少「颜色区域选择」行。");
            Assert.Equal(new[] { "Box" }, row.DeclaredShapes);
            Assert.Single(UiRuntime.Visuals<System.Windows.Controls.Primitives.ToggleButton>(row));
            // 形状按钮必须真的套上原厂 RoiResources 的样式，否则只是空按钮。
            Assert.All(UiRuntime.Visuals<System.Windows.Controls.Primitives.ToggleButton>(row),
                button => Assert.NotNull(button.Style));
            // 原厂位置：颜色空间（第 0 行）之后、通道一（第 2 行）之前。
            var stack = Assert.IsAssignableFrom<System.Windows.Controls.Panel>(row.Parent);
            Assert.Equal(1, stack.Children.IndexOf(row));
        });

    [Fact]
    public void Unmigrated_shape_buttons_are_rejected_instead_of_dropped()
    {
        // 原厂 RoiSelectControl.xaml:23-83 有 20 个形状按钮，本方行模板只有 4 个
        // （NativeRoiShapeRow.cs:25-31）；声明里出现未迁移的形状必须报错，不能静默少画。
        NativeRoiShapeRow.ValidateDeclaredShapes(new[] { "Box", "SectorRing", "Sector", "Polygon", "OverSector", "UroBox", "LineBox", "SeqBox", "PolygonCaliper", "SectorCaliper", "CircleCaliper", "LineCaliper", "Point", "Line", "CircleMes" });
        var failure = Assert.Throws<NotSupportedException>(
            () => NativeRoiShapeRow.ValidateDeclaredShapes(new[] { "Box", "MatrixCircle" }));
        Assert.Contains("MatrixCircle", failure.Message);
        Assert.Contains("RoiSelectControl.xaml:23-83", failure.Message);
    }

    [Fact]
    public void Position_correction_toggles_and_reveals_the_assist_rows()
        => ParameterPageProbe.WithParameters("ColorExtract", session =>
        {
            Assert.Equal(false, ((ConstantSetting)session.Row("roi.position-correction").Setting).Value);

            session.AssertEditAccepted("roi.position-correction", true);

            Assert.Equal(true, ((ConstantSetting)session.Row("roi.position-correction").Setting).Value);
            Assert.True(session.Row("input.pose.mode").IsVisible);
        });
}
