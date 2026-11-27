using SunEyeVision.Plugin.Contracts;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 划片拆分参数页与原件 <c>IMVSDivideImageModuAlgorithmTab.xml</c> 的对照回归：
/// 页签只有基本参数/运行参数（ResultShow 在原件 :85-103 整段注释）、
/// ROI 创建可在绘制/继承之间切换、位置修正开关写入不被宿主校验拒绝。
/// 这些都在真实节点会话里装配与操作，结构断言无法替代。
/// </summary>
[Collection("Editor commit UI")]
public sealed class DivideImageParameterInteractionTests
{
    [Fact]
    public void Parameter_page_shows_only_the_two_original_tabs()
        => ParameterPageProbe.WithParameters("DivideImage", session =>
            Assert.Equal(new[] { "基本参数", "运行参数" }, session.TabHeaders));

    [Fact]
    public void Roi_creation_switches_between_draw_and_inherit()
        => ParameterPageProbe.WithParameters("DivideImage", session =>
        {
            var creation = session.Row("roi-creation");
            Assert.Equal(0L, ((ConstantSetting)creation.Setting).Value);
            Assert.False(session.Row("roi-inheritance").IsVisible);

            session.AssertEditAccepted("roi-creation", 1L);

            Assert.Equal(1L, ((ConstantSetting)session.Row("roi-creation").Setting).Value);
            Assert.True(session.Row("roi-inheritance").IsVisible);
            // 原厂继承方式 = 按区域（Group.xml InheritWayGroup CurValue=0）时显示区域来源行。
            Assert.True(session.Row("input.roi.rectangle").IsVisible);
        });

    [Fact]
    public void Position_correction_toggles_and_reveals_the_assist_rows()
        => ParameterPageProbe.WithParameters("DivideImage", session =>
        {
            Assert.Equal(false, ((ConstantSetting)session.Row("roi.position-correction").Setting).Value);

            session.AssertEditAccepted("roi.position-correction", true);

            Assert.Equal(true, ((ConstantSetting)session.Row("roi.position-correction").Setting).Value);
            // 原厂 AssistGroup（Group.xml Assist0）为 True 时显示选择方式与基准点/运行点。
            Assert.True(session.Row("input.pose.mode").IsVisible);
        });
}
