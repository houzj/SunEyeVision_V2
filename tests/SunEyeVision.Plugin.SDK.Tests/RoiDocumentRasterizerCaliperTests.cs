using HalconDotNet;
using SunEyeVision.HalAdapter;
using SunEyeVision.Plugin.Contracts;
using Xunit;

namespace SunEyeVision.Plugin.SDK.Tests;

/// <summary>
/// 执行端卡尺栅格化：ROI 文档里的卡尺形状必须按契约层 <see cref="RoiCaliperBoxes"/> 的排布
/// 逐框求并集（证据：<c>LineCaliperROI.cs:483-519</c>、<c>CircleCaliperROI.cs:530-556</c>，
/// 见 <c>RoiCaliperBoxes</c> 的类型注释）。用例只断言框数与几何量，不对任何算法数值与原厂逐值比对。
/// </summary>
public sealed class RoiDocumentRasterizerCaliperTests
{
    private const int Size = 200;

    /// <summary>HALCON 轴对齐旋转矩形（宽 4 / 高 8）按像素中心计数的面积，实测 45 像素。</summary>
    private const double LineBoxArea = 45;

    private static RecordValue Point(double x, double y) => RoiDocumentValue.Point(x, y);

    private static RecordValue LineCaliper(double startX, double startY, double endX, double endY,
        double width, double height, long count)
    {
        var dx = endX - startX;
        var dy = endY - startY;
        var length = Math.Sqrt(dx * dx + dy * dy);
        return new RecordValue(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "line-caliper",
            ["center"] = Point((startX + endX) / 2, (startY + endY) / 2),
            ["direction-x"] = dx / length,
            ["direction-y"] = dy / length,
            ["line-start"] = Point(startX, startY),
            ["line-end"] = Point(endX, endY),
            ["caliper-width"] = width,
            ["caliper-height"] = height,
            ["caliper-num"] = count,
            ["caliper-angle"] = 0d
        });
    }

    private static RecordValue CircleCaliper(double centerX, double centerY, double radius,
        double startRadians, double endRadians, double width, double height, long count)
        => new(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "circle-caliper",
            ["center"] = Point(centerX, centerY),
            ["radius"] = radius,
            ["start-radians"] = startRadians,
            ["end-radians"] = endRadians,
            ["caliper-width"] = width,
            ["caliper-height"] = height,
            ["caliper-num"] = count,
            ["caliper-angle"] = 0d
        });

    private static RecordValue SectorCaliper(double centerX, double centerY, double radius,
        double startRadians, double endRadians, double width, double height, long count)
        => new(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "sector-caliper",
            ["center"] = Point(centerX, centerY),
            ["direction-x"] = 1d,
            ["direction-y"] = 0d,
            ["line-start"] = Point(centerX, centerY),
            ["line-end"] = Point(centerX + radius, centerY),
            ["radius"] = radius,
            ["start-radians"] = startRadians,
            ["end-radians"] = endRadians,
            ["major-arc"] = false,
            ["clockwise"] = false,
            ["caliper-width"] = width,
            ["caliper-height"] = height,
            ["caliper-num"] = count,
            ["caliper-angle"] = 0d
        });

    private static RecordValue Document(RecordValue shape, bool enabled = true)
        => RoiDocumentValue.Root(
            RoiDocumentValue.Group(RoiDocumentValue.Explicit,
                new[] { RoiDocumentValue.Item(Guid.NewGuid(), "卡尺区域", shape, enabled) }),
            RoiDocumentValue.Group(RoiDocumentValue.None, Array.Empty<RecordValue>()));

    private static HRegion Frame(double row1, double column1, double row2, double column2)
    {
        HOperatorSet.GenRectangle1(out var rectangle, row1, column1, row2, column2);
        using (rectangle) return new HRegion(rectangle);
    }

    private static HRegion Build(RecordValue document,
        (double Row1, double Column1, double Row2, double Column2)? bounds = null)
    {
        // HALCON 的隐式裁剪把生成的区域（包括测试自建的输入域）裁到“当前图像”，
        // 测试线程里没有图像时默认 128×128，会让 128 以外的卡尺框整体消失。
        // 几何断言按文档坐标进行，因此整段关闭隐式裁剪，测完还原。
        HOperatorSet.GetSystem("tsp_clip_region", out var previous);
        HRegion? frame = null;
        try
        {
            HOperatorSet.SetSystem("tsp_clip_region", "false");
            frame = bounds is { } box
                ? Frame(box.Row1, box.Column1, box.Row2, box.Column2)
                : Frame(0, 0, Size - 1, Size - 1);
            return RoiDocumentRasterizer.Build(document, RoiDocumentValue.Inspection, frame, CancellationToken.None);
        }
        finally
        {
            HOperatorSet.SetSystem("tsp_clip_region", previous);
            previous.Dispose();
            frame?.Dispose();
        }
    }

    /// <summary>连通域个数即落到区域里的卡尺框数（框之间互不相交时等于 CaliperNum）。</summary>
    private static int BoxCount(HRegion region, out double[] areas, out double[] rows, out double[] columns)
    {
        HOperatorSet.Connection(region, out var connected);
        using (connected)
        using (var boxes = new HRegion(connected))
        {
            HOperatorSet.AreaCenter(boxes, out var area, out var row, out var column);
            using (area)
            using (row)
            using (column)
            {
                areas = area.ToDArr();
                rows = row.ToDArr();
                columns = column.ToDArr();
            }
            return boxes.CountObj();
        }
    }

    private static double TotalArea(HRegion region)
    {
        HOperatorSet.AreaCenter(region, out var area, out _, out _);
        using (area) return area.ToDArr()[0];
    }

    [Fact]
    public void Line_caliper_region_is_the_union_of_one_box_per_caliper()
    {
        var document = Document(LineCaliper(20, 100, 180, 100, 4, 8, 4));

        using var region = Build(document);

        var count = BoxCount(region, out var areas, out var rows, out var columns);
        Assert.Equal(4, count);
        // 沿基线 i/(N+1) 均分：x = 52 / 84 / 116 / 148，y 恒为 100。
        Assert.Equal(new[] { 52d, 84d, 116d, 148d }, columns.Select(value => Math.Round(value, 3)).ToArray());
        Assert.All(rows, row => Assert.Equal(100d, Math.Round(row, 3)));
        // 框间净距 28 像素，并集面积即各框面积之和（旋转矩形按像素中心计数，略大于 4×8）。
        Assert.All(areas, area => Assert.InRange(area, 38d, 52d));
        Assert.InRange(TotalArea(region), 4 * LineBoxArea - 20, 4 * LineBoxArea + 20);
    }

    [Fact]
    public void Single_line_caliper_sits_on_the_baseline_middle()
    {
        using var region = Build(Document(LineCaliper(50, 100, 150, 100, 4, 8, 1)));

        Assert.Equal(1, BoxCount(region, out var areas, out var rows, out var columns));
        Assert.Equal(100d, Math.Round(columns[0], 3));
        Assert.Equal(100d, Math.Round(rows[0], 3));
        Assert.InRange(areas[0], 38d, 52d);
    }

    [Theory]
    [InlineData(0.5, 8, 4, "卡尺宽度不能小于 1")]
    [InlineData(4, 2.5, 4, "卡尺高度不能小于 3")]
    [InlineData(4, 8, 0, "卡尺数量至少为 1")]
    public void Minimum_caliper_width_height_and_count_are_enforced(double width, double height, long count, string message)
    {
        var document = Document(LineCaliper(20, 100, 180, 100, width, height, count));

        var declaration = Assert.Throws<ArgumentException>(() => RoiDocumentValue.Validate(document));
        Assert.Contains(message, declaration.Message, StringComparison.Ordinal);
        Assert.ThrowsAny<ArgumentException>(() => Build(document));
    }

    [Fact]
    public void Smallest_declared_caliper_size_still_produces_a_region()
    {
        // 宽 1 / 高 3 是契约下限（RoiCaliperBoxes 校验，对应 RoiGeometryEditing.cs:104-109），不得再被拒绝。
        using var region = Build(Document(LineCaliper(50, 100, 150, 100, 1, 3, 1)));

        Assert.Equal(1, BoxCount(region, out var areas, out _, out _));
        Assert.InRange(areas[0], 4d, 12d);
    }

    [Fact]
    public void Circle_caliper_covers_the_whole_ring_with_one_box_per_caliper()
    {
        using var region = Build(Document(CircleCaliper(100, 100, 40, 0, 2 * Math.PI, 4, 6, 12)));

        Assert.Equal(12, BoxCount(region, out var areas, out var rows, out var columns));
        // 圆心（100,100）、半径 40：每个框的中心都落在圆周上。
        Assert.All(Enumerable.Range(0, 12), index =>
        {
            var dx = columns[index] - 100;
            var dy = rows[index] - 100;
            Assert.InRange(Math.Sqrt(dx * dx + dy * dy), 39d, 41d);
        });
        Assert.All(areas, area => Assert.InRange(area, 28d, 40d));
        // 整圆覆盖四个象限。
        Assert.True(columns.Min() < 100 && columns.Max() > 100);
        Assert.True(rows.Min() < 100 && rows.Max() > 100);
    }

    [Fact]
    public void Sector_caliper_only_covers_the_declared_sweep()
    {
        using var region = Build(Document(SectorCaliper(100, 100, 40, 0, Math.PI / 2, 4, 6, 4)));

        Assert.Equal(4, BoxCount(region, out var areas, out var rows, out var columns));
        // 起始 0、范围 π/2（图像坐标 Y 向下）：四个框全在右下方象限内。
        Assert.All(columns, column => Assert.True(column > 100));
        Assert.All(rows, row => Assert.True(row > 100));
        Assert.All(areas, area => Assert.InRange(area, 28d, 40d));
    }

    [Fact]
    public void Whole_circle_and_sector_differ_in_coverage_not_in_box_spacing()
    {
        using var circle = Build(Document(CircleCaliper(100, 100, 40, 0, 2 * Math.PI, 4, 6, 4)));
        using var sector = Build(Document(SectorCaliper(100, 100, 40, 0, Math.PI / 2, 4, 6, 4)));

        Assert.Equal(4, BoxCount(circle, out var circleAreas, out _, out var circleColumns));
        Assert.Equal(4, BoxCount(sector, out var sectorAreas, out _, out var sectorColumns));
        // 同样 4 个框：整圆铺满 360°（含左半侧），扇形只落在起始象限，面积相近。
        Assert.Contains(circleColumns, column => column < 100);
        Assert.All(sectorColumns, column => Assert.InRange(column, 100, 140));
        Assert.InRange(TotalArea(sector) / TotalArea(circle), 0.85, 1.15);
        Assert.All(circleAreas, area => Assert.InRange(area, 28d, 40d));
        Assert.All(sectorAreas, area => Assert.InRange(area, 28d, 40d));
    }

    [Fact]
    public void Caliper_boxes_are_clipped_to_the_input_domain()
    {
        // 域只保留左半边：x=116/148 两个框整体在域外，剩下 2 个。
        var document = Document(LineCaliper(20, 100, 180, 100, 4, 8, 4));

        using var region = Build(document, (0, 0, Size - 1, 99));

        Assert.Equal(2, BoxCount(region, out _, out _, out var columns));
        Assert.All(columns, column => Assert.True(column < 100));
    }

    [Fact]
    public void Disabled_caliper_item_contributes_nothing()
    {
        using var region = Build(Document(LineCaliper(20, 100, 180, 100, 4, 8, 4), enabled: false));

        HOperatorSet.AreaCenter(region, out var area, out _, out _);
        using (area) Assert.All(area.ToDArr(), value => Assert.Equal(0d, value));
    }
}
