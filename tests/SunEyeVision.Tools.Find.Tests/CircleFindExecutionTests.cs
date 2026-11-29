using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Runtime;
using SunEyeVision.Tool.CircleFind.Runtime;
using Xunit;

namespace SunEyeVision.Tools.Find.Tests;

/// <summary>
/// 圆查找执行链：图像 → ROI 卡尺解读 → 卡尺求边 → 剔除/圆拟合 → 判据 → 输出。
/// 用合成图像断言几何量（不引用原厂数值，原厂内部为 IPP 自研库，见取证文档第十四节）。
/// </summary>
public sealed class CircleFindExecutionTests
{
    private const int Size = 200;

    private sealed class StubContext(IOutputResources resources) : IToolExecutionContext
    {
        private readonly List<string> _log = new();
        public RunIdentity Identity { get; } = new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "circle-find", Guid.NewGuid());
        public CancellationToken Cancellation => CancellationToken.None;
        public IOutputResources Resources { get; } = resources;
        public void Log(string message) => _log.Add(message);
        public IReadOnlyList<string> Logs => _log;
    }

    /// <summary>黑底白圆盘：灰度 255 的实心圆，边缘在半径处。</summary>
    private static byte[] Disc(double centerX, double centerY, double radius)
    {
        var pixels = new byte[Size * Size];
        for (var row = 0; row < Size; row++)
        for (var column = 0; column < Size; column++)
        {
            var dx = column - centerX;
            var dy = row - centerY;
            if (dx * dx + dy * dy <= radius * radius) pixels[row * Size + column] = 255;
        }
        return pixels;
    }

    private static async Task<ToolOutcome<CircleFindOutput>> RunAsync(CircleFindSettings settings, byte[] pixels,
        FrozenOutputResources owner, RecordValue? document = null)
    {
        var tool = new CircleFindTool();
        tool.InitializeRuntime();
        var image = owner.CreateGray8(Size, Size, pixels);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { [CircleFindSchema.ImageInput] = image };
        if (document is not null) values[CircleFindRoi.LocalDocumentId] = document;
        var inputs = new InputValues(tool.Describe().Inputs, values);
        await using var session = tool.CreateSession();
        return await session.ExecuteAsync(new ToolInvocation<CircleFindSettings>(settings, inputs, new StubContext(owner)));
    }

    [Fact]
    public async Task Whole_image_roi_finds_the_disc_center_and_radius()
    {
        using var owner = new FrozenOutputResources();
        var outcome = await RunAsync(new CircleFindSettings(), Disc(100, 100, 50), owner);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        Assert.Equal(BusinessJudgment.Pass, outcome.Judgment);
        var values = output.ToValues();
        // 扇环半径默认 10..100：搜索环中径 55、剖面覆盖 10..100，边缘全部落在 r≈50。
        Assert.InRange((double)values[CircleFindSchema.CenterX]!, 98.5, 101.5);
        Assert.InRange((double)values[CircleFindSchema.CenterY]!, 98.5, 101.5);
        Assert.InRange((double)values[CircleFindSchema.Radius]!, 48.5, 51.5);
        Assert.InRange((double)values[CircleFindSchema.FitError]!, 0d, 2d);
        // 无屏蔽区：屏蔽区点数为 0，不伪造内容。
        Assert.Equal(0L, values[CircleFindSchema.BlindPointNum]);
        // 30 个卡尺全部参与拟合（无屏蔽、无超差）。
        Assert.Equal(30, Assert.IsType<SequenceValue>(values[CircleFindSchema.CaliperBoxOutput]).Count);
        Assert.Equal(30, Assert.IsType<SequenceValue>(values[CircleFindSchema.DetectCaliperBoxOutput]).Count);
        // 整图模式：检测区域＝整幅图像。
        var roi = Assert.IsType<RecordValue>(values[CircleFindSchema.RoiOutput]);
        Assert.Equal(Size, roi.Get<double>("width"));
        Assert.Equal(Size, roi.Get<double>("height"));
        // 结果行与扇环记录按原厂成员给出。
        var rows = Assert.IsType<SequenceValue>(values[CircleFindSchema.Rows]);
        var row = Assert.IsType<RecordValue>(rows[0]);
        Assert.True(row.Get<bool>("judgment-passed"));
        var annulus = Assert.IsType<SequenceValue>(values[CircleFindSchema.AnnulusOutput]);
        Assert.Equal(10d, Assert.IsType<RecordValue>(Assert.Single(annulus)).Get<double>("inner-radius"));
    }

    [Fact]
    public async Task Circle_caliper_shape_uses_its_own_busbar_and_keeps_mask_vertices()
    {
        using var owner = new FrozenOutputResources();
        var caliper = new RecordValue(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "circle-caliper",
            ["center"] = RoiDocumentValue.Point(100, 100),
            ["radius"] = 50d,
            ["start-radians"] = 0d,
            ["end-radians"] = 2 * Math.PI,
            ["caliper-width"] = 4d,
            ["caliper-height"] = 12d,
            ["caliper-num"] = 12L,
            ["caliper-angle"] = 0d
        });
        var mask = new RecordValue(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "polygon",
            ["vertices"] = new SequenceValue(TypeRef.SequenceOf(RoiDocumentValue.PointType),
                new object?[]
                {
                    RoiDocumentValue.Point(0, 0), RoiDocumentValue.Point(40, 0),
                    RoiDocumentValue.Point(40, 40), RoiDocumentValue.Point(0, 40)
                })
        });
        var document = RoiDocumentValue.Root(
            RoiDocumentValue.Group(RoiDocumentValue.Explicit, new[]
            {
                RoiDocumentValue.Item(Guid.NewGuid(), "圆卡尺", caliper)
            }),
            RoiDocumentValue.Group(RoiDocumentValue.Explicit, new[]
            {
                RoiDocumentValue.Item(Guid.NewGuid(), "屏蔽区", mask)
            }));
        RoiDocumentValue.Validate(document);

        var outcome = await RunAsync(new CircleFindSettings { RadNum = 12 }, Disc(100, 100, 50), owner, document);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        var values = output.ToValues();
        Assert.InRange((double)values[CircleFindSchema.Radius]!, 48.5, 51.5);
        // 卡尺数量以几何为准（12），不是参数页的默认 30。
        Assert.Equal(12, Assert.IsType<SequenceValue>(values[CircleFindSchema.CaliperBoxOutput]).Count);
        // 屏蔽区点/串来自 ROI 文档的多边形，不是伪造的空数组。
        Assert.Equal(4L, values[CircleFindSchema.BlindPointNum]);
        Assert.Equal(4, Assert.IsType<SequenceValue>(values[CircleFindSchema.BlindPoints]).Count);
        Assert.Single(Assert.IsType<SequenceValue>(values[CircleFindSchema.BlindStrings]));
        // 检测区域＝圆卡尺外接框（直径 + 卡尺搜索长度）。
        var roi = Assert.IsType<RecordValue>(values[CircleFindSchema.RoiOutput]);
        Assert.Equal(112d, roi.Get<double>("width"));
    }

    [Fact]
    public async Task Mask_polygon_removes_edges_but_circle_still_fits()
    {
        using var owner = new FrozenOutputResources();
        var mask = new RecordValue(RoiDocumentValue.ShapeType, new Dictionary<string, object?>
        {
            ["kind"] = "polygon",
            ["vertices"] = new SequenceValue(TypeRef.SequenceOf(RoiDocumentValue.PointType),
                new object?[]
                {
                    RoiDocumentValue.Point(101, 0), RoiDocumentValue.Point(200, 0),
                    RoiDocumentValue.Point(200, 200), RoiDocumentValue.Point(101, 200)
                })
        });
        var document = RoiDocumentValue.Root(
            RoiDocumentValue.Group(RoiDocumentValue.FullDomain, Array.Empty<RecordValue>()),
            RoiDocumentValue.Group(RoiDocumentValue.Explicit, new[] { RoiDocumentValue.Item(Guid.NewGuid(), "屏蔽区", mask) }));

        var outcome = await RunAsync(new CircleFindSettings(), Disc(100, 100, 50), owner, document);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        var values = output.ToValues();
        // 右半侧边缘被屏蔽：只用左半侧点仍能拟合出同一圆。
        Assert.InRange((double)values[CircleFindSchema.Radius]!, 48.5, 51.5);
        Assert.InRange((double)values[CircleFindSchema.CenterX]!, 98d, 102d);
        Assert.True(Assert.IsType<SequenceValue>(values[CircleFindSchema.DetectCaliperBoxOutput]).Count < 30);
        // 原厂 ExternROI 是 polygon，取 BlindPolygonPointNum + X/Y 平铺数组（Display.xml:166-172）：
        // 屏蔽区按点序发布成一条闭合多边形，供结果层绘制。
        var maskGroup = Assert.Single(output.ResultGeometry.Groups, group => group.Role == ResultGeometryRole.Mask);
        var polygon = Assert.Single(maskGroup.Shapes);
        Assert.Equal("polygon", polygon.Get<string>("kind"));
        Assert.True(polygon.Get<bool>("closed"));
        Assert.Equal(4, polygon.Get<SequenceValue>("vertices").Count);
    }

    [Fact]
    public async Task Radius_judgment_fails_when_the_circle_is_out_of_range()
    {
        using var owner = new FrozenOutputResources();
        var settings = new CircleFindSettings
        {
            RadiusLimitEnable = true, RadiusLimitLow = 80, RadiusLimitHigh = 120
        };

        var outcome = await RunAsync(settings, Disc(100, 100, 50), owner);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        Assert.Equal(BusinessJudgment.Fail, outcome.Judgment);
        var rows = Assert.IsType<SequenceValue>(output.ToValues()[CircleFindSchema.Rows]);
        Assert.False(Assert.IsType<RecordValue>(rows[0]).Get<bool>("judgment-passed"));
    }

    [Fact]
    public async Task Caliper_boxes_are_published_as_result_geometry_for_display()
    {
        using var owner = new FrozenOutputResources();
        var outcome = await RunAsync(new CircleFindSettings(), Disc(100, 100, 50), owner);

        Assert.True(outcome.Success, string.Join(";", outcome.Diagnostics.Select(item => item.Code + ":" + item.Message)));
        using var output = outcome.Output!;
        // 原厂结果显示的「卡尺框」「卡尺框检测区」两行由框架按角色绘制，
        // 工具只负责把本次实际卡尺框作为几何组发布，颜色/线宽仍来自显示声明槽位。
        var geometry = output.ResultGeometry;
        Assert.Equal(RoiDeclarations.ImageFrame, geometry.Coordinates);
        Assert.True(geometry.Passed);
        var calipers = Assert.Single(geometry.Groups, group => group.Role == ResultGeometryRole.CaliperBox);
        var detected = Assert.Single(geometry.Groups, group => group.Role == ResultGeometryRole.DetectCaliperBox);
        Assert.Equal(ResultGeometryCoverage.Explicit, calipers.Coverage);
        Assert.Equal(30, calipers.Shapes.Count);
        Assert.Equal(30, detected.Shapes.Count);
        Assert.All(calipers.Shapes, shape => Assert.Equal("rectangle", shape.Get<string>("kind")));
        // 卡尺框是搜索结果用的矩形（高≥3），不是拟合圆的外接框。
        Assert.All(calipers.Shapes, shape => Assert.True(shape.Get<double>("height") >= 3d));
        Assert.All(calipers.Shapes, shape => Assert.True(shape.Get<double>("width") >= 1d));
        // 原厂「ROI」对象（Display.xml:92，rect）：本次生效的检测区域按检测区域槽位绘制。
        var inspection = Assert.Single(geometry.Groups, group => group.Role == ResultGeometryRole.Inspection);
        var roi = Assert.Single(inspection.Shapes);
        // 扇环检测区域：整图模式按 [最小半径, 最大半径] 合成（默认 10..100，整圆）。
        var annulus = Assert.Single(geometry.Groups, group => group.Role == ResultGeometryRole.Annulus);
        var arc = Assert.Single(annulus.Shapes);
        Assert.Equal("annulus", arc.Get<string>("kind"));
        Assert.Equal(10d, arc.Get<double>("inner-radius"));
        Assert.Equal(100d, arc.Get<double>("outer-radius"));
        Assert.Equal(2 * Math.PI, arc.Get<double>("end-radians") - arc.Get<double>("start-radians"), 4);
        Assert.Equal("rectangle", roi.Get<string>("kind"));
        Assert.Equal(Size, roi.Get<double>("width"));
        Assert.Equal(Size, roi.Get<double>("height"));
    }

    [Fact]
    public async Task Missing_edges_reports_a_capability_error_instead_of_fake_numbers()
    {
        using var owner = new FrozenOutputResources();
        // 全黑图：任何剖面上都没有边缘。
        var outcome = await RunAsync(new CircleFindSettings(), new byte[Size * Size], owner);

        Assert.False(outcome.Success);
        Assert.Contains(outcome.Diagnostics, item => item.Code == "CIRCLEFIND_EDGES_MISSING");
        Assert.Null(outcome.Output);
    }
}
