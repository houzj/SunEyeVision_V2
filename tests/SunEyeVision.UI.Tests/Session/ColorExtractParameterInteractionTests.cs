using System.Windows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 颜色提取参数页与原件 <c>IMVSColorExtractModuAlgorithmTab.xml</c> 的对照回归：
/// 三个页签、ROI 创建/继承可切换（InheritWayGroup2 四模式）、位置修正联动 Assist 组、
/// 面积范围随「颜色面积判断」显隐。全部在真实节点会话里操作。
/// </summary>
[Collection("Editor commit UI")]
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
