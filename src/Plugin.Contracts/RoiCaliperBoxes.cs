namespace SunEyeVision.Plugin.Contracts;

/// <summary>
/// 卡尺框的几何：中心、宽高（图像像素）与倾角（度，图像坐标系）。
/// 原厂把卡尺框画成“沿基线均分的 N 个旋转矩形”，显示层与执行层必须用同一份排布，
/// 否则画面上看到的框与算法实际采样的位置不一致。
/// </summary>
public readonly record struct CaliperBox(double CenterX, double CenterY, double Width, double Height, double AngleDegrees);

/// <summary>
/// 卡尺框排布：从已迁入的原厂控件算法中提取的中立实现，供参数页、结果区与执行层共用。
/// 证据：
/// ① 直线卡尺 <c>LineCaliperROI.cs:483-519</c>——中心 = start + (end-start)·i/(N+1)（i=1..N），
///    框宽高取 CaliperWidth/CaliperHeight，框角取基线方向角；
/// ② 圆形/扇形卡尺 <c>CircleCaliperROI.cs:530-556</c>——等分 360°/N，第 i 个中心角
///    = 360/N·(i-1) + 360/N/2 + StartAngle，中心落在圆弧上，框角取该位置的径向角；
/// ③ 字段与校验：<c>src/Plugin.Wpf/Regions/RoiGeometryEditing.cs:104-109</c>（宽≥1、高≥3、数量≥1）。
/// </summary>
public static class RoiCaliperBoxes
{
    /// <summary>直线卡尺：沿 start→end 均分，首尾各留半个间距。</summary>
    public static IReadOnlyList<CaliperBox> Line(Point2 start, Point2 end, double width, double height, int count)
    {
        ValidateCountWidthHeight(count, width, height);
        var dx = end.X - start.X;
        var dy = end.Y - start.Y;
        var length = Math.Sqrt(dx * dx + dy * dy);
        if (length < 1e-12) throw new ArgumentException("卡尺端点不能重合。", nameof(end));
        var angle = Math.Atan2(dy, dx) * 180d / Math.PI;
        var boxes = new CaliperBox[count];
        for (var index = 1; index <= count; index++)
        {
            var ratio = (double)index / (count + 1);
            boxes[index - 1] = new CaliperBox(
                start.X + dx * ratio, start.Y + dy * ratio, width, height, angle);
        }
        return boxes;
    }

    /// <summary>
    /// 圆形卡尺：沿整圆等分。角度按图像坐标（X 向右、Y 向下）计算，
    /// 与 <c>CircleCaliperROI</c> 的 RotateTransform 同一约定。
    /// </summary>
    public static IReadOnlyList<CaliperBox> Circle(Point2 center, double radius, double startRadians,
        double sweepRadians, double width, double height, int count)
    {
        ValidateCountWidthHeight(count, width, height);
        if (!(radius > 0)) throw new ArgumentException("卡尺半径必须大于 0。", nameof(radius));
        var sweep = sweepRadians;
        if (sweep <= 0) throw new ArgumentException("卡尺角度范围必须大于 0。", nameof(sweepRadians));
        var boxes = new CaliperBox[count];
        var step = sweep / count;
        for (var index = 0; index < count; index++)
        {
            // 原厂从“第一格的一半”起算（CircleCaliperROI.cs:533 的 (num3-1)+num2/2）。
            var angle = startRadians + step * index + step / 2d;
            var x = center.X + radius * Math.Cos(angle);
            var y = center.Y + radius * Math.Sin(angle);
            boxes[index] = new CaliperBox(x, y, width, height, angle * 180d / Math.PI);
        }
        return boxes;
    }

    /// <summary>扇形卡尺：与圆形同一排布，只是角度范围由 ROI 的起止角决定。</summary>
    public static IReadOnlyList<CaliperBox> Sector(Point2 center, double radius, double startRadians,
        double endRadians, double width, double height, int count)
    {
        var sweep = endRadians - startRadians;
        if (sweep < 0) sweep += 2 * Math.PI;
        if (sweep <= 0) throw new ArgumentException("卡尺角度范围必须大于 0。", nameof(endRadians));
        return Circle(center, radius, startRadians, sweep, width, height, count);
    }

    private static void ValidateCountWidthHeight(int count, double width, double height)
    {
        if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "卡尺数量至少为 1。");
        if (!(width >= 1)) throw new ArgumentOutOfRangeException(nameof(width), "卡尺宽度不能小于 1。");
        if (!(height >= 3)) throw new ArgumentOutOfRangeException(nameof(height), "卡尺高度不能小于 3。");
    }
}
