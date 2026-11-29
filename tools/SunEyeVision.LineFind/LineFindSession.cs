using System.Diagnostics;
using HalconDotNet;
using SunEyeVision.HalAdapter;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Tool.LineFind.Runtime;

/// <summary>
/// 一次直线查找调用。算法按 HALCON 卡尺测量 + 直线拟合实现（原厂内部为 IPP 自研库，见取证文档第十四节），
/// 架构与参数语义保持与原厂一致：
/// ROI（直线卡尺；继承矩形时按长轴方向均分射线）→ 卡尺剖面求边（极性/阈值/滤波/边缘类型/反向）
/// → 剔除异常点（剔除点数/剔除距离）→ 直线拟合（初始拟合/拟合方式）→ 角度归一化 → 判据。
/// 参数逐项含义见 <see cref="LineFindSettings"/> 与 <see cref="LineFindFields"/> 注释；
/// 「投影宽度」目前不参与计算（未实现项在取证文档 14 节记录，不静默当作已生效）。
/// </summary>
internal sealed class LineFindSession : IToolSession<LineFindSettings, LineFindOutput>, IReusableToolSession
{
    private int _disposed;

    public ValueTask DisposeAsync()
    {
        Interlocked.Exchange(ref _disposed, 1);
        return ValueTask.CompletedTask;
    }

    public ValueTask<ToolOutcome<LineFindOutput>> ExecuteAsync(ToolInvocation<LineFindSettings> invocation)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentNullException.ThrowIfNull(invocation);
        try
        {
            return ValueTask.FromResult(Execute(invocation));
        }
        catch (OperationCanceledException)
        {
            return ValueTask.FromResult(ToolOutcome<LineFindOutput>.Failed("LINEFIND_CANCELLED", "直线查找已取消。"));
        }
        catch (LineFindCapabilityException error)
        {
            return ValueTask.FromResult(ToolOutcome<LineFindOutput>.Failed(error.Code, error.Message));
        }
        catch (Exception error)
        {
            return ValueTask.FromResult(ToolOutcome<LineFindOutput>.Failed("LINEFIND_EXECUTION", error.Message));
        }
    }

    private static ToolOutcome<LineFindOutput> Execute(ToolInvocation<LineFindSettings> invocation)
    {
        var started = Stopwatch.GetTimestamp();
        var settings = invocation.Settings.Freeze();
        var errors = settings.Validate();
        if (errors.Count != 0)
            throw new LineFindCapabilityException("LINEFIND_SETTINGS_INVALID",
                string.Join("；", errors.Select(error => error.Message)));
        var cancellation = invocation.Context.Cancellation;
        cancellation.ThrowIfCancellationRequested();

        var inputs = invocation.Inputs;
        if (!inputs.Contains(LineFindSchema.ImageInput))
            throw new LineFindCapabilityException("LINEFIND_IMAGE_REQUIRED", "缺少本轮冻结的输入图像。");
        var image = inputs.Get<IReadOnlyImage?>(LineFindSchema.ImageInput)
            ?? throw new LineFindCapabilityException("LINEFIND_IMAGE_REQUIRED", "缺少本轮冻结的输入图像。");
        ResourceContractRules.ValidateImage(image);

        using var native = HalconResourceBridge.CopyImage(image);
        cancellation.ThrowIfCancellationRequested();

        HImage gray;
        try { gray = HalconImageAdmission.Gray(native); }
        catch (NotSupportedException error)
        {
            throw new LineFindCapabilityException("LINEFIND_PIXEL_FORMAT", error.Message);
        }

        using (gray)
        using (var domain = gray.GetDomain())
        {
            var document = ReadDocument(inputs);
            var layout = RoiCaliperGeometry.ForLine(document, RoiDocumentValue.Inspection, settings.RayNum);
            if (layout.Boxes.Count == 0)
                throw new LineFindCapabilityException("LINEFIND_ROI_REQUIRED",
                    "检测区域没有可用的卡尺：请在 ROI 中画直线卡尺（原厂该工具没有整图模式）。");
            cancellation.ThrowIfCancellationRequested();

            using var clip = layout.ClipToInspection && document is not null
                ? RoiDocumentRasterizer.Build(document, RoiDocumentValue.Inspection, domain, cancellation, clipToInputDomain: false)
                : null;
            using var mask = document is not null
                && RoiDocumentValue.Coverage(document, RoiDocumentValue.Mask) == RoiDocumentValue.Explicit
                ? RoiDocumentRasterizer.Build(document, RoiDocumentValue.Mask, domain, cancellation, clipToInputDomain: false)
                : null;

            var options = new CaliperMeasureOptions
            {
                Sigma = Math.Max(0.4, settings.KernelSize / 2d),
                Threshold = settings.EdgeStrength,
                Polarity = settings.EdgePolarity,
                // 直线查找的边缘类型四档序号与卡尺取边规则同序：1 最强 2 第一条 3 最后一条 4 靠中间。
                Select = settings.FindMode,
                Revert = settings.RevertFindOrient
            };
            var edges = CaliperMeasure.Find(layout.Boxes, gray, options,
                clip is null && mask is null
                    ? null
                    : (row, column) => (clip is null || Inside(clip, row, column)) && (mask is null || !Inside(mask, row, column)));
            cancellation.ThrowIfCancellationRequested();
            if (edges.Count < 2)
                throw new LineFindCapabilityException("LINEFIND_EDGES_MISSING",
                    $"只找到 {edges.Count} 个边缘点，无法拟合直线：请检查边缘阈值/极性/卡尺位置。");

            var fit = Fit(edges, settings, cancellation);
            if (fit is null)
                throw new LineFindCapabilityException("LINEFIND_FIT_FAILED", "剩余边缘点不足，无法拟合直线。");
            var result = fit.Value.Fit;
            var kept = fit.Value.Kept;
            cancellation.ThrowIfCancellationRequested();

            var angle = result.AngleDegrees;
            if (settings.AngleNormalization && angle <= -90d) angle += 180d;
            else if (settings.AngleNormalization && angle > 90d) angle -= 180d;

            var passed = Judge(settings, angle, result.Error, kept.Length);
            var blindPoints = BlindPoints(document);
            var blindStrings = BlindStrings(document);

            var scope = invocation.Context.Resources.CreateScope();
            IOutputResourceScope? resources = scope;
            try
            {
                var line = LineFindSchema.Line(result.StartX, result.StartY, result.EndX, result.EndY);
                var boxHeight = layout.Boxes.Count == 0 ? 1d : Math.Max(1d, layout.Boxes.Max(box => box.Height));
                var values = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    [LineFindSchema.Status] = 0L,
                    [LineFindSchema.RunTime] = (double)(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds,
                    [LineFindSchema.LineAngle] = (double)(float)angle,
                    [LineFindSchema.LineFitError] = (double)(float)result.Error,
                    [LineFindSchema.CaliperBoxOutput] = BoxRecords(layout.Boxes),
                    [LineFindSchema.DetectCaliperBoxOutput] = BoxRecords(kept.Select(index => layout.Boxes[index]).ToArray()),
                    [LineFindSchema.RoiOutput] = Rect(layout.Detection),
                    [LineFindSchema.BlindPointNum] = (long)blindPoints.Count,
                    [LineFindSchema.BlindPoints] = new SequenceValue(TypeRef.SequenceOf(LineFindSchema.PointType),
                        blindPoints.Cast<object?>().ToArray()),
                    [LineFindSchema.BlindStrings] = new SequenceValue(
                        TypeRef.SequenceOf(DataType.Text), blindStrings.Cast<object?>().ToArray()),
                    [LineFindSchema.Rows] = new SequenceValue(LineFindSchema.RowsType, new object?[]
                    {
                        LineFindOutput.FreezeRow(1, line, angle, result.Error,
                            Rect(new CaliperBox((result.StartX + result.EndX) / 2d, (result.StartY + result.EndY) / 2d,
                                Math.Max(1d, Math.Sqrt((result.EndX - result.StartX) * (result.EndX - result.StartX)
                                    + (result.EndY - result.StartY) * (result.EndY - result.StartY))),
                                boxHeight, angle)),
                            passed)
                    })
                };
                var output = new LineFindOutput(values, scope, image.Frame, passed);
                resources = null;
                invocation.Context.Log(
                    $"[Perf] tool=LineFind angle={angle:0.##} fit={result.Error:0.###} " +
                    $"edges={edges.Count} kept={kept.Length} elapsed={Stopwatch.GetElapsedTime(started).TotalMilliseconds:0.###}ms");
                return new(true, output, passed ? BusinessJudgment.Pass : BusinessJudgment.Fail, Array.Empty<Diagnostic>());
            }
            finally
            {
                resources?.Dispose();
            }
        }
    }

    /// <summary>
    /// 剔除 + 拟合：按「剔除距离」挑超差点、按「剔除点数」限制每轮条数（0＝不限条数），重拟合最多三轮。
    /// 点到拟合线的距离用原厂口径的垂距，而不是沿剖面的偏移。
    /// </summary>
    private static (CaliperFitting.LineFit Fit, int[] Kept)? Fit(
        IReadOnlyList<CaliperEdge> edges, LineFindSettings settings, CancellationToken cancellation)
    {
        var algorithm = CaliperFitting.LineAlgorithm(settings.InitType, settings.FitFun);
        var kept = Enumerable.Range(0, edges.Count).ToList();
        for (var attempt = 0; ; attempt++)
        {
            cancellation.ThrowIfCancellationRequested();
            if (kept.Count < 2) return null;
            var points = kept.Select(index => edges[index]).ToArray();
            var fit = CaliperFitting.FitLine(points, algorithm);
            if (attempt >= 2) return (fit, kept.ToArray());
            var dx = fit.EndX - fit.StartX;
            var dy = fit.EndY - fit.StartY;
            var length = Math.Sqrt(dx * dx + dy * dy);
            if (!(length > 0)) return (fit, kept.ToArray());
            var nx = -dy / length;
            var ny = dx / length;
            var over = points
                .Select((edge, at) => (Index: kept[at],
                    Residual: Math.Abs((edge.Column - fit.StartX) * nx + (edge.Row - fit.StartY) * ny)))
                .Where(item => item.Residual > settings.RejectDist)
                .OrderByDescending(item => item.Residual)
                .ToArray();
            var take = settings.RejectNum == 0 ? over.Length : Math.Min(settings.RejectNum, over.Length);
            take = Math.Min(take, kept.Count - 2);
            if (take <= 0) return (fit, kept.ToArray());
            foreach (var item in over.Take(take)) kept.Remove(item.Index);
        }
    }

    private static bool Judge(LineFindSettings settings, double angle, double fitError, int keptCount)
    {
        if (settings.FitPointsLimitEnable && (keptCount < settings.FitPointsLimitLow || keptCount > settings.FitPointsLimitHigh)) return false;
        if (settings.AngleLimitEnable && (angle < settings.AngleLimitLow || angle > settings.AngleLimitHigh)) return false;
        if (settings.ScoreLimitEnable && (fitError < settings.ScoreLimitLow || fitError > settings.ScoreLimitHigh)) return false;
        // 角度拟合约束：期望角度 ± 旋转容忍，按环形差值比较（0 与 ±180 视为同一方向）。
        if (settings.LineAngleEnable && AngleDifference(angle, settings.ExpectAngle) > settings.RotateTolerance) return false;
        return true;
    }

    private static double AngleDifference(double left, double right)
        => Math.Abs(((left - right) % 360d + 540d) % 360d - 180d);

    private static RecordValue[] BoxRecords(IReadOnlyList<CaliperBox> boxes)
        => boxes.Select(Rect).ToArray();

    private static RecordValue Rect(CaliperBox box)
        => new(LineFindSchema.BoxType, new Dictionary<string, object?>
        {
            ["center"] = new RecordValue(FixtureDeclarations.Point, new Dictionary<string, object?>
            {
                ["x"] = (double)(float)box.CenterX, ["y"] = (double)(float)box.CenterY
            }),
            ["width"] = (double)(float)box.Width,
            ["height"] = (double)(float)box.Height,
            ["angle-degrees"] = (double)(float)box.AngleDegrees
        });

    /// <summary>屏蔽区点：原厂 BlindPolygonPoints 是各屏蔽多边形的顶点（PointF 平铺）。</summary>
    private static IReadOnlyList<PointGeometry> BlindPoints(RecordValue? document)
    {
        var points = new List<PointGeometry>();
        foreach (var shape in MaskPolygons(document))
            foreach (var vertex in shape.Get<SequenceValue>("vertices").Cast<RecordValue>())
                points.Add(new PointGeometry(LineFindSchema.ImageFrame,
                    new Point2(vertex.Get<double>("x"), vertex.Get<double>("y"))));
        return points.AsReadOnly();
    }

    private static IReadOnlyList<string> BlindStrings(RecordValue? document)
        => MaskPolygons(document).Select(shape => string.Join(";",
            shape.Get<SequenceValue>("vertices").Cast<RecordValue>()
                .Select(point => $"{(float)point.Get<double>("x")},{(float)point.Get<double>("y")}"))).ToArray();

    private static IEnumerable<RecordValue> MaskPolygons(RecordValue? document)
    {
        if (document is null) yield break;
        if (RoiDocumentValue.Coverage(document, RoiDocumentValue.Mask) != RoiDocumentValue.Explicit) yield break;
        foreach (var item in RoiDocumentValue.Items(document, RoiDocumentValue.Mask))
        {
            if (!item.Get<bool>("enabled")) continue;
            var shape = item.Get<RecordValue>("shape");
            if (shape.Get<string>("kind") == "polygon") yield return shape;
        }
    }

    private static bool Inside(HRegion region, double row, double column)
    {
        HOperatorSet.TestRegionPoint(region, row, column, out var inside);
        using (inside) return inside.I != 0;
    }

    private static RecordValue? OptionalDocument(InputValues inputs)
        => inputs.Contains(LineFindRoi.LocalDocumentId)
            ? inputs.Get<RecordValue?>(LineFindRoi.LocalDocumentId)
            : null;

    /// <summary>生效的 ROI 文档：本地模式读参数页文档，继承模式先物化成同一份文档再解读。</summary>
    private static RecordValue? ReadDocument(InputValues inputs)
    {
        var local = OptionalDocument(inputs);
        var mode = RoiInheritanceMaterializer.ReadMode(inputs, LineFindLocalRoi.Inheritance);
        var document = mode == LineFindRoi.Local
            ? local
            : RoiInheritanceMaterializer.Materialize(inputs, LineFindLocalRoi.Inheritance, local);
        if (document is null) return null;
        RoiDocumentValue.Validate(document);
        return document;
    }
}

/// <summary>携带明确诊断码的执行期能力错误；只有这一类错误会被转成失败结果。</summary>
internal sealed class LineFindCapabilityException(string code, string message) : Exception(message)
{
    internal string Code { get; } = code;
}
