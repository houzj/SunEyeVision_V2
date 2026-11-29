using HalconDotNet;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.HalAdapter;

/// <summary>一条卡尺剖面上的边缘点：卡尺序号、图像坐标、幅度与沿剖面的带符号偏移（0＝剖面中心）。</summary>
public readonly record struct CaliperEdge(int Box, double Row, double Column, double Amplitude, double Offset);

/// <summary>卡尺测量参数（与原厂参数页字段一一对应，见各工具 Settings 注释）。</summary>
public sealed record CaliperMeasureOptions
{
    /// <summary>剖面平滑（原厂「滤波尺寸」的一半，HALCON sigma 下限 0.4）。</summary>
    public double Sigma { get; init; } = 1;
    /// <summary>边缘幅度阈值（原厂「边缘阈值」1..255，直接作为灰度差阈值）。</summary>
    public double Threshold { get; init; } = 15;
    /// <summary>极性：1 从黑到白、2 从白到黑、3 任意（对应 HALCON Transition）。</summary>
    public int Polarity { get; init; } = 3;
    /// <summary>同一剖面上取哪一条边缘：1 最强、2 第一条、3 最后一条、4 离剖面中心最近。</summary>
    public int Select { get; init; } = 1;
    /// <summary>反向查找：交换「第一条/最后一条」的方向语义。</summary>
    public bool Revert { get; init; }
}

/// <summary>
/// 卡尺剖面测量：把契约层的卡尺框（<see cref="RoiCaliperBoxes"/>）转成 HALCON 测量矩形，
/// 沿剖面找边缘并按原厂「边缘类型/极性」规则挑一条。等价于原厂 MVD 家族库的卡尺求边，
/// 用 HALCON 的 measure 算子实现（原厂内部为 IPP 自研，见取证文档第十四节）。
/// <para>
/// 方向口径（实测 HALCON <c>measure_pos</c> 行为，不是按文档字面推断）：剖面沿测量矩形的
/// <c>phi</c> 方向、长度＝<c>2*length1</c>；<c>length2</c> 是垂直剖面的半宽。
/// 卡尺的搜索方向垂直于宽轴，因此 <c>phi</c> 取「宽轴角 +90°」（图像坐标顺时针为正，HALCON 取负），
/// <c>length1</c>＝卡尺高度一半（搜索长度），<c>length2</c>＝卡尺宽度一半。
/// </para>
/// </summary>
public static class CaliperMeasure
{
    /// <param name="boxes">卡尺框（宽=沿基线、高=搜索长度，单位像素）。</param>
    /// <param name="gray">灰度图。</param>
    /// <param name="options">测量参数。</param>
    /// <param name="accept">可选过滤：返回 false 的边缘点被丢弃（例如落在屏蔽区内的点）。</param>
    public static IReadOnlyList<CaliperEdge> Find(IReadOnlyList<CaliperBox> boxes, HImage gray,
        CaliperMeasureOptions options, Func<double, double, bool>? accept = null)
    {
        ArgumentNullException.ThrowIfNull(boxes);
        ArgumentNullException.ThrowIfNull(gray);
        ArgumentNullException.ThrowIfNull(options);
        if (boxes.Count == 0) return Array.Empty<CaliperEdge>();
        HOperatorSet.GetImageSize(gray, out var widthTuple, out var heightTuple);
        int width, height;
        using (widthTuple) using (heightTuple) { width = widthTuple.I; height = heightTuple.I; }

        var transition = options.Polarity switch
        {
            1 => "positive",
            2 => "negative",
            3 => "all",
            _ => throw new ArgumentOutOfRangeException(nameof(options), "边缘极性只能是 1/2/3。")
        };
        var threshold = Math.Max(1, options.Threshold);
        var edges = new List<CaliperEdge>(boxes.Count);
        for (var index = 0; index < boxes.Count; index++)
        {
            var box = boxes[index];
            // 搜索方向＝宽轴 +90°（图像坐标顺时针为正）；HALCON 的 phi 反向，故整体取负。
            var phi = -(box.AngleDegrees + 90d) * Math.PI / 180d;
            // Gauss 滤波核必须短于剖面：剖面长＝卡尺高度，sigma 上限按 (高-1)/6 收紧，
            // 保证合法的窄卡尺（高下限 3）不会触发 measure_pos 的 #3022。
            var sigma = Math.Clamp(Math.Max(0.4, options.Sigma), 0.4, Math.Max(0.4, (box.Height - 1) / 6d));
            HOperatorSet.GenMeasureRectangle2(box.CenterY, box.CenterX, phi,
                box.Height / 2d, box.Width / 2d, width, height, "bilinear", out var measure);
            try
            {
                HOperatorSet.MeasurePos(gray, measure, sigma, threshold, transition, "all",
                    out var rows, out var columns, out var amplitudes, out var distances);
                using (rows) using (columns) using (amplitudes) using (distances)
                {
                    var count = rows.Length;
                    if (count == 0) continue;
                    var row = rows.DArr;
                    var column = columns.DArr;
                    var amplitude = amplitudes.DArr;
                    // 剖面方向＝宽轴的法向；投影得到“离剖面中心多远”，供「靠中间」判据使用。
                    var radians = box.AngleDegrees * Math.PI / 180d;
                    var normalX = -Math.Sin(radians);
                    var normalY = Math.Cos(radians);
                    var offset = new double[count];
                    for (var at = 0; at < count; at++)
                        offset[at] = (column[at] - box.CenterX) * normalX + (row[at] - box.CenterY) * normalY;
                    var pick = Pick(options.Select, options.Revert, amplitude, offset, count);
                    if (pick < 0) continue;
                    if (accept is not null && !accept(row[pick], column[pick])) continue;
                    edges.Add(new CaliperEdge(index, row[pick], column[pick], amplitude[pick], offset[pick]));
                }
            }
            finally
            {
                HOperatorSet.CloseMeasure(measure);
                measure.Dispose();
            }
        }
        return edges;
    }

    /// <summary>按原厂「边缘类型」规则在同一剖面的候选边缘中挑一条；反向查找只影响首/末方向。</summary>
    private static int Pick(int select, bool revert, double[] amplitudes, double[] offsets, int count)
        => select switch
        {
            1 => IndexOfMax(amplitudes, count),
            // 第一条 / 最后一条沿剖面顺序；「直线查找反向」把两端对调。
            2 => revert ? count - 1 : 0,
            3 => revert ? 0 : count - 1,
            4 => IndexOfNearest(offsets, count),
            _ => throw new ArgumentOutOfRangeException(nameof(select), "边缘类型只能是 1..4。")
        };

    private static int IndexOfMax(double[] values, int count)
    {
        var best = 0;
        for (var index = 1; index < count; index++)
            if (values[index] > values[best]) best = index;
        return best;
    }

    private static int IndexOfNearest(double[] offsets, int count)
    {
        var best = 0;
        for (var index = 1; index < count; index++)
            if (Math.Abs(offsets[index]) < Math.Abs(offsets[best])) best = index;
        return best;
    }
}
