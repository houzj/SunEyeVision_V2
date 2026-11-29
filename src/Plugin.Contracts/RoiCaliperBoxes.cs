namespace SunEyeVision.Plugin.Contracts;

/// <summary>
/// 卡尺框的几何：中心、宽高（图像像素）与倾角（度，图像坐标系）。
/// 原厂把卡尺框画成“沿基线均分的 N 个旋转矩形”，显示层与执行层必须用同一份排布，
/// 否则画面上看到的框与算法实际采样的位置不一致。
/// <para>
/// <b>角度口径（三条消费链共用，不得各写一套）：</b>
/// <see cref="AngleDegrees"/> 是<b>宽轴</b>的方向角（图像坐标，屏幕顺时针为正），
/// <see cref="Width"/> 沿该轴、<see cref="Height"/> 垂直于它（＝卡尺搜索方向）。
/// 于是栅格化（<c>GenRectangle2(phi=-angle, length1=宽/2, length2=高/2)</c>）、
/// 卡尺剖面测量（剖面垂直于宽轴）与结果显示的旋转矩形三者方向一致。
/// </para>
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
    /// 圆形卡尺：沿整圆等分。中心角按图像坐标（X 向右、Y 向下）计算，
    /// 与 <c>CircleCaliperROI</c> 的 RotateTransform 同一约定；
    /// 框的宽轴沿<b>切向</b>（径向角 +90°），高（搜索方向）沿径向。
    /// 证据：<c>CircleCaliperROI.cs:531-551</c> 的矩形按 <c>GetRotate(point)</c> 旋转、
    /// <c>:579-584</c> 该旋转角＝径向角 +90°（右侧 0° 处旋转 90°，宽轴朝下＝切向）。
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
            // 原厂旋转角来自 Vector.AngleBetween（CircleCaliperROI.cs:574-579），取值落在 (-180,180]，
            // 因此这里也归一到同一区间：315° 处应为 45°，而不是 405°。
            boxes[index] = new CaliperBox(x, y, width, height, NormalizeDegrees((angle + Math.PI / 2d) * 180d / Math.PI));
        }
        return boxes;
    }

    private static double NormalizeDegrees(double degrees)
    {
        var value = degrees % 360d;
        if (value > 180d) value -= 360d;
        if (value <= -180d) value += 360d;
        return value;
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
