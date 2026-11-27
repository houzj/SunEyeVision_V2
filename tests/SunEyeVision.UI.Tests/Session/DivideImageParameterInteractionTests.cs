using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 划片拆分参数页与原件 <c>IMVSDivideImageModuAlgorithmTab.xml</c> 的对照回归：
/// 页签只有基本参数/运行参数（ResultShow 在原件 :85-103 整段注释）、
/// ROI 创建可在绘制/继承之间切换、位置修正开关写入不被宿主校验拒绝。
/// 这些都在真实节点会话里装配与操作，结构断言无法替代。
/// </summary>
[Collection("Editor commit UI")]
[Trait("Tool", "DivideImage")]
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
    public void Run_parameters_expose_the_original_binding_entry()
        => ParameterPageProbe.WithParameters("DivideImage", session =>
        {
            session.SelectPage(1);
            foreach (var id in new[] { "proc.num-x", "proc.num-y", "proc.overlap-rate-x", "proc.overlap-rate-y" })
            {
                var row = session.Row(id);
                // 原厂运行参数行带订阅入口（Category 未标 SubscribeVisible="False"）：
                // 行模型必须挂上引用会话，模板才会渲染绑定按钮。
                Assert.NotNull(Assert.IsType<FieldRowModel>(row.Content).ReferenceDataA);
            }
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
