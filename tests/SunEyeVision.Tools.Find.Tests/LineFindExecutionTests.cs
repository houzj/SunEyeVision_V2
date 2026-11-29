using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Runtime;
using SunEyeVision.Tool.LineFind.Runtime;
using Xunit;

namespace SunEyeVision.Tools.Find.Tests;

/// <summary>
/// 直线查找执行链：图像 → 直线卡尺（或继承矩形合成的射线）→ 卡尺求边 → 剔除/直线拟合 → 角度 → 判据 → 输出。
/// 用合成图像断言几何量（原厂内部为 IPP 自研库，见取证文档第十四节）。
/// </summary>
public sealed class LineFindExecutionTests
{
    private const int Size = 200;
    private const int BandTop = 110;
    private const int BandBottom = 129;

    private sealed class StubContext(IOutputResources resources) : IToolExecutionContext
    {
        private readonly List<string> _log = new();
        public RunIdentity Identity { get; } = new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "line-find", Guid.NewGuid());
        public CancellationToken Cancellation => CancellationToken.None;
        public IOutputResources Resources { get; } = resources;
        public void Log(string message) => _log.Add(message);
        public IReadOnlyList<string> Logs => _log;
    }

    /// <summary>黑底中间一条白带（行 110..129）：竖直剖面上有上下两条水平边缘。</summary>
    private static byte[] Band()
    {
        var pixels = new byte[Size * Size];
        for (var row = BandTop; row <= BandBottom; row++)
        for (var column = 0; column < Size; column++)
            pixels[row * Size + column] = 255;
        return pixels;
    }

    private static RecordValue LineCaliper(double startX, double startY, double endX, double endY,
        double width, double height, long count)
    {
        var dx = endX - startX;
        var dy = endY - startY;
        var length = Math.Sqrt(dx * dx + dy * dy);
        return new RecordValue(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "line-caliper",
            ["center"] = RoiDocumentValue.Point((startX + endX) / 2, (startY + endY) / 2),
            ["direction-x"] = dx / length,
            ["direction-y"] = dy / length,
            ["line-start"] = RoiDocumentValue.Point(startX, startY),
            ["line-end"] = RoiDocumentValue.Point(endX, endY),
            ["caliper-width"] = width,
            ["caliper-height"] = height,
            ["caliper-num"] = count,
            ["caliper-angle"] = 0d
        });
    }

    private static RecordValue Document(RecordValue shape)
        => RoiDocumentValue.Root(
            RoiDocumentValue.Group(RoiDocumentValue.Explicit, new[] { RoiDocumentValue.Item(Guid.NewGuid(), "直线卡尺", shape) }),
            RoiDocumentValue.Group(RoiDocumentValue.None, Array.Empty<RecordValue>()));

    private static async Task<ToolOutcome<LineFindOutput>> RunAsync(LineFindSettings settings, byte[] pixels,
        FrozenOutputResources owner, RecordValue? document = null, Dictionary<string, object?>? extra = null)
    {
        var tool = new LineFindTool();
        tool.InitializeRuntime();
        var image = owner.CreateGray8(Size, Size, pixels);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { [LineFindSchema.ImageInput] = image };
        if (document is not null) values[LineFindRoi.LocalDocumentId] = document;
        if (extra is not null) foreach (var pair in extra) values[pair.Key] = pair.Value;
        var inputs = new InputValues(tool.Describe().Inputs, values);
        await using var session = tool.CreateSession();
        return await session.ExecuteAsync(new ToolInvocation<LineFindSettings>(settings, inputs, new StubContext(owner)));
    }

    [Fact]
    public async Task Line_caliper_returns_the_fitted_segment_angle_and_caliper_boxes()
    {
        using var owner = new FrozenOutputResources();
        var document = Document(LineCaliper(20, 120, 180, 120, 3, 60, 8));

        var outcome = await RunAsync(new LineFindSettings { FindMode = 2 }, Band(), owner, document);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        Assert.Equal(BusinessJudgment.Pass, outcome.Judgment);
        var values = output.ToValues();
        Assert.InRange((double)values[LineFindSchema.LineAngle]!, -1d, 1d);
        Assert.InRange((double)values[LineFindSchema.LineFitError]!, 0d, 1d);
        Assert.Equal(8, Assert.IsType<SequenceValue>(values[LineFindSchema.CaliperBoxOutput]).Count);
        Assert.Equal(8, Assert.IsType<SequenceValue>(values[LineFindSchema.DetectCaliperBoxOutput]).Count);
        // 无屏蔽区：点数为 0，不伪造内容。
        Assert.Equal(0L, values[LineFindSchema.BlindPointNum]);
        Assert.Empty(Assert.IsType<SequenceValue>(values[LineFindSchema.BlindPoints]));

        var row = Assert.IsType<RecordValue>(Assert.IsType<SequenceValue>(values[LineFindSchema.Rows])[0]);
        Assert.True(row.Get<bool>("judgment-passed"));
        // 一条边落在白带的某一边界上：上边界 110 或下边界 129。
        var midY = row.Get<double>("mid-y");
        Assert.True(Math.Abs(midY - BandTop) < 2 || Math.Abs(midY - BandBottom) < 2, $"mid-y={midY}");
        // 端点跨过 8 个卡尺的分布范围（沿基线 i/(N+1) 均分），而不是整幅图像范围。
        Assert.InRange(row.Get<double>("start-x"), 30d, 50d);
        Assert.InRange(row.Get<double>("end-x"), 150d, 170d);
    }

    [Fact]
    public async Task Caliper_boxes_are_published_as_result_geometry_for_display()
    {
        using var owner = new FrozenOutputResources();
        var document = Document(LineCaliper(20, 120, 180, 120, 3, 60, 8));

        var outcome = await RunAsync(new LineFindSettings { FindMode = 2 }, Band(), owner, document);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        // 原厂结果显示的「卡尺框」「卡尺框检测区」两行由框架按角色绘制；
        // 直线查找的卡尺框沿基线旋转，角度直接取自卡尺几何。
        var geometry = output.ResultGeometry;
        Assert.Equal(RoiDeclarations.ImageFrame, geometry.Coordinates);
        Assert.True(geometry.Passed);
        var calipers = Assert.Single(geometry.Groups, group => group.Role == ResultGeometryRole.CaliperBox);
        var detected = Assert.Single(geometry.Groups, group => group.Role == ResultGeometryRole.DetectCaliperBox);
        Assert.Equal(ResultGeometryCoverage.Explicit, calipers.Coverage);
        Assert.Equal(8, calipers.Shapes.Count);
        Assert.Equal(8, detected.Shapes.Count);
        Assert.All(calipers.Shapes, shape => Assert.Equal("rectangle", shape.Get<string>("kind")));
        Assert.All(calipers.Shapes, shape => Assert.InRange(shape.Get<double>("angle-degrees"), -90d, 90d));
        Assert.All(calipers.Shapes, shape => Assert.True(shape.Get<double>("height") >= 3d));
        // 原厂「ROI」对象（Display.xml:98，rect）：本次生效的检测区域按检测区域槽位绘制。
        var inspection = Assert.Single(geometry.Groups, group => group.Role == ResultGeometryRole.Inspection);
        var roi = Assert.Single(inspection.Shapes);
        Assert.Equal("rectangle", roi.Get<string>("kind"));
        Assert.InRange(roi.Get<double>("width"), 155d, 165d);
        Assert.InRange(roi.Get<double>("height"), 55d, 65d);
    }

    [Fact]
    public async Task Find_mode_selects_the_first_or_last_edge_on_the_profile()
    {
        using var owner = new FrozenOutputResources();
        var document = Document(LineCaliper(20, 120, 180, 120, 3, 60, 8));

        var first = await RunAsync(new LineFindSettings { FindMode = 2 }, Band(), owner, document);
        var last = await RunAsync(new LineFindSettings { FindMode = 3 }, Band(), owner, document);
        Assert.True(first.Success && last.Success);

        using var firstOutput = first.Output!;
        using var lastOutput = last.Output!;
        var firstY = ((RecordValue)((SequenceValue)firstOutput.ToValues()[LineFindSchema.Rows])[0]!).Get<double>("mid-y");
        var lastY = ((RecordValue)((SequenceValue)lastOutput.ToValues()[LineFindSchema.Rows])[0]!).Get<double>("mid-y");
        // 两条边缘相距 19~20 像素：边缘类型不同必须取到不同的那一条。
        Assert.InRange(Math.Abs(firstY - lastY), 18d, 21d);
    }

    [Fact]
    public async Task Revert_find_orientation_swaps_first_and_last()
    {
        using var owner = new FrozenOutputResources();
        var document = Document(LineCaliper(20, 120, 180, 120, 3, 60, 8));

        var first = await RunAsync(new LineFindSettings { FindMode = 2 }, Band(), owner, document);
        var reverted = await RunAsync(new LineFindSettings { FindMode = 2, RevertFindOrient = true }, Band(), owner, document);
        Assert.True(first.Success && reverted.Success);

        using var firstOutput = first.Output!;
        using var revertedOutput = reverted.Output!;
        var firstY = ((RecordValue)((SequenceValue)firstOutput.ToValues()[LineFindSchema.Rows])[0]!).Get<double>("mid-y");
        var revertedY = ((RecordValue)((SequenceValue)revertedOutput.ToValues()[LineFindSchema.Rows])[0]!).Get<double>("mid-y");
        Assert.InRange(Math.Abs(firstY - revertedY), 18d, 21d);
    }

    [Fact]
    public async Task Inherited_rectangle_roi_is_turned_into_rays_along_its_long_axis()
    {
        using var owner = new FrozenOutputResources();
        var extra = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            [LineFindRoi.ModeId] = LineFindRoi.RectangleParameters,
            [LineFindRoi.RectangleSource + ".center-x"] = 100d,
            [LineFindRoi.RectangleSource + ".center-y"] = 119.5d,
            [LineFindRoi.RectangleSource + ".width"] = 160d,
            [LineFindRoi.RectangleSource + ".height"] = 40d,
            [LineFindRoi.RectangleSource + ".angle-degrees"] = 0d
        };

        var outcome = await RunAsync(new LineFindSettings { FindMode = 2 }, Band(), owner, extra: extra);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        var row = Assert.IsType<RecordValue>(Assert.IsType<SequenceValue>(output.ToValues()[LineFindSchema.Rows])[0]);
        var midY = row.Get<double>("mid-y");
        Assert.True(Math.Abs(midY - BandTop) < 2 || Math.Abs(midY - BandBottom) < 2, $"mid-y={midY}");
        Assert.InRange(Math.Abs(row.Get<double>("angle-degrees")), 0d, 1d);
    }

    [Fact]
    public async Task Inherited_rectangle_region_is_turned_into_rays_along_its_long_axis()
    {
        using var owner = new FrozenOutputResources();
        // 「按矩形区域」档：来源是上游的一个矩形记录（原厂 InheritWayGroup，取证文档 13.9）。
        var family = new LineFindTool().RoiEdit!.Inheritance!.Rectangle;
        var rectangle = new RecordValue(family.SourceRecordType, new Dictionary<string, object?>
        {
            ["center"] = new RecordValue(FixtureDeclarations.Point, new Dictionary<string, object?>
            {
                ["x"] = 100d, ["y"] = 119.5d
            }),
            ["width"] = 160d,
            ["height"] = 40d,
            ["angle-degrees"] = 0d
        });
        var extra = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            [LineFindRoi.ModeId] = LineFindRoi.Rectangle,
            [LineFindRoi.RectangleSource] = rectangle
        };

        var outcome = await RunAsync(new LineFindSettings { FindMode = 2 }, Band(), owner, extra: extra);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        var row = Assert.IsType<RecordValue>(Assert.IsType<SequenceValue>(output.ToValues()[LineFindSchema.Rows])[0]);
        var midY = row.Get<double>("mid-y");
        Assert.True(Math.Abs(midY - BandTop) < 2 || Math.Abs(midY - BandBottom) < 2, $"mid-y={midY}");
    }

    [Fact]
    public async Task Angle_constraint_fails_when_the_found_line_is_outside_the_expected_angle()
    {
        using var owner = new FrozenOutputResources();
        var document = Document(LineCaliper(20, 120, 180, 120, 3, 60, 8));
        var settings = new LineFindSettings
        {
            FindMode = 2, LineAngleEnable = true, ExpectAngle = 90, RotateTolerance = 10
        };

        var outcome = await RunAsync(settings, Band(), owner, document);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        Assert.Equal(BusinessJudgment.Fail, outcome.Judgment);
    }

    [Fact]
    public async Task Roi_without_a_line_caliper_reports_a_capability_error()
    {
        using var owner = new FrozenOutputResources();
        var outcome = await RunAsync(new LineFindSettings(), Band(), owner);

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Diagnostics, item => item.Code == "LINEFIND_ROI_REQUIRED");
        Assert.Null(outcome.Output);
    }

    [Fact]
    public async Task Mask_polygon_is_published_as_result_geometry()
    {
        using var owner = new FrozenOutputResources();
        var maskShape = new RecordValue(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "polygon",
            ["vertices"] = new SequenceValue(TypeRef.SequenceOf(RoiDocumentValue.PointType),
                new object?[]
                {
                    RoiDocumentValue.Point(0, 0), RoiDocumentValue.Point(10, 0),
                    RoiDocumentValue.Point(10, 10), RoiDocumentValue.Point(0, 10)
                })
        });
        var document = RoiDocumentValue.Root(
            RoiDocumentValue.Group(RoiDocumentValue.Explicit,
                new[] { RoiDocumentValue.Item(Guid.NewGuid(), "直线卡尺", LineCaliper(20, 120, 180, 120, 3, 60, 8)) }),
            RoiDocumentValue.Group(RoiDocumentValue.Explicit,
                new[] { RoiDocumentValue.Item(Guid.NewGuid(), "屏蔽区", maskShape) }));

        var outcome = await RunAsync(new LineFindSettings { FindMode = 2 }, Band(), owner, document);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        // 原厂 ExternROI 是 polygon（IMVSLineFindModuDisplay.xml:172）：屏蔽区按点序发布闭合多边形。
        var maskGroup = Assert.Single(output.ResultGeometry.Groups, group => group.Role == ResultGeometryRole.Mask);
        var polygon = Assert.Single(maskGroup.Shapes);
        Assert.Equal("polygon", polygon.Get<string>("kind"));
        Assert.True(polygon.Get<bool>("closed"));
        Assert.Equal(4, polygon.Get<SequenceValue>("vertices").Count);
    }
}
