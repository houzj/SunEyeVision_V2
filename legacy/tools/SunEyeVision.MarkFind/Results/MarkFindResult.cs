using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.MarkFind.Runtime;

public sealed record MarkFindBox(double CenterX, double CenterY, double Width, double Height, double AngleDegrees);

/// <summary>一次成功调用产生的单条匹配结果；资源、判定与几何都属于同一次调用。</summary>
public sealed record MarkFindMeasurement(
    long ElementId,
    double CenterX,
    double CenterY,
    double AngleDegrees,
    double Score,
    double Scale,
    MarkFindBox Box,
    IReadOnlyList<Point2> Outline,
    IReadOnlyRegion Region,
    bool Passed,
    IReadOnlyList<string> FailedLimits);

/// <summary>原件输出的中立投影。</summary>
public sealed record MarkFindResultProjection(
    int ModuleStatus,
    double ModuleRunTime,
    int Count,
    IReadOnlyList<float> Scores,
    IReadOnlyList<Point2> MatchPoints,
    IReadOnlyList<float> Angles,
    IReadOnlyList<float> ScaleX,
    IReadOnlyList<float> ScaleY,
    IReadOnlyList<MarkFindBox> Boxes,
    RecordValue? OutlinePoints,
    RecordValue? OutputFixture,
    IReadOnlySet<string> Unavailable)
{
    public static MarkFindResultProjection Create(IReadOnlyList<MarkFindMeasurement> measurements, bool modulePassed,
        double runTimeMilliseconds, RecordValue? fixture)
    {
        var unavailable = new HashSet<string>(StringComparer.Ordinal);
        var outline = Outline(measurements);
        if (outline is null) unavailable.Add(nameof(OutlinePoints));
        return new(
            ModuleStatus: modulePassed ? 1 : 0,
            ModuleRunTime: runTimeMilliseconds,
            Count: measurements.Count,
            Scores: Array.AsReadOnly(measurements.Select(item => (float)item.Score).ToArray()),
            MatchPoints: Array.AsReadOnly(measurements.Select(item => new Point2(item.CenterX, item.CenterY)).ToArray()),
            Angles: Array.AsReadOnly(measurements.Select(item => (float)item.AngleDegrees).ToArray()),
            // 原厂 RangScale/RangScaleX/RangScaleY 均 IsAbandon（不搜索缩放），
            // 因此 X/Y 尺度都等于模型尺度（MarkFindSession 给出的常量 1）。
            ScaleX: Array.AsReadOnly(measurements.Select(item => (float)item.Scale).ToArray()),
            ScaleY: Array.AsReadOnly(measurements.Select(item => (float)item.Scale).ToArray()),
            Boxes: Array.AsReadOnly(measurements.Select(item => item.Box).ToArray()),
            OutlinePoints: outline,
            OutputFixture: fixture,
            Unavailable: unavailable);
    }

    private static RecordValue? Outline(IReadOnlyList<MarkFindMeasurement> measurements)
    {
        var count = measurements.Sum(item => item.Outline.Count);
        if (count == 0) return null;
        var x = new double[count];
        var y = new double[count];
        var index = new long[count];
        var position = 0;
        for (var match = 0; match < measurements.Count; match++)
            foreach (var point in measurements[match].Outline)
            {
                x[position] = (float)point.X;
                y[position] = (float)point.Y;
                index[position++] = match;
            }
        return new(MarkFindSchema.OutlineSetType, new Dictionary<string, object?>
        {
            ["x"] = x, ["y"] = y, ["match-index"] = index, ["count"] = (long)count
        });
    }
}

/// <summary>
/// 标记查找的输出对象。调用成功即构造完整声明，输出资源所有权随本次调用的输出作用域释放。
/// </summary>
public sealed class MarkFindOutput : IToolOutput, IDisposable, IToolResultRecordOutput, IToolResultGeometryOutput,
    IToolResultOutlineOutput
{
    private readonly IReadOnlyList<IDisposable> _owned;
    private readonly Dictionary<string, object?> _values;
    private int _disposed;

    public MarkFindOutput(MarkFindSettings settings, MarkFindResultProjection projection,
        IReadOnlyList<MarkFindMeasurement> measurements, IReadOnlyList<string> limitMessages,
        ResultGeometrySnapshot geometry, IReadOnlyList<IDisposable> owned,
        IReadOnlyImage? maskImage = null)
    {
        Settings = settings;
        Projection = projection;
        Measurements = measurements;
        LimitMessages = limitMessages;
        ResultGeometry = geometry;
        MaskImage = maskImage;
        ResultOutline = BuildOutline(measurements, geometry.SourceFrame);
        _owned = owned.Distinct<IDisposable>(ReferenceEqualityComparer.Instance).ToArray();
        _values = BuildValues();
        _ = new InputValues(MarkFindSchema.Outputs, _values);
    }

    public MarkFindSettings Settings { get; }
    /// <summary>输出掩膜（原厂 OutMask）：仅当「输出掩膜图像」开关打开且存在匹配时非空。</summary>
    public IReadOnlyImage? MaskImage { get; }
    /// <summary>系统级轮廓点（原件 MatchOutlinePoints 的统一点集形态）。</summary>
    public ResultOutlineSet? ResultOutline { get; }
    public MarkFindResultProjection Projection { get; }
    private static ResultOutlineSet? BuildOutline(IReadOnlyList<MarkFindMeasurement> measurements,
        ImageFrameAddress frame)
    {
        var points = new List<Point2>();
        var indices = new List<int>();
        var scores = new List<float>();
        for (var match = 0; match < measurements.Count; match++)
            foreach (var point in measurements[match].Outline)
            {
                points.Add(point);
                indices.Add(match);
                scores.Add(measurements[match].Passed ? 0f : 2f);
            }
        return points.Count == 0 ? null : new ResultOutlineSet(frame, points, indices, scores);
    }
    public IReadOnlyList<MarkFindMeasurement> Measurements { get; }
    public IReadOnlyList<string> LimitMessages { get; }
    public ResultGeometrySnapshot ResultGeometry { get; }
    public bool IsPass => Projection.ModuleStatus != 0;

    public IReadOnlyDictionary<string, object?> ToValues()
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        return _values;
    }

    private Dictionary<string, object?> BuildValues()
    {
        var projection = Projection;
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            [MarkFindSchema.RunTime] = (double)(float)projection.ModuleRunTime,
            [MarkFindSchema.Status] = (long)projection.ModuleStatus,
            [MarkFindSchema.Count] = (long)projection.Count,
            [MarkFindSchema.Scores] = Numbers(MarkFindSchema.Scores, projection.Scores),
            [MarkFindSchema.MatchPoints] = new SequenceValue(
                MarkFindSchema.Outputs.Single(port => port.Id == MarkFindSchema.MatchPoints).Type,
                projection.MatchPoints.Select(point => (object?)MarkFindSchema.Point(point.X, point.Y))),
            [MarkFindSchema.Angles] = Numbers(MarkFindSchema.Angles, projection.Angles),
            [MarkFindSchema.ScaleX] = Numbers(MarkFindSchema.ScaleX, projection.ScaleX),
            [MarkFindSchema.ScaleY] = Numbers(MarkFindSchema.ScaleY, projection.ScaleY),
            [MarkFindSchema.Boxes] = new SequenceValue(
                MarkFindSchema.Outputs.Single(port => port.Id == MarkFindSchema.Boxes).Type,
                projection.Boxes.Select(Box)),
            [MarkFindSchema.OutlinePoints] = projection.OutlinePoints,
            [MarkFindSchema.OutputFixture] = projection.OutputFixture,
            [MarkFindSchema.Mask] = MaskImage is null ? null : MarkFindSchema.FreezeMask(MaskImage),
            [MarkFindSchema.Rows] = Rows()
        };
    }

    private SequenceValue Numbers(string portId, IReadOnlyList<float> values)
        => new(MarkFindSchema.Outputs.Single(port => port.Id == portId).Type, values.Select(value => (object?)(double)value));

    private static RecordValue Box(MarkFindBox box)
        => MarkFindSchema.FreezeBox(box.CenterX, box.CenterY, box.Width, box.Height, box.AngleDegrees);

    private SequenceValue Rows()
        => new(MarkFindSchema.RowsType, Measurements.Select(measurement => (object?)Row(measurement)));

    private static RecordValue Row(MarkFindMeasurement measurement)
        => new(MarkFindSchema.ResultType, new Dictionary<string, object?>
        {
            ["element-id"] = measurement.ElementId,
            ["match-point"] = MarkFindSchema.Point(measurement.CenterX, measurement.CenterY),
            ["center-x"] = measurement.CenterX,
            ["center-y"] = measurement.CenterY,
            ["angle-degrees"] = measurement.AngleDegrees,
            ["score"] = measurement.Score,
            ["box"] = MarkFindSchema.FreezeBox(measurement.Box.CenterX, measurement.Box.CenterY,
                measurement.Box.Width, measurement.Box.Height, measurement.Box.AngleDegrees),
            ["region"] = measurement.Region,
            ["outline"] = new SequenceValue(TypeRef.SequenceOf(MarkFindSchema.PointType),
                measurement.Outline.Select(point => (object?)MarkFindSchema.Point(point.X, point.Y))),
            ["judgment-passed"] = measurement.Passed,
            ["failed-limits"] = new SequenceValue(TypeRef.SequenceOf(DataType.Text),
                measurement.FailedLimits.Select(text => (object?)text))
        });

    public IEnumerable<string> DescribeResultRecords()
    {
        yield return $"匹配个数：{Projection.Count}";
        if (Projection.Count > 0) yield return $"最高分数：{Projection.Scores.Max():0.###}";
        foreach (var message in LimitMessages) yield return message;
    }

    /// <summary>本次调用产生的输出资源由本对象独占；重复释放按幂等处理。</summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0) return;
        var errors = new List<Exception>();
        foreach (var owned in _owned)
            try { owned.Dispose(); } catch (Exception error) { errors.Add(error); }
        if (errors.Count != 0) throw new AggregateException("MarkFind 输出资源释放失败。", errors);
    }
}
