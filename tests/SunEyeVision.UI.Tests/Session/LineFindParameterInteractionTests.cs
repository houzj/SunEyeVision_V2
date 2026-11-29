using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 直线查找参数页与原件 <c>IMVSLineFindModuAlgorithmTab.xml</c> 的对照回归：
/// 三页签、只有直线卡尺且无「整图」按钮（FullScreenEnable=False）、继承只有两档、
/// 位置修正三件套、高级折叠 5 行（角度拟合约束）与其条件行。
/// 证据见 <c>docs/07-工具逆向/圆查找与直线查找-卡尺迁移原厂取证-20261129-043057.html</c> 第 13 节。
/// </summary>
[Collection("Editor commit UI")]
[Trait("Tool", "LineFind")]
public sealed class LineFindParameterInteractionTests
{
    [Fact]
    public void Parameter_page_shows_the_three_original_tabs()
        => ParameterPageProbe.WithParameters("LineFind", session =>
            Assert.Equal(new[] { "基本参数", "运行参数", "结果显示" }, session.TabHeaders));

    [Fact]
    public void Roi_node_is_the_line_caliper_without_the_full_screen_button()
        => ParameterPageProbe.WithParameters("LineFind", session =>
        {
            Assert.True(session.Row("RoiType").IsVisible);
            // FullScreenEnable=False：两个 ROI 编辑宿主都不提供「整图」（13.3 实机无整图按钮）。
            var editors = UiRuntime.Visuals<NativeRoiEditor>(session.Window.Editor).ToArray();
            Assert.NotEmpty(editors);
            Assert.All(editors, editor => Assert.False(editor.AllowUnboundFullDomain));
        });

    [Fact]
    public void Inheritance_offers_only_the_two_original_modes()
        => ParameterPageProbe.WithParameters("LineFind", session =>
        {
            session.AssertEditAccepted("roi-creation", 1L);
            Assert.True(session.Row("roi-inheritance").IsVisible);
            session.AssertEditAccepted("roi-inheritance", 1L);
            Assert.True(session.Row("input.roi.rectangle.center-x").IsVisible);
            // 两档里没有圆形继承：圆形参数行不出现。
            Assert.Throws<InvalidOperationException>(() => session.Row("input.roi.annulus.center-x"));
        });


    [Fact]
    public void Caliper_count_row_edits_are_accepted_with_the_geometry_binding_wired()
        => ParameterPageProbe.WithParameters("LineFind", session =>
        {
            session.SelectPage(1);
            session.AssertEditAccepted("ray-num", 9L);
            Assert.Equal(9L, ((ConstantSetting)session.Row("ray-num").Setting).Value);
        });

    [Fact]
    public void Position_correction_toggles_and_reveals_the_assist_rows()
        => ParameterPageProbe.WithParameters("LineFind", session =>
        {
            session.AssertEditAccepted("roi.position-correction", true);
            Assert.True(session.Row("input.pose.mode").IsVisible);
            Assert.True(session.Row("input.pose.information").IsVisible);
        });

    [Fact]
    public void Advanced_fold_holds_five_rows_and_the_angle_constraint_reveals_its_two_rows()
        => ParameterPageProbe.WithParameters("LineFind", session =>
        {
            session.Window.Height = 1600;
            session.Window.Width = 1000;
            session.SelectPage(1);
            var expand = UiRuntime.Visuals<NativeAdvancedPresenter>(session.Window.Editor).Single();
            Assert.False(expand.IsExpanded);

            expand.IsExpanded = true;
            session.Reload();
            Assert.True(session.Row("reject-dist").IsVisible);
            Assert.True(session.Row("region-width").IsVisible);
            Assert.True(session.Row("init-type").IsVisible);
            Assert.True(session.Row("fit-fun").IsVisible);
            Assert.True(session.Row("line-angle-enable").IsVisible);

            // 角度拟合约束打开后才出现期望直线角度与直线角度容忍范围。
            session.AssertEditAccepted("line-angle-enable", true);
            Assert.True(session.Row("expect-angle").IsVisible);
            Assert.True(session.Row("rotate-tolerance").IsVisible);
        });
}
