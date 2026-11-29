using System.Windows.Media;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Display;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.RenderInterface;
using SunEyeVision.Plugin.Wpf.Presenters.Display;
using Xunit;
using LineGeometry = SunEyeVision.Plugin.Contracts.LineGeometry;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 贯穿线接入绘制层：原厂 Through Line（IMVSLineFindModuDisplay.xml:34/48）靠 IsThroughLine
/// 由 <c>LineShape.CalBoderPoint</c> 延长到图像边界（HikImageView.xaml.cs:3439-3455）。
/// 这里只验适配层把标记送到 ILine，视觉延长由既有 LineShape 端口负责。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ThroughLineRenderingTests
{
    private static readonly CoordinateFrame Coordinates = new("image:input", CoordinateDomain.Image, CoordinateUnit.Pixel);
    private static readonly ImageFrameAddress Frame = new(Guid.NewGuid(), "source");
    private static readonly NativeResultFrameReceipt Receipt = new(Guid.NewGuid(), 1, Frame, Coordinates);

    private static object[] Project(NativeGeometryOverlay overlay)
        => NativeShapeProjection.Geometry(Receipt, new[] { overlay }, 10000, 1000000, () => true).Items;

    [Fact]
    public void An_overlay_marked_as_through_line_reaches_the_renderer_as_an_extending_line()
    {
        var overlay = new NativeGeometryOverlay(Frame, new LineGeometry(Coordinates, new Point2(1, 2), new Point2(30, 40)),
            Colors.Lime, 2, 1, ThroughLine: true);
        var line = Assert.IsAssignableFrom<ILine>(Assert.Single(Project(overlay)));
        Assert.True(line.IsThroughLine);
    }

    [Fact]
    public void An_ordinary_line_overlay_stays_between_its_own_endpoints()
    {
        var overlay = new NativeGeometryOverlay(Frame, new LineGeometry(Coordinates, new Point2(1, 2), new Point2(30, 40)),
            Colors.Lime, 2, 1);
        var line = Assert.IsAssignableFrom<ILine>(Assert.Single(Project(overlay)));
        Assert.False(line.IsThroughLine);
    }

    [Fact]
    public void A_through_line_flag_on_a_non_line_geometry_is_rejected()
    {
        var overlay = new NativeGeometryOverlay(Frame, new CircleGeometry(Coordinates, new Point2(5, 5), 3),
            Colors.Lime, 2, 1, ThroughLine: true);
        var error = Assert.Throws<ArgumentException>(() => Project(overlay));
        Assert.Equal("贯穿线只支持直线几何。", error.Message);
    }
}
