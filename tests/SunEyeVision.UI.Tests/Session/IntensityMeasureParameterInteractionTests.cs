using SunEyeVision.Plugin.Contracts;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 亮度测量参数页与原件 <c>IMVSIntensityMeasureModuAlgorithmTab.xml</c> 的对照回归：
/// 两个页签（基本参数 / 结果显示）、ROI 继承四档（<c>InheritWayGroup2</c>）、
/// <c>InputMaskImageGroup</c> 的区域类型=图像类型时隐藏位置修正行并显示掩膜图像行。
/// 结构断言证明不了控件点得动，这里全部在真实节点会话里装配与操作。
/// </summary>
[Collection("Editor commit UI")]
[Trait("Tool", "IntensityMeasure")]
public sealed class IntensityMeasureParameterInteractionTests
{
    [Fact]
    public void Parameter_page_shows_the_two_original_tabs()
        => ParameterPageProbe.WithParameters("IntensityMeasure", session =>
            Assert.Equal(new[] { "基本参数", "结果显示" }, session.TabHeaders));

    [Fact]
    public void Roi_inheritance_offers_the_original_four_modes()
        => ParameterPageProbe.WithParameters("IntensityMeasure", session =>
        {
            Assert.Equal(0L, ((ConstantSetting)session.Row("roi-creation").Setting).Value);
            session.AssertEditAccepted("roi-creation", 1L);
            Assert.True(session.Row("roi-inheritance").IsVisible);

            // 第 4 档 = 按圆形参数（Group.xml:1308-1333 的 0x3）：只出圆形参数行。
            session.AssertEditAccepted("roi-inheritance", 3L);
            var row = session.Row("input.roi.annulus.center-x");
            Assert.True(row.IsVisible);
        });

    [Fact]
    public void Image_area_type_hides_the_position_correction_row_and_shows_the_mask_image()
        => ParameterPageProbe.WithParameters("IntensityMeasure", session =>
        {
            // 原厂 InputMaskImageGroup：ROIAreaType=1（图像类型）时显示 MaskImage、
            // 隐藏 RoiSelect/ExternRoiSelect/Assist0（Group.xml:2640-2673）。
            session.AssertEditAccepted("input.roi.area-type", 1L);
            Assert.False(session.Row("roi.position-correction").IsVisible);
            Assert.True(session.Row("input.roi.mask-image").IsVisible);
        });

    [Fact]
    public void Position_correction_toggles_and_reveals_the_assist_rows()
        => ParameterPageProbe.WithParameters("IntensityMeasure", session =>
        {
            Assert.Equal(false, ((ConstantSetting)session.Row("roi.position-correction").Setting).Value);
            session.AssertEditAccepted("roi.position-correction", true);
            Assert.True(session.Row("input.pose.mode").IsVisible);
        });
}
