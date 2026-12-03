using SunEyeVision.Plugin.Contracts;
using Xunit;

namespace SunEyeVision.Plugin.SDK.Tests;

/// <summary>
/// 卡尺框排布契约：显示层与执行层必须用同一份“沿基线均分 N 个旋转矩形”的算法。
/// 证据见 <see cref="RoiCaliperBoxes"/> 的类型注释（LineCaliperROI.cs:483-519、CircleCaliperROI.cs:530-556）。
/// </summary>
public sealed class RoiCaliperBoxesTests
{
    [Fact]
    public void Line_calipers_are_evenly_spaced_and_keep_the_baseline_angle()
    {
        var boxes = RoiCaliperBoxes.Line(new Point2(0, 0), new Point2(100, 0), 5, 10, 4);

        Assert.Equal(4, boxes.Count);
        Assert.Equal(new[] { 20d, 40d, 60d, 80d }, boxes.Select(box => box.CenterX).ToArray());
        Assert.All(boxes, box =>
        {
            Assert.Equal(0d, box.CenterY);
            Assert.Equal(0d, box.AngleDegrees, 6);
            Assert.Equal(5d, box.Width);
            Assert.Equal(10d, box.Height);
        });
    }

    [Fact]
    public void Line_calipers_follow_a_diagonal_baseline()
    {
        var boxes = RoiCaliperBoxes.Line(new Point2(0, 0), new Point2(10, 10), 5, 3, 1);

        var box = Assert.Single(boxes);
        Assert.Equal(5d, box.CenterX, 6);
        Assert.Equal(5d, box.CenterY, 6);
        Assert.Equal(45d, box.AngleDegrees, 6);
    }

    [Fact]
    public void Circle_calipers_start_at_half_a_step_and_lie_on_the_arc()
    {
        var boxes = RoiCaliperBoxes.Circle(new Point2(0, 0), 10, 0, 2 * Math.PI, 5, 4, 4);

        Assert.Equal(4, boxes.Count);
        var angles = boxes.Select(box =>
        {
            var angle = Math.Atan2(box.CenterY, box.CenterX) * 180 / Math.PI;
            return angle < 0 ? angle + 360 : angle;
        }).ToArray();
        // 原厂第一格从半步起算：45°、135°、225°、315°。
        Assert.Equal(45d, angles[0], 6);
        Assert.Equal(135d, angles[1], 6);
        Assert.Equal(225d, angles[2], 6);
        Assert.Equal(315d, angles[3], 6);
        Assert.All(boxes, box => Assert.Equal(10d, Math.Sqrt(box.CenterX * box.CenterX + box.CenterY * box.CenterY), 6));
        Assert.All(boxes, box => Assert.True(Math.Abs(box.AngleDegrees) <= 360));
    }

    [Fact]
    public void Sector_calipers_only_cover_the_declared_sweep()
    {
        var boxes = RoiCaliperBoxes.Sector(new Point2(50, 50), 10, 0, Math.PI / 2, 5, 4, 2);

        Assert.Equal(2, boxes.Count);
        Assert.All(boxes, box =>
        {
            Assert.True(box.CenterX >= 50 - 1e-9);
            Assert.True(box.CenterY >= 50 - 1e-9);
        });
    }

    [Theory]
    [InlineData(0, 5, 3)]
    [InlineData(1, 0.5, 3)]
    [InlineData(1, 5, 2)]
    public void Declared_limits_are_enforced(int count, double width, double height)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            RoiCaliperBoxes.Line(new Point2(0, 0), new Point2(10, 0), width, height, count));
    }

    [Fact]
    public void Degenerate_baseline_is_rejected()
    {
        Assert.Throws<ArgumentException>(() =>
            RoiCaliperBoxes.Line(new Point2(5, 5), new Point2(5, 5), 5, 4, 3));
        Assert.Throws<ArgumentException>(() =>
            RoiCaliperBoxes.Circle(new Point2(0, 0), 0, 0, Math.PI, 5, 4, 3));
    }
}
