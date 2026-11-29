namespace SunEyeVision.Plugin.Contracts;

/// <summary>
/// ROI 文档里的卡尺几何解读：按形状给出卡尺框排布，没有卡尺形状时按「扇环半径」合成一圈搜索卡尺。
/// 执行端的圆查找/直线查找共用这一份解读，避免各写一遍“文档 → 卡尺框”的映射。
/// <para>
/// <see cref="Detection"/> 是本次生效的检测区域（原厂 ROI 输出那个 rect）；
/// <see cref="ClipToInspection"/> 表示合成出来的卡尺只代表搜索方向、采样点还需按检测区域裁剪
/// （矩形/多边形 ROI 的情形）；用户自己画的卡尺形状不需要再裁剪。
/// </para>
/// 证据：卡尺框排布见 <see cref="RoiCaliperBoxes"/>；形状白名单与扇环半径语义见取证文档 13.2/12.3。
/// </summary>
public sealed record RoiCaliperLayout(
    IReadOnlyList<CaliperBox> Boxes,
    string Kind,
    bool Synthesized,
    CaliperBox Detection,
    Point2 Center,
    double InnerRadius,
    double OuterRadius,
    double StartRadians,
    double EndRadians,
    bool ClipToInspection)
{
    /// <summary>没有任何可用卡尺（例如直线查找拿到不是直线卡尺的 ROI）。</summary>
    public static RoiCaliperLayout Empty { get; } = new(Array.Empty<CaliperBox>(), "none", false,
        new CaliperBox(0, 0, 0, 0, 0), new Point2(0, 0), 0, 0, 0, 0, false);
}

public static class RoiCaliperGeometry
{
    private static readonly string[] CaliperKinds = { "line-caliper", "circle-caliper", "sector-caliper" };

    /// <summary>
    /// 圆查找的卡尺解读，按 ROI 形状分四种来源：
    /// ① 圆卡尺/扇形卡尺——直接用用户画的母线均分；
    /// ② 继承来的扇环/扇区——以扇环中径为卡尺半径、[内径,外径] 为搜索长度，角度沿用扇环起止；
    /// ③ 矩形——以矩形中心为圆心、在 [最小半径, 最大半径] 之间合成一圈卡尺，采样点再按矩形裁剪；
    /// ④ 整图——以图像中心为圆心合成同上搜索环。
    /// </summary>
    public static RoiCaliperLayout ForCircle(RecordValue? document, string group,
        int width, int height, int minimumRadius, int maximumRadius, int count)
    {
        if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "卡尺数量至少为 1。");

        foreach (var shape in CaliperShapes(document, group))
        {
            var kind = shape.Get<string>("kind");
            var center = Point(shape, "center");
            switch (kind)
            {
                case "circle-caliper":
                case "sector-caliper":
                {
                    var radius = shape.Get<double>("radius");
                    var start = shape.Get<double>("start-radians");
                    var end = shape.Get<double>("end-radians");
                    var caliperWidth = shape.Get<double>("caliper-width");
                    var caliperHeight = shape.Get<double>("caliper-height");
                    var boxes = kind == "circle-caliper"
                        ? RoiCaliperBoxes.Circle(center, radius, start, end - start, caliperWidth, caliperHeight,
                            checked((int)shape.Get<long>("caliper-num")))
                        : RoiCaliperBoxes.Sector(center, radius, start, end, caliperWidth, caliperHeight,
                            checked((int)shape.Get<long>("caliper-num")));
                    return new RoiCaliperLayout(boxes, kind, false,
                        Ring(center, radius + caliperHeight / 2d), center, 0, radius, start, end, false);
                }
            }
        }

        var first = FirstExplicitShape(document, group);
        switch (first?.Get<string>("kind"))
        {
            case "annulus":
            case "sector":
            {
                var center = Point(first, "center");
                var inner = first.Get<double>("inner-radius");
                var outer = first.Get<double>("outer-radius");
                var start = first.Get<double>("start-radians");
                var end = first.Get<double>("end-radians");
                if (!(outer > inner)) throw new ArgumentException("检测区域内外径无效。");
                var boxes = RoiCaliperBoxes.Sector(center, (inner + outer) / 2d, start, end,
                    Tangential((inner + outer) / 2d, count), Math.Max(3d, outer - inner), count);
                return new RoiCaliperLayout(boxes, "annulus-ring", true, Ring(center, outer),
                    center, inner, outer, start, end, false);
            }
            case "rectangle":
            case "polygon":
            {
                var center = first.Get<string>("kind") == "rectangle"
                    ? Point(first, "center")
                    : Bounds(first);
                var boxes = SearchRing(center, minimumRadius, maximumRadius, count);
                var detection = first.Get<string>("kind") == "rectangle"
                    ? new CaliperBox(center.X, center.Y, first.Get<double>("width"), first.Get<double>("height"),
                        first.Get<double>("angle-degrees"))
                    : new CaliperBox(center.X, center.Y, 2 * maximumRadius, 2 * maximumRadius, 0);
                return new RoiCaliperLayout(boxes, "ring-in-roi", true, detection,
                    center, minimumRadius, maximumRadius, 0, 2 * Math.PI, true);
            }
        }

        // 整图：以图像中心为圆心合成搜索环。
        var frameCenter = new Point2(width / 2d, height / 2d);
        return new RoiCaliperLayout(SearchRing(frameCenter, minimumRadius, maximumRadius, count),
            "synthesized-ring", true, new CaliperBox(frameCenter.X, frameCenter.Y, width, height, 0),
            frameCenter, minimumRadius, maximumRadius, 0, 2 * Math.PI, false);
    }

    /// <summary>
    /// 直线查找的卡尺解读：用户画的直线卡尺直接用；
    /// 继承来的矩形按长轴方向均分射线（宽沿基线、高＝短边＝搜索长度），采样点按矩形裁剪。
    /// 原厂该工具的 ROI 只有直线卡尺一种形状（<c>IMVSLineFindModuAlgorithmTab.xml:21</c>，无整图）。
    /// </summary>
    public static RoiCaliperLayout ForLine(RecordValue? document, string group, int count)
    {
        if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "卡尺数量至少为 1。");

        foreach (var shape in CaliperShapes(document, group))
        {
            if (shape.Get<string>("kind") != "line-caliper") continue;
            var start = Point(shape, "line-start");
            var end = Point(shape, "line-end");
            var caliperWidth = shape.Get<double>("caliper-width");
            var caliperHeight = shape.Get<double>("caliper-height");
            var boxes = RoiCaliperBoxes.Line(start, end, caliperWidth, caliperHeight,
                checked((int)shape.Get<long>("caliper-num")));
            var angle = Math.Atan2(end.Y - start.Y, end.X - start.X) * 180d / Math.PI;
            var length = Math.Sqrt((end.X - start.X) * (end.X - start.X) + (end.Y - start.Y) * (end.Y - start.Y));
            return new RoiCaliperLayout(boxes, "line-caliper", false,
                new CaliperBox((start.X + end.X) / 2d, (start.Y + end.Y) / 2d, length, caliperHeight, angle),
                new Point2((start.X + end.X) / 2d, (start.Y + end.Y) / 2d), 0, 0, 0, 0, false);
        }

        var first = FirstExplicitShape(document, group);
        if (first?.Get<string>("kind") == "rectangle")
        {
            var center = Point(first, "center");
            var rectWidth = first.Get<double>("width");
            var rectHeight = first.Get<double>("height");
            // 长轴方向即直线走向；矩形角度是宽轴方向（与 CaliperBox 同一口径）。
            var longIsWidth = rectWidth >= rectHeight;
            var angle = first.Get<double>("angle-degrees") + (longIsWidth ? 0d : 90d);
            var length = longIsWidth ? rectWidth : rectHeight;
            var search = longIsWidth ? rectHeight : rectWidth;
            var radians = angle * Math.PI / 180d;
            var dx = Math.Cos(radians);
            var dy = Math.Sin(radians);
            var start = new Point2(center.X - dx * length / 2d, center.Y - dy * length / 2d);
            var end = new Point2(center.X + dx * length / 2d, center.Y + dy * length / 2d);
            var boxes = RoiCaliperBoxes.Line(start, end, Tangential(length, count), Math.Max(3d, search), count);
            return new RoiCaliperLayout(boxes, "ray-in-roi", true,
                new CaliperBox(center.X, center.Y, rectWidth, rectHeight, first.Get<double>("angle-degrees")),
                center, 0, 0, radians, radians, true);
        }

        return RoiCaliperLayout.Empty;
    }

    /// <summary>启用中的卡尺形状（按文档顺序）。</summary>
    public static IEnumerable<RecordValue> CaliperShapes(RecordValue? document, string group)
    {
        foreach (var shape in EnabledShapes(document, group))
            if (CaliperKinds.Contains(shape.Get<string>("kind"), StringComparer.Ordinal)) yield return shape;
    }

    /// <summary>启用中的第一个检测区形状（不含屏蔽区组）。</summary>
    private static RecordValue? FirstExplicitShape(RecordValue? document, string group)
        => EnabledShapes(document, group).FirstOrDefault();

    private static IEnumerable<RecordValue> EnabledShapes(RecordValue? document, string group)
    {
        if (document is null) yield break;
        if (RoiDocumentValue.Coverage(document, group) != RoiDocumentValue.Explicit) yield break;
        foreach (var item in RoiDocumentValue.Items(document, group))
        {
            if (!item.Get<bool>("enabled")) continue;
            yield return item.Get<RecordValue>("shape");
        }
    }

    /// <summary>整圆搜索环：半径取 [最小, 最大] 中值，搜索长度＝半径跨度，宽＝切向间距的一半。</summary>
    private static IReadOnlyList<CaliperBox> SearchRing(Point2 center, int minimumRadius, int maximumRadius, int count)
    {
        if (minimumRadius < 1 || maximumRadius < minimumRadius)
            throw new ArgumentException("扇环半径范围无效：最小半径必须 ≥1 且不大于最大半径。");
        var radius = (minimumRadius + maximumRadius) / 2d;
        var band = Math.Max(3d, maximumRadius - minimumRadius);
        return RoiCaliperBoxes.Circle(center, radius, 0, 2 * Math.PI, Tangential(radius, count), band, count);
    }

    /// <summary>卡尺框的切向宽度：取相邻卡尺间距的一半，避免相邻框在圆周/基线上重叠。</summary>
    private static double Tangential(double radius, int count)
        => Math.Max(2d, 2 * Math.PI * radius / count * 0.5);

    /// <summary>整圆的轴向对齐外接框（检测区域输出用）。</summary>
    private static CaliperBox Ring(Point2 center, double radius)
        => new(center.X, center.Y, 2 * radius, 2 * radius, 0);

    private static Point2 Bounds(RecordValue polygon)
    {
        var vertices = polygon.Get<SequenceValue>("vertices").Cast<RecordValue>().ToArray();
        if (vertices.Length == 0) throw new ArgumentException("检测区域多边形没有顶点。");
        var xs = vertices.Select(point => point.Get<double>("x")).ToArray();
        var ys = vertices.Select(point => point.Get<double>("y")).ToArray();
        return new Point2((xs.Min() + xs.Max()) / 2d, (ys.Min() + ys.Max()) / 2d);
    }

    private static Point2 Point(RecordValue shape, string member)
    {
        var point = shape.Get<RecordValue>(member);
        return new Point2(point.Get<double>("x"), point.Get<double>("y"));
    }
}
