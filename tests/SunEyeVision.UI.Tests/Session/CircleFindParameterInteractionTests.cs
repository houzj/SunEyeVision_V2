using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 圆查找参数页与原件 <c>IMVSCircleFindModuAlgorithmTab.xml</c> 的对照回归：
/// 三页签（基本参数 / 运行参数 / 结果显示）、ROI 形状白名单与四档继承、
/// 位置修正三件套、底部「高级参数」折叠与初定位条件行。
/// 证据见 <c>docs/07-工具逆向/圆查找与直线查找-卡尺迁移原厂取证-20261129-043057.html</c> 第 13 节。
/// 结构断言证明不了控件点得动，这里全部在真实节点会话里装配与操作。
/// </summary>
[Collection("Editor commit UI")]
[Trait("Tool", "CircleFind")]
public sealed class CircleFindParameterInteractionTests
{
    [Fact]
    public void Parameter_page_shows_the_three_original_tabs()
        => ParameterPageProbe.WithParameters("CircleFind", session =>
            Assert.Equal(new[] { "基本参数", "运行参数", "结果显示" }, session.TabHeaders));

    [Fact]
    public void Basic_page_hosts_the_roi_node_with_the_original_four_inheritance_modes()
        => ParameterPageProbe.WithParameters("CircleFind", session =>
        {
            Assert.True(session.Row("RoiType").IsVisible);
            Assert.Equal(0L, ((ConstantSetting)session.Row("roi-creation").Setting).Value);

            // 原厂 InheritWayGroup2 四档：切到「继承」后第 4 档 = 按圆形参数，只出圆形参数行。
            session.AssertEditAccepted("roi-creation", 1L);
            Assert.True(session.Row("roi-inheritance").IsVisible);
            session.AssertEditAccepted("roi-inheritance", 3L);
            Assert.True(session.Row("input.roi.annulus.center-x").IsVisible);
            // 切回第 2 档「按矩形参数」只出矩形参数行。
            session.AssertEditAccepted("roi-inheritance", 1L);
            Assert.True(session.Row("input.roi.rectangle.center-x").IsVisible);
        });

    [Fact]
    public void Circle_roi_keeps_the_full_screen_button()
        => ParameterPageProbe.WithParameters("CircleFind", session =>
        {
            // 原厂 FullScreenEnable=True：整图按钮出现在形状行（13.2 实机第一枚）。
            var editors = UiRuntime.Visuals<NativeRoiEditor>(session.Window.Editor).ToArray();
            Assert.NotEmpty(editors);
            Assert.Contains(editors, editor => editor.AllowUnboundFullDomain);
        });


    [Fact]
    public void Caliper_count_row_edits_are_accepted_with_the_geometry_binding_wired()
        => ParameterPageProbe.WithParameters("CircleFind", session =>
        {
            session.SelectPage(1);
            // 卡尺数量行已接几何双向口：无卡尺几何时只落行值，不得抛错。
            session.AssertEditAccepted("rad-num", 12L);
            Assert.Equal(12L, ((ConstantSetting)session.Row("rad-num").Setting).Value);
        });

    [Fact]
    public void Position_correction_toggles_and_reveals_the_assist_rows()
        => ParameterPageProbe.WithParameters("CircleFind", session =>
        {
            Assert.Equal(false, ((ConstantSetting)session.Row("roi.position-correction").Setting).Value);
            session.AssertEditAccepted("roi.position-correction", true);
            Assert.True(session.Row("input.pose.mode").IsVisible);
            Assert.True(session.Row("input.pose.information").IsVisible);
        });

    [Fact]
    public void Advanced_rows_are_collapsed_until_the_original_expand_is_opened()
        => ParameterPageProbe.WithParameters("CircleFind", session =>
        {
            session.Window.Height = 1600;
            session.Window.Width = 1000;
            session.SelectPage(1);
            // 原厂 Expand 默认折叠（RuntimeEditorProductionProbe 同一口径）。
            var expand = UiRuntime.Visuals<NativeAdvancedPresenter>(session.Window.Editor).Single();
            Assert.False(expand.IsExpanded);

            expand.IsExpanded = true;
            session.Reload();
            Assert.True(session.Row("reject-dist").IsVisible);
            Assert.True(session.Row("pro-length").IsVisible);
            Assert.True(session.Row("init-type").IsVisible);
            Assert.True(session.Row("fit-fun").IsVisible);
        });

    [Fact]
    public void Coarse_detect_reveals_the_two_ccd_rows()
        => ParameterPageProbe.WithParameters("CircleFind", session =>
        {
            session.Window.Height = 1600;
            session.Window.Width = 1000;
            session.SelectPage(1);
            session.AssertEditAccepted("coarse-detect", true);
            Assert.True(session.Row("ccd-sample-scale").IsVisible);
            Assert.True(session.Row("ccd-circle-thresh").IsVisible);
        });
}
