using System.Diagnostics;
using HalconDotNet;
using SunEyeVision.HalAdapter;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Tool.CircleFind.Runtime;

/// <summary>
/// 一次圆查找调用。算法按 HALCON 卡尺测量 + 圆拟合实现（原厂内部为 IPP 自研库，见取证文档第十四节），
/// 架构与参数语义保持与原厂一致：
/// ROI（整图/矩形/圆卡尺/扇形卡尺）→ 卡尺剖面求边（极性/阈值/滤波/边缘类型）
/// → 剔除异常点（剔除点数/剔除距离）→ 圆拟合（初始拟合/拟合方式）→ 判据。
/// 参数逐项含义见 <see cref="CircleFindSettings"/> 与 <see cref="CircleFindFields"/> 注释；
/// 「初定位/下采样/圆定位敏感度/投影宽度」四项目前不参与计算（本实现用全局卡尺，无需初定位），
/// 未实现项在取证文档 14 节记录，不静默当作已生效。
/// </summary>
internal sealed class CircleFindSession : IToolSession<CircleFindSettings, CircleFindOutput>, IReusableToolSession
{
    private int _disposed;

    public ValueTask DisposeAsync()
    {
        Interlocked.Exchange(ref _disposed, 1);
        return ValueTask.CompletedTask;
    }

    public ValueTask<ToolOutcome<CircleFindOutput>> ExecuteAsync(ToolInvocation<CircleFindSettings> invocation)
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        ArgumentNullException.ThrowIfNull(invocation);
        try
        {
            return ValueTask.FromResult(Execute(invocation));
        }
        catch (OperationCanceledException)
        {
            return ValueTask.FromResult(ToolOutcome<CircleFindOutput>.Failed("CIRCLEFIND_CANCELLED", "圆查找已取消。"));
        }
        catch (CircleFindCapabilityException error)
        {
            return ValueTask.FromResult(ToolOutcome<CircleFindOutput>.Failed(error.Code, error.Message));
        }
        catch (Exception error)
        {
            return ValueTask.FromResult(ToolOutcome<CircleFindOutput>.Failed("CIRCLEFIND_EXECUTION", error.Message));
        }
    }

    private static ToolOutcome<CircleFindOutput> Execute(ToolInvocation<CircleFindSettings> invocation)
    {
        var started = Stopwatch.GetTimestamp();
        var settings = invocation.Settings.Freeze();
        var errors = settings.Validate();
        if (errors.Count != 0)
            throw new CircleFindCapabilityException("CIRCLEFIND_SETTINGS_INVALID",
                string.Join("；", errors.Select(error => error.Message)));
        var cancellation = invocation.Context.Cancellation;
        cancellation.ThrowIfCancellationRequested();

        var inputs = invocation.Inputs;
        if (!inputs.Contains(CircleFindSchema.ImageInput))
            throw new CircleFindCapabilityException("CIRCLEFIND_IMAGE_REQUIRED", "缺少本轮冻结的输入图像。");
        var image = inputs.Get<IReadOnlyImage?>(CircleFindSchema.ImageInput)
            ?? throw new CircleFindCapabilityException("CIRCLEFIND_IMAGE_REQUIRED", "缺少本轮冻结的输入图像。");
        ResourceContractRules.ValidateImage(image);

        using var native = HalconResourceBridge.CopyImage(image);
        HOperatorSet.GetImageSize(native, out var widthTuple, out var heightTuple);
        int width, height;
        using (widthTuple) using (heightTuple) { width = widthTuple.I; height = heightTuple.I; }
        cancellation.ThrowIfCancellationRequested();

        HImage gray;
        try { gray = HalconImageAdmission.Gray(native); }
        catch (NotSupportedException error)
        {
            throw new CircleFindCapabilityException("CIRCLEFIND_PIXEL_FORMAT", error.Message);
        }

        using (gray)
        using (var domain = gray.GetDomain())
        {
            var document = ReadDocument(inputs);
            var layout = RoiCaliperGeometry.ForCircle(document, RoiDocumentValue.Inspection,
                width, height, settings.RadiusRangeMin, settings.RadiusRangeMax, settings.RadNum);
            if (layout.Boxes.Count == 0)
                throw new CircleFindCapabilityException("CIRCLEFIND_ROI_EMPTY", "检测区域没有可用的卡尺。");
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
                Sigma = Math.Max(0.4, settings.EdgeWidth / 2d),
                Threshold = settings.EdgeThresh,
                Polarity = settings.EdgePolarity,
                Select = SelectOf(settings.FindMode)
            };
            var edges = CaliperMeasure.Find(layout.Boxes, gray, options,
                clip is null && mask is null
                    ? null
                    : (row, column) => (clip is null || Inside(clip, row, column)) && (mask is null || !Inside(mask, row, column)));
            cancellation.ThrowIfCancellationRequested();
            if (edges.Count < 3)
                throw new CircleFindCapabilityException("CIRCLEFIND_EDGES_MISSING",
                    $"只找到 {edges.Count} 个边缘点，无法拟合圆：请检查边缘阈值/极性/卡尺位置。");

            var fit = Fit(edges, settings, cancellation);
            if (fit is null)
                throw new CircleFindCapabilityException("CIRCLEFIND_FIT_FAILED", "剩余边缘点不足，无法拟合圆。");
            var result = fit.Value.Fit;
            var kept = fit.Value.Kept;
            cancellation.ThrowIfCancellationRequested();

            var passed = Judge(settings, result.CenterX, result.CenterY, result.Radius, result.Error, kept.Length);
            var blindPoints = BlindPoints(document);
            var blindStrings = BlindStrings(document);

            var scope = invocation.Context.Resources.CreateScope();
            IOutputResourceScope? resources = scope;
            try
            {
                var values = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    [CircleFindSchema.Status] = 0L,
                    [CircleFindSchema.RunTime] = (double)(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds,
                    [CircleFindSchema.CenterX] = (double)(float)result.CenterX,
                    [CircleFindSchema.CenterY] = (double)(float)result.CenterY,
                    [CircleFindSchema.Radius] = (double)(float)result.Radius,
                    [CircleFindSchema.FitError] = (double)(float)result.Error,
                    [CircleFindSchema.CaliperBoxOutput] = BoxRecords(layout.Boxes),
                    [CircleFindSchema.DetectCaliperBoxOutput] = BoxRecords(kept.Select(index => layout.Boxes[index]).ToArray()),
                    [CircleFindSchema.RoiOutput] = Rect(layout.Detection),
                    [CircleFindSchema.AnnulusOutput] = layout.OuterRadius > 0 ? AnnulusRecords(layout) : null,
                    [CircleFindSchema.BlindPointNum] = (long)blindPoints.Count,
                    [CircleFindSchema.BlindPoints] = new SequenceValue(TypeRef.SequenceOf(CircleFindSchema.PointType),
                        blindPoints.Cast<object?>().ToArray()),
                    [CircleFindSchema.BlindStrings] = new SequenceValue(
                        TypeRef.SequenceOf(DataType.Text), blindStrings.Cast<object?>().ToArray()),
                    [CircleFindSchema.Rows] = new SequenceValue(CircleFindSchema.RowsType, new object?[]
                    {
                        CircleFindOutput.FreezeRow(1, result.CenterX, result.CenterY, result.Radius, result.Error,
                            Rect(new CaliperBox(result.CenterX, result.CenterY, result.Radius * 2, result.Radius * 2, 0)),
                            null, passed)
                    })
                };
                var output = new CircleFindOutput(values, scope, image.Frame, passed);
                resources = null;
                invocation.Context.Log(
                    $"[Perf] tool=CircleFind center=({result.CenterX:0.##},{result.CenterY:0.##}) r={result.Radius:0.##} " +
                    $"fit={result.Error:0.###} edges={edges.Count} kept={kept.Length} " +
                    $"elapsed={Stopwatch.GetElapsedTime(started).TotalMilliseconds:0.###}ms");
                return new(true, output, passed ? BusinessJudgment.Pass : BusinessJudgment.Fail, Array.Empty<Diagnostic>());
            }
            finally
            {
                resources?.Dispose();
            }
        }
    }

    /// <summary>
    /// 剔除 + 拟合：先整体拟合，再按「剔除距离」挑出超差点，按「剔除点数」限制每轮剔除条数，
    /// 重拟合最多三轮。剔除点数=0 表示不限条数（只按距离），与参数页默认 0/5 的组合一致。
    /// </summary>
    private static (CaliperFitting.CircleFit Fit, int[] Kept)? Fit(
        IReadOnlyList<CaliperEdge> edges, CircleFindSettings settings, CancellationToken cancellation)
    {
        var algorithm = CaliperFitting.CircleAlgorithm(settings.InitType, settings.FitFun);
        var kept = Enumerable.Range(0, edges.Count).ToList();
        for (var attempt = 0; ; attempt++)
        {
            cancellation.ThrowIfCancellationRequested();
            if (kept.Count < 3) return null;
            var points = kept.Select(index => edges[index]).ToArray();
            var fit = CaliperFitting.FitCircle(points, algorithm);
            if (attempt >= 2) return (fit, kept.ToArray());
            var over = points
                .Select((edge, at) => (Index: kept[at], Residual: Math.Abs(Math.Sqrt(
                    (edge.Row - fit.CenterY) * (edge.Row - fit.CenterY)
                    + (edge.Column - fit.CenterX) * (edge.Column - fit.CenterX)) - fit.Radius)))
                .Where(item => item.Residual > settings.RejectDist)
                .OrderByDescending(item => item.Residual)
                .ToArray();
            var take = settings.RejectNum == 0 ? over.Length : Math.Min(settings.RejectNum, over.Length);
            take = Math.Min(take, kept.Count - 3);
            if (take <= 0) return (fit, kept.ToArray());
            foreach (var item in over.Take(take)) kept.Remove(item.Index);
        }
    }

    /// <summary>
    /// 原厂「边缘类型」→ 卡尺取边规则。圆查找的三档是 1=最强 2=最后一条 3=第一条
    /// （<c>CircleFindParam.cs</c> FindMode 注释，取证文档 5.1），与直线查找的四档序号不同，故在此换算。
    /// </summary>
    private static int SelectOf(int findMode) => findMode switch
    {
        1 => 1,
        2 => 3,
        3 => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(findMode), "边缘类型取值无效。")
    };

    private static bool Judge(CircleFindSettings settings, double centerX, double centerY, double radius,
        double fitError, int keptCount)
    {
        if (settings.RadiusLimitEnable && (radius < settings.RadiusLimitLow || radius > settings.RadiusLimitHigh)) return false;
        if (settings.CenterXLimitEnable && (centerX < settings.CenterXLimitLow || centerX > settings.CenterXLimitHigh)) return false;
        if (settings.CenterYLimitEnable && (centerY < settings.CenterYLimitLow || centerY > settings.CenterYLimitHigh)) return false;
        if (settings.FitErrorLimitEnable && (fitError < settings.FitErrorLimitLow || fitError > settings.FitErrorLimitHigh)) return false;
        if (settings.FitPointsLimitEnable && (keptCount < settings.FitPointsLimitLow || keptCount > settings.FitPointsLimitHigh)) return false;
        return true;
    }

    private static RecordValue[] BoxRecords(IReadOnlyList<CaliperBox> boxes)
        => boxes.Select(Rect).ToArray();

    private static RecordValue Rect(CaliperBox box)
        => new(CircleFindSchema.BoxType, new Dictionary<string, object?>
        {
            ["center"] = new RecordValue(FixtureDeclarations.Point, new Dictionary<string, object?>
            {
                ["x"] = (double)(float)box.CenterX, ["y"] = (double)(float)box.CenterY
            }),
            ["width"] = (double)(float)box.Width,
            ["height"] = (double)(float)box.Height,
            ["angle-degrees"] = (double)(float)box.AngleDegrees
        });

    private static SequenceValue AnnulusRecords(RoiCaliperLayout layout)
    {
        var record = new RecordValue(CircleFindSchema.AnnulusRecordType, new Dictionary<string, object?>
        {
            ["center"] = new RecordValue(FixtureDeclarations.Point, new Dictionary<string, object?>
            {
                ["x"] = (double)(float)layout.Center.X, ["y"] = (double)(float)layout.Center.Y
            }),
            ["inner-radius"] = (double)(float)Math.Max(0, layout.InnerRadius),
            ["outer-radius"] = (double)(float)layout.OuterRadius,
            ["start-radians"] = (double)(float)layout.StartRadians,
            ["end-radians"] = (double)(float)layout.EndRadians
        });
        return new SequenceValue(TypeRef.SequenceOf(CircleFindSchema.AnnulusRecordType), new object?[] { record });
    }

    /// <summary>屏蔽区点：原厂 BlindPolygonPoints 是各屏蔽多边形的顶点（PointF 平铺）。</summary>
    private static IReadOnlyList<PointGeometry> BlindPoints(RecordValue? document)
    {
        var points = new List<PointGeometry>();
        foreach (var shape in MaskPolygons(document))
            foreach (var vertex in shape.Get<SequenceValue>("vertices").Cast<RecordValue>())
                points.Add(new PointGeometry(CircleFindSchema.ImageFrame,
                    new Point2(vertex.Get<double>("x"), vertex.Get<double>("y"))));
        return points.AsReadOnly();
    }

    /// <summary>屏蔽区字符串：每个多边形顶点拼成 "x,y;x,y;…"（原厂 BlindPolygonString）。</summary>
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
        => inputs.Contains(CircleFindRoi.LocalDocumentId)
            ? inputs.Get<RecordValue?>(CircleFindRoi.LocalDocumentId)
            : null;

    /// <summary>
    /// 生效的 ROI 文档：本地模式读参数页画出的文档；「按区域/按参数」继承模式先按声明物化成同一份文档，
    /// 执行端不区分来源（与 BlobLabels 同一口径）。
    /// </summary>
    private static RecordValue? ReadDocument(InputValues inputs)
    {
        var local = OptionalDocument(inputs);
        var mode = RoiInheritanceMaterializer.ReadMode(inputs, CircleFindLocalRoi.Inheritance);
        var document = mode == CircleFindRoi.Local
            ? local
            : RoiInheritanceMaterializer.Materialize(inputs, CircleFindLocalRoi.Inheritance, local);
        if (document is null) return null;
        RoiDocumentValue.Validate(document);
        return document;
    }
}

/// <summary>携带明确诊断码的执行期能力错误；只有这一类错误会被转成失败结果。</summary>
internal sealed class CircleFindCapabilityException(string code, string message) : Exception(message)
{
    internal string Code { get; } = code;
}
