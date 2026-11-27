using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 像素统计参数页与原件 <c>IMVSPixelCountModuVA</c> 的对照回归（注意是 VA 模块：
/// ToolItemInfo 无 isVisible=false；非 VA 的 IMVSPixelCountModu 在工具箱里是隐藏的）。
/// 页签三个、运行参数是区间列表面板、判定开关与 ROI 组可操作。
/// </summary>
[Collection("Editor commit UI")]
public sealed class PixelCountParameterInteractionTests
{
    [Fact]
    public void Parameter_page_keeps_the_three_original_tabs()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
            Assert.Equal(new[] { "基本参数", "运行参数", "结果显示" }, session.TabHeaders));

    [Fact]
    public void Run_page_exposes_the_range_list_count_row()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            session.SelectPage(1);
            // 原厂 Tab_Run Params 是 TabType=1 面板，内容为 PixelModuRangeConfigList（区间数量 + 区间行）。
            var count = session.Row("range.count");
            Assert.Equal(1L, ((ConstantSetting)count.Setting).Value);
        });

    [Fact]
    public void Judge_switches_toggle_without_validation_errors()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            session.SelectPage(2);
            Assert.Equal(false, ((ConstantSetting)session.Row("limit.count.enabled").Setting).Value);
            session.AssertEditAccepted("limit.count.enabled", true);
            Assert.Equal(true, ((ConstantSetting)session.Row("limit.count.enabled").Setting).Value);

            Assert.Equal(false, ((ConstantSetting)session.Row("limit.ratio.enabled").Setting).Value);
            session.AssertEditAccepted("limit.ratio.enabled", true);
            Assert.Equal(true, ((ConstantSetting)session.Row("limit.ratio.enabled").Setting).Value);
        });

    [Fact]
    public void Roi_creation_switches_to_the_four_original_inheritance_modes()
        => ParameterPageProbe.WithParameters("PixelCount", session =>
        {
            Assert.Equal(0L, ((ConstantSetting)session.Row("roi-creation").Setting).Value);
            session.AssertEditAccepted("roi-creation", 1L);

            var inherit = session.Row("roi-inheritance");
            Assert.True(inherit.IsVisible);
            // 原厂 InheritWayGroup2：按矩形区域 / 按矩形参数 / 按圆形区域 / 按圆形参数。
            Assert.Equal(4, ((FieldRowModel)inherit.Content).EnumEntrysA.Count);
            Assert.True(session.Row("input.roi.rectangle").IsVisible);
        });
}
