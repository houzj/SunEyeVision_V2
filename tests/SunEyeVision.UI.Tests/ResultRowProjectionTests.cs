using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;
using SunEyeVision.Plugin.Runtime;
using Xunit;

namespace SunEyeVision.UI.Tests;

/// <summary>
/// 结果行投影（GAP-03）：行枚举、身份唯一与圆/直线/矩形几何分支只由框架侧判定一次。
/// 这里只断言"声明 + 发布值 → 纯数据投影"，不涉及任何 WPF 绘制与配色。
/// </summary>
[Trait("Scope", "Framework")]
public sealed class ResultRowProjectionTests
{
    private static readonly CoordinateFrame Frame = new("image:input", CoordinateDomain.Image, CoordinateUnit.Pixel);
    private static readonly ImageFrameAddress SourceFrame = new(Guid.NewGuid(), "source");

    private static TypeRef RectangleType => TypeRef.RecordOf("result.rectangle", new[]
    {
        new Port("center", FixtureDeclarations.Point),
        new Port("width", DataType.Number),
        new Port("height", DataType.Number),
        new Port("angle-degrees", DataType.Number)
    });


    /// <summary>行记录：身份、判定、数值、物理几何来源、矩形四件套，外加按需声明的圆/直线/质心/内接矩形。</summary>
    private static TypeRef RowType(bool circle = false, bool line = false, bool centroid = false, bool inner = false)
    {
        var fields = new List<Port>
        {
            new("identity", DataType.Integer),
            new("passed", DataType.Boolean),
            new("value", DataType.Number),
            new("source", TypeRef.ResourceOf(ResourceKind.Region)),
            new("rectangle", RectangleType)
        };
        if (circle) fields.Add(new Port("circle", TypeRef.GeometryOf(GeometryKind.Circle, Frame), false, true));
        if (line) fields.Add(new Port("line", TypeRef.GeometryOf(GeometryKind.Line, Frame), false, true));
        if (centroid) fields.Add(new Port("centroid", TypeRef.GeometryOf(GeometryKind.Point, Frame), false, true));
        if (inner) fields.Add(new Port("inner", TypeRef.GeometryOf(GeometryKind.OrientedRectangle, Frame), false, true));
        return TypeRef.RecordOf("result.row", fields);
    }

    private static ResultDisplayDescriptor Descriptor(TypeRef rowType, bool circle = false, bool line = false,
        bool centroid = false, bool inner = false)
    {
        ResultFieldPath Member(string id) => new("rows", new[] { id });
        return new ResultDisplayDescriptor(
            new ResultFieldPath("rows"), Member("identity"), Member("rectangle"), Member("source"), Member("value"), Member("passed"),
            innerRectangle: inner ? Member("inner") : null,
            centroid: centroid ? Member("centroid") : null,
            circle: circle ? Member("circle") : null,
            line: line ? Member("line") : null);
    }

    private static ResultDisplayAppearance Appearance(bool graphic = true, bool centroids = false, bool inner = false)
    {
        var ok = new ResultDisplayColor(0x00, 0xFF, 0x00);
        var ng = new ResultDisplayColor(0xFF, 0x00, 0x00);
        return new ResultDisplayAppearance(new ResultGraphicAppearance(graphic, ok, ng, 1, 2),
            new ResultTextAppearance(false, "", ok, ng, 12, 1, 0, 0),
            Centroids: centroids ? new ResultGraphicAppearance(true, ok, ng, 1, 2) : null,
            InnerRectangle: inner ? new ResultGraphicAppearance(true, ok, ng, 1, 2) : null);
    }

    private static IReadOnlyList<ResultRowProjection> Project(TypeRef rowType, ResultDisplayDescriptor descriptor,
        ResultDisplayAppearance appearance, params Dictionary<string, object?>[] rows)
    {
        var sequence = TypeRef.SequenceOf(rowType);
        var port = new Port("rows", sequence);
        var values = new InputValues(new[] { port },
            new Dictionary<string, object?> { ["rows"] = new SequenceValue(sequence, rows) });
        descriptor.Validate(new ToolSchema(Array.Empty<Port>(), new[] { port }));
        return ResultRowProjectionReader.Project(values.Read("rows"), descriptor, appearance);
    }

    private static Dictionary<string, object?> RectRow(long identity, bool passed) => new()
    {
        ["identity"] = identity, ["passed"] = passed, ["value"] = 1.5d,
        ["source"] = new FrozenRegionResource(Frame, SourceFrame, Array.Empty<RegionRun>()),
        ["rectangle"] = new Dictionary<string, object?>
        {
            ["center"] = new Dictionary<string, object?> { ["x"] = 10d, ["y"] = 20d },
            ["width"] = 30d, ["height"] = 40d, ["angle-degrees"] = 45d
        }
    };

    [Fact]
    public void Rectangle_rows_carry_identity_judgment_and_declared_scalars()
    {
        var rowType = RowType();
        var projected = Project(rowType, Descriptor(rowType), Appearance(), RectRow(7, true), RectRow(8, false));

        Assert.Equal(new long[] { 7, 8 }, projected.Select(row => row.Identity));
        Assert.Equal(new[] { true, false }, projected.Select(row => row.Passed));
        var first = projected[0];
        Assert.Equal(new ResultRowRectangle(new Point2(10, 20), 30, 40, 45), first.Rectangle);
        Assert.Null(first.Circle);
        Assert.Null(first.Line);
        Assert.Null(first.Centroid);
        Assert.Null(first.InnerRectangle);
    }

    [Fact]
    public void Circle_and_line_rows_keep_the_shape_the_row_declares()
    {
        var circleRow = RowType(circle: true);
        var circleValues = RectRow(1, true);
        circleValues["circle"] = new CircleGeometry(Frame, new Point2(50, 60), 12.5);
        var circle = Assert.Single(Project(circleRow, Descriptor(circleRow, circle: true), Appearance(), circleValues));
        Assert.Equal(new Point2(50, 60), circle.Circle!.Center);
        Assert.Equal(12.5, circle.Circle.Radius);
        Assert.Null(circle.Rectangle);

        var lineRow = RowType(line: true);
        var lineValues = RectRow(1, true);
        lineValues["line"] = new LineGeometry(Frame, new Point2(1, 2), new Point2(3, 4));
        var line = Assert.Single(Project(lineRow, Descriptor(lineRow, line: true), Appearance(), lineValues));
        Assert.Equal(new Point2(1, 2), line.Line!.Start);
        Assert.Equal(new Point2(3, 4), line.Line.End);
        Assert.Null(line.Rectangle);
    }

    [Fact]
    public void Centroid_and_inner_rectangle_follow_their_own_declared_visibility()
    {
        var rowType = RowType(centroid: true, inner: true);
        var row = RectRow(1, true);
        row["centroid"] = new PointGeometry(Frame, new Point2(5, 6));
        row["inner"] = new OrientedRectangleGeometry(Frame, new Point2(7, 8), 9, 10, 0.5);

        var visible = Assert.Single(Project(rowType, Descriptor(rowType, centroid: true, inner: true),
            Appearance(centroids: true, inner: true), row));
        Assert.Equal(new Point2(5, 6), visible.Centroid!.Point);
        Assert.Equal(new Point2(7, 8), visible.InnerRectangle!.Center);

        // 显示项关闭时同一份值不再进入投影：可见性只由声明决定，投影不替宿主缓存。
        var hidden = Assert.Single(Project(rowType, Descriptor(rowType, centroid: true, inner: true), Appearance(), row));
        Assert.Null(hidden.Centroid);
        Assert.Null(hidden.InnerRectangle);
    }

    [Fact]
    public void Duplicate_row_identity_aborts_the_projection()
    {
        var rowType = RowType();
        var error = Assert.Throws<InvalidOperationException>(() =>
            Project(rowType, Descriptor(rowType), Appearance(), RectRow(3, true), RectRow(3, false)));
        Assert.Equal("结果显示对象身份重复。", error.Message);
    }

    [Fact]
    public void A_declared_circle_that_the_row_does_not_provide_aborts_the_projection()
    {
        var rowType = RowType(circle: true);
        var error = Assert.Throws<InvalidOperationException>(() =>
            Project(rowType, Descriptor(rowType, circle: true), Appearance(), RectRow(1, true)));
        Assert.Equal("主图形缺少已声明的圆几何。", error.Message);
    }

    [Fact]
    public void A_hidden_graphic_does_not_decode_the_shape_even_when_the_value_is_missing()
    {
        var rowType = RowType(circle: true);
        var projected = Assert.Single(Project(rowType, Descriptor(rowType, circle: true), Appearance(graphic: false), RectRow(1, true)));
        Assert.Null(projected.Circle);
        Assert.Null(projected.Rectangle);
    }

    [Fact]
    public void A_visible_through_line_still_projects_the_line_while_the_line_result_is_hidden()
    {
        // 原厂「贯穿线」与「线结果」平级（IMVSLineFindModuDisplay.xml:18/34），
        // 只勾贯穿线、线结果闭眼时端点仍必须可取，否则贯穿线永远画不出来。
        var rowType = RowType(line: true);
        var row = RectRow(1, true);
        row["line"] = new LineGeometry(Frame, new Point2(1, 2), new Point2(3, 4));
        var appearance = Appearance(graphic: false) with
        {
            ThroughLine = new ResultGraphicAppearance(true, new ResultDisplayColor(0x66, 0xFF, 0x00),
                new ResultDisplayColor(0xFF, 0x00, 0x00), 1, 2)
        };
        var projected = Assert.Single(Project(rowType, Descriptor(rowType, line: true), appearance, row));
        Assert.Equal(new Point2(1, 2), projected.Line!.Start);
        Assert.Equal(new Point2(3, 4), projected.Line.End);
        Assert.Null(projected.Rectangle);
    }

    [Fact]
    public void The_highlight_switch_comes_from_the_declared_graphic_appearance()
    {
        // 原件 Display.xml 的 highLightEnable：为假的对象不参与结果行选中高亮。
        var rowType = RowType();
        var ok = new ResultDisplayColor(0x00, 0xFF, 0x00);
        var ng = new ResultDisplayColor(0xFF, 0x00, 0x00);
        ResultDisplayAppearance Build(bool enabled) => new(
            new ResultGraphicAppearance(true, ok, ng, 1, 2, HighLightEnabled: enabled),
            new ResultTextAppearance(false, "", ok, ng, 12, 1, 0, 0));
        Assert.True(Assert.Single(Project(rowType, Descriptor(rowType), Build(true), RectRow(1, true))).HighlightEnabled);
        Assert.False(Assert.Single(Project(rowType, Descriptor(rowType), Build(false), RectRow(1, true))).HighlightEnabled);
    }
}
