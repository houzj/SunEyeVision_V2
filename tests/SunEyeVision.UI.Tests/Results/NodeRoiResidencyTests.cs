using System.Collections;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Regions;
using SunEyeVision.Plugin.Wpf.Regions;
using Xunit;

namespace SunEyeVision.UI.Tests.Results;

/// <summary>节点级常驻 ROI 的契约测试：常驻投影无会话、字段独占、形状合法。</summary>
public sealed class NodeRoiResidencyTests
{
    private static RoiEditItem RectItem(string name = "搜索区")
        => new(RoiDocumentValue.Inspection, Guid.NewGuid(), name,
            new RecordValue(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
            {
                ["kind"] = "rectangle",
                ["center"] = RoiDocumentValue.Point(10, 10),
                ["width"] = 20d, ["height"] = 20d, ["angle-degrees"] = 0d
            }), true, true);

    [Fact]
    public void Resident_projection_exists_without_session()
    {
        var projection = NativeRoiProjection.CreateResident(RectItem(), 64, 64);
        Assert.Equal(RoiDocumentValue.Inspection, projection.Group);
        Assert.True(projection.Enabled);
        Assert.True(projection.Visible);
        // 无会话时命令不可执行；常驻对象只负责显示，编辑需临时挂载会话。
        Assert.False(projection.DataChangedCommand.CanExecute(null));
    }

    [Fact]
    public void Over_sector_keeps_min_radius_and_angle_range()
    {
        // 原厂 OverSectorROI.cs:273-288：半径=拖拽距离、AngleRange=90°、IsClockwise 默认 false。
        var geometry = RoiGeometryEditing.Create("over-sector", new Point2(10, 10), new Point2(40, 10));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "超扇形", geometry, true, true);
        var projection = Assert.IsType<NativeOverSectorRoiProjection>(NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(30d / 64, projection.Radius, 6);
        Assert.Equal(0d, projection.MinRadius, 6);
        Assert.Equal(Math.PI / 2, projection.AngleRange, 6);
        Assert.False(projection.IsClockwise);
        Assert.Equal("over-sector", projection.Prepare().Get<string>("kind"));
    }

    [Fact]
    public void Rect_variants_use_rect_geometry()
    {
        // 原厂 IUroRectROI/ILineRectROI/ISeqRectROI 都是矩形语义。
        foreach (var kind in new[] { "uro-box", "line-box", "seq-box" })
        {
            var geometry = RoiGeometryEditing.Create(kind, new Point2(2, 4), new Point2(22, 14));
            var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), kind, geometry, true, true);
            var projection = Assert.IsType<NativeRectVariantRoiProjection>(NativeRoiProjection.CreateResident(item, 64, 64));
            Assert.Equal(20d, projection.Width, 6);
            Assert.Equal(10d, projection.Height, 6);
            Assert.Equal(kind, projection.Prepare().Get<string>("kind"));
        }
    }

    [Fact]
    public void Polygon_caliper_uses_rect_geometry()
    {
        // 原厂 IPolygonCaliperROI : IRectROI，没有额外卡尺参数。
        var geometry = RoiGeometryEditing.Create("polygon-caliper", new Point2(2, 4), new Point2(22, 14));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "多边形卡尺", geometry, true, true);
        var projection = Assert.IsType<NativePolygonCaliperRoiProjection>(NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(20d, projection.Width, 6);
        Assert.Equal(10d, projection.Height, 6);
        var prepared = projection.Prepare();
        Assert.Equal("polygon-caliper", prepared.Get<string>("kind"));
    }

    [Fact]
    public void Sector_caliper_keeps_endpoints_radius_and_defaults()
    {
        // 原厂 SectorCaliperROI.cs:430-450：半径=拖拽距离，数量6、高=半径/4、宽5。
        var geometry = RoiGeometryEditing.Create("sector-caliper", new Point2(10, 10), new Point2(40, 10));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "扇区卡尺", geometry, true, true);
        var projection = Assert.IsType<NativeSectorCaliperRoiProjection>(NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(6u, projection.CaliperNum);
        Assert.Equal(30d / 64, projection.Radius, 6);
        Assert.False(projection.IsLargeArc);
        Assert.False(projection.IsClockwise);
        var prepared = projection.Prepare();
        Assert.Equal("sector-caliper", prepared.Get<string>("kind"));
        Assert.Equal(30d, prepared.Get<double>("radius"), 6);
    }

    [Fact]
    public void Circle_caliper_uses_original_defaults()
    {
        // 原厂 CircleCaliperROI.cs:249-260：数量 30、高=半径/3、宽=5。
        var geometry = RoiGeometryEditing.Create("circle-caliper", new Point2(10, 10), new Point2(40, 10));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "圆卡尺", geometry, true, true);
        var projection = Assert.IsType<NativeCircleCaliperRoiProjection>(NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(30u, projection.CaliperNum);
        Assert.Equal(5d, projection.CaliperWidth, 6);
        Assert.Equal(30d / 64, projection.Radius, 6);
        var prepared = projection.Prepare();
        Assert.Equal("circle-caliper", prepared.Get<string>("kind"));
        Assert.Equal(30L, prepared.Get<long>("caliper-num"));
    }

    [Fact]
    public void Line_caliper_keeps_endpoints_and_default_caliper_fields()
    {
        // 原厂 LineCaliperROI.cs:15-19,251：宽默认5、高最小3、数量6。
        var geometry = RoiGeometryEditing.Create("line-caliper", new Point2(5, 5), new Point2(25, 5));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "卡尺", geometry, true, true);
        var projection = Assert.IsType<NativeLineCaliperRoiProjection>(NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(new System.Windows.Point(5d / 64, 5d / 64), projection.StartPoint);
        Assert.Equal(new System.Windows.Point(25d / 64, 5d / 64), projection.EndPoint);
        Assert.Equal(5d, projection.CaliperWidth, 6);
        Assert.Equal(6u, projection.CaliperNum);
        var prepared = projection.Prepare();
        Assert.Equal("line-caliper", prepared.Get<string>("kind"));
        Assert.Equal(5d, prepared.Get<double>("caliper-width"), 6);
    }

    [Fact]
    public void Point_uses_the_single_center_geometry()
    {
        // 原厂 ROIPoint.cs:5-27：只有归一化 X/Y；不得引入半径或方向。
        var geometry = RoiGeometryEditing.Create("point", new Point2(7, 9), new Point2(7, 9));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "点", geometry, true, true);

        var projection = Assert.IsType<NativePointRoiProjection>(
            NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(new System.Windows.Point(7d / 64, 9d / 64), projection.CenterPoint);
        var prepared = projection.Prepare();
        Assert.Equal("point", prepared.Get<string>("kind"));
        Assert.Equal(new Point2(7, 9), RoiGeometryEditing.Center(prepared));
    }

    [Fact]
    public void Line_uses_original_endpoint_geometry()
    {
        // 原厂 ROILine.cs:5-31 的 StartX/Y/EndX/Y 是权威几何，不能从方向反推。
        var geometry = RoiGeometryEditing.Create("line", new Point2(4, 6), new Point2(20, 30));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "直线", geometry, true, true);

        var projection = Assert.IsType<NativeLineRoiProjection>(
            NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(new System.Windows.Point(4d / 64, 6d / 64), projection.StartPoint);
        Assert.Equal(new System.Windows.Point(20d / 64, 30d / 64), projection.EndPoint);

        var prepared = projection.Prepare();
        var (start, end) = RoiGeometryEditing.Line(prepared);
        Assert.Equal(new Point2(4, 6), start);
        Assert.Equal(new Point2(20, 30), end);
        Assert.Equal("line", prepared.Get<string>("kind"));
    }

    [Fact]
    public void Circle_measurement_uses_its_own_resident_projection()
    {
        // 原厂 CircleMes 是单半径圆（CircleMesROI.cs / ICircleMesROI），不能落回圆环投影。
        var geometry = RoiGeometryEditing.Create("circle", new Point2(10, 10), new Point2(30, 10));
        var item = new RoiEditItem(RoiDocumentValue.Inspection, Guid.NewGuid(), "圆测量", geometry, true, true);

        var projection = Assert.IsType<NativeCircleMesRoiProjection>(
            NativeRoiProjection.CreateResident(item, 64, 64));
        Assert.Equal(20d / 64, projection.Radius, 6);
        Assert.Equal(new System.Windows.Point(10d / 64, 10d / 64), projection.CenterPoint);

        // 常驻投影无会话，不能暂存编辑；只验证几何原样往返。
        var prepared = projection.Prepare();
        Assert.Equal("circle", prepared.Get<string>("kind"));
        Assert.Equal(20d, prepared.Get<double>("radius"), 6);
    }

    [Fact]
    public void Resident_projection_rejects_invalid_dimensions()
    {
        Assert.Throws<ArgumentException>(() => NativeRoiProjection.CreateResident(RectItem(), 0, 64));
        Assert.Throws<ArgumentException>(() => NativeRoiProjection.CreateResident(RectItem(), 64, -1));
    }

    [Fact]
    public void Resident_projection_keeps_identity_across_two_instances()
    {
        var item = RectItem();
        var first = NativeRoiProjection.CreateResident(item, 64, 64);
        var second = NativeRoiProjection.CreateResident(item, 64, 64);
        Assert.Equal(first.Id, second.Id);
        Assert.Equal(first.Group, second.Group);
        // 节点级服务按组与身份复用投影；形状内容不变时身份稳定。
        Assert.Equal(first.Kind, second.Kind);
    }
}
