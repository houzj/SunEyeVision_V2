using HalconDotNet;

namespace SunEyeVision.HalAdapter;

/// <summary>
/// 卡尺边缘点集的拟合（HALCON 轮廓拟合算子）。与原厂“初始拟合/拟合方式”的映射：
/// 拟合方式 1=最小二乘、2=Huber、3=Tukey；初始拟合 1=全局直接解、2=局部迭代解
/// （圆用 <c>algebraic</c>/<c>geometric</c> 区分，直线两者都是最小二乘，HALCON 没有对应分支）。
/// 原厂内部为 IPP 自研库，这里只保证参数语义与输出口径一致，不声称逐值同构（取证文档第十四节）。
/// </summary>
public static class CaliperFitting
{
    /// <summary>拟合圆：圆心、半径与径向均方根误差（像素）。</summary>
    public readonly record struct CircleFit(double CenterX, double CenterY, double Radius, double Error);

    /// <summary>拟合直线段：两端点、方向角（度）与到拟合线的均方根距离（像素）。</summary>
    public readonly record struct LineFit(double StartX, double StartY, double EndX, double EndY,
        double AngleDegrees, double Error);

    public static CircleFit FitCircle(IReadOnlyList<CaliperEdge> edges, string algorithm)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithm);
        if (edges.Count < 3) throw new InvalidOperationException($"圆拟合至少需要 3 个边缘点，当前 {edges.Count} 个。");
        var cx = edges.Average(edge => edge.Column);
        var cy = edges.Average(edge => edge.Row);
        var scale = edges.Max(edge => Math.Sqrt((edge.Column - cx) * (edge.Column - cx) + (edge.Row - cy) * (edge.Row - cy)));
        if (!double.IsFinite(scale) || scale < 1e-6) throw new InvalidOperationException("圆拟合退化：边缘点重合。");
        // 以均值中心归一化并按极角排序，未闭合的点集也能得到一个稳定的圆模型。
        var ordered = edges.OrderBy(edge => Math.Atan2(edge.Row - cy, edge.Column - cx)).ToArray();
        using var rows = new HTuple(ordered.Select(edge => (edge.Row - cy) / scale).ToArray());
        using var columns = new HTuple(ordered.Select(edge => (edge.Column - cx) / scale).ToArray());
        HOperatorSet.GenContourPolygonXld(out var contour, rows, columns);
        using (contour)
        {
            HOperatorSet.FitCircleContourXld(contour, algorithm, -1, 0.0, 0, 3, 2.0,
                out var row, out var column, out var radius, out var start, out var end, out var order);
            using (row) using (column) using (radius) using (start) using (end) using (order)
            {
                if (row.Length != 1 || column.Length != 1 || radius.Length != 1)
                    throw new InvalidOperationException($"{algorithm} 未返回唯一的圆模型。");
                var centerX = cx + column.D * scale;
                var centerY = cy + row.D * scale;
                var r = radius.D * scale;
                if (!double.IsFinite(centerX) || !double.IsFinite(centerY) || !double.IsFinite(r) || !(r > 0))
                    throw new InvalidOperationException($"{algorithm} 返回了无效的圆心或半径。");
                var error = Math.Sqrt(edges.Average(edge =>
                {
                    var dx = edge.Column - centerX;
                    var dy = edge.Row - centerY;
                    var residual = Math.Sqrt(dx * dx + dy * dy) - r;
                    return residual * residual;
                }));
                if (!double.IsFinite(error)) throw new InvalidOperationException("圆拟合残差包含非有限结果。");
                return new CircleFit(centerX, centerY, r, error);
            }
        }
    }

    public static LineFit FitLine(IReadOnlyList<CaliperEdge> edges, string algorithm)
    {
        ArgumentNullException.ThrowIfNull(edges);
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithm);
        if (edges.Count < 2) throw new InvalidOperationException($"直线拟合至少需要 2 个边缘点，当前 {edges.Count} 个。");
        var cx = edges.Average(edge => edge.Column);
        var cy = edges.Average(edge => edge.Row);
        using var rows = new HTuple(edges.Select(edge => edge.Row - cy).ToArray());
        using var columns = new HTuple(edges.Select(edge => edge.Column - cx).ToArray());
        HOperatorSet.GenContourPolygonXld(out var contour, rows, columns);
        using (contour)
        {
            HOperatorSet.FitLineContourXld(contour, algorithm, -1, 0, 3, 2.0,
                out var rowBegin, out var columnBegin, out var rowEnd, out var columnEnd,
                out var normalRow, out var normalColumn, out var distance);
            using (rowBegin) using (columnBegin) using (rowEnd) using (columnEnd)
            using (normalRow) using (normalColumn) using (distance)
            {
                if (normalRow.Length != 1 || normalColumn.Length != 1 || distance.Length != 1)
                    throw new InvalidOperationException($"{algorithm} 未返回唯一的直线方程。");
                var norm = Math.Sqrt(normalRow.D * normalRow.D + normalColumn.D * normalColumn.D);
                if (!double.IsFinite(norm) || norm < 1e-12 || !double.IsFinite(distance.D))
                    throw new InvalidOperationException($"{algorithm} 返回了无效的直线方程。");
                // HALCON 的直线方程：nx*(x-cx') + ny*(y-cy') = dist（归一化坐标）。
                var nx = normalColumn.D / norm;
                var ny = normalRow.D / norm;
                var offset = distance.D / norm;
                var error = Math.Sqrt(edges.Average(edge =>
                {
                    var residual = (edge.Column - cx) * nx + (edge.Row - cy) * ny - offset;
                    return residual * residual;
                }));
                var startX = cx + columnBegin.D;
                var startY = cy + rowBegin.D;
                var endX = cx + columnEnd.D;
                var endY = cy + rowEnd.D;
                if (!double.IsFinite(error) || startX == endX && startY == endY)
                    throw new InvalidOperationException($"{algorithm} 返回了退化的直线段。");
                var angle = Math.Atan2(endY - startY, endX - startX) * 180d / Math.PI;
                return new LineFit(startX, startY, endX, endY, angle, error);
            }
        }
    }

    /// <summary>
    /// 圆心拟合算法：初始拟合 1=全局 2=局部，拟合方式 1=最小二乘 2=Huber 3=Tukey。
    /// HALCON 的 <c>fit_circle_contour_xld</c> 只接受 algebraic/geometric/geohuber/geotukey/atukey
    /// （实测 <c>huber</c>/<c>tukey</c> 会报 #1301），因此 Huber 两档都落到 geohuber，
    /// 全局 Tukey 用 atukey（algebraic 初值 + Tukey 权）、局部 Tukey 用 geotukey。
    /// </summary>
    public static string CircleAlgorithm(int initType, int fitFun) => (initType, fitFun) switch
    {
        (1, 1) => "algebraic",
        (2, 1) => "geometric",
        (1, 2) or (2, 2) => "geohuber",
        (1, 3) => "atukey",
        (2, 3) => "geotukey",
        _ => throw new ArgumentOutOfRangeException(nameof(fitFun), "初始拟合/拟合方式取值无效。")
    };

    /// <summary>
    /// 直线拟合算法：<c>fit_line_contour_xld</c> 接受 algebraic/geometric/huber/tukey/gauss
    /// （实测）。拟合方式 1=最小二乘按初始拟合分 algebraic/geometric，
    /// 2/3 落 Huber/Tukey，HALCON 该算子没有这两档的几何分支。
    /// </summary>
    public static string LineAlgorithm(int initType, int fitFun) => (initType, fitFun) switch
    {
        (1, 1) => "algebraic",
        (2, 1) => "geometric",
        (_, 2) => "huber",
        (_, 3) => "tukey",
        _ => throw new ArgumentOutOfRangeException(nameof(fitFun), "拟合方式取值无效。")
    };
}
