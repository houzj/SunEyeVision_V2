using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.LineFind.Runtime;

/// <summary>
/// 直线查找输出对象：由 <see cref="LineFindSession"/> 用真实 HALCON 检测结果构造，
/// 数值只来自本次图像与参数。结果资源所有权随调用作用域释放。
/// 卡尺框与卡尺框检测区同时以几何组发布（原厂 CaliperBox / DetectCaliperBox 两行显示），
/// 样式仍由显示声明的 <see cref="ResultDisplayAppearance.CaliperBox"/> 槽位提供。
/// </summary>
public sealed class LineFindOutput : IToolOutput, IToolResultGeometryOutput, IDisposable
{
    private readonly InputValues _values;
    private IOutputResourceScope? _owned;

    internal LineFindOutput(IReadOnlyDictionary<string, object?> values, IOutputResourceScope owned,
        ImageFrameAddress sourceFrame, bool passed)
    {
        ArgumentNullException.ThrowIfNull(values);
        _values = new InputValues(LineFindSchema.Outputs, values);
        _owned = owned ?? throw new ArgumentNullException(nameof(owned));
        ResultGeometry = BuildGeometry(_values, sourceFrame, passed);
    }

    public ResultGeometrySnapshot ResultGeometry { get; }

    private static ResultGeometrySnapshot BuildGeometry(InputValues values, ImageFrameAddress sourceFrame, bool passed)
    {
        var groups = new List<ResultGeometryGroup>(3);
        AddBoxes(LineFindSchema.CaliperBoxOutput, ResultGeometryRole.CaliperBox);
        AddBoxes(LineFindSchema.DetectCaliperBoxOutput, ResultGeometryRole.DetectCaliperBox);
        // 原厂 Display.xml:98「ROI」Type="rect"：本次生效的检测区域，按检测区域槽位绘制。
        if (values.Contains(LineFindSchema.RoiOutput) && values.Get<object?>(LineFindSchema.RoiOutput) is RecordValue roi)
            groups.Add(new ResultGeometryGroup(ResultGeometryRole.Inspection, ResultGeometryCoverage.Explicit, new[] { Shape(roi) }));
        // 原厂 ExternROI（polygon）取 BlindPolygonPointNum 与 X/Y 平铺数组（IMVSLineFindModuDisplay.xml:172）；
        // 我方端口 output.blind-points 与之一一对应，按点序发布成一条闭合多边形。
        if (values.Contains(LineFindSchema.BlindPoints)
            && values.Get<object?>(LineFindSchema.BlindPoints) is SequenceValue blindPoints)
        {
            var vertices = blindPoints.Cast<PointGeometry>().ToArray();
            // 少于三个相异顶点画不出多边形；此时屏蔽区实际不存在，不发布形状。
            if (vertices.Select(vertex => vertex.Point).Distinct().Count() >= 3)
            {
                groups.Add(new ResultGeometryGroup(ResultGeometryRole.Mask, ResultGeometryCoverage.Explicit, new[]
                {
                    new RecordValue(RoiDeclarations.Shape, new Dictionary<string, object?>
                    {
                        ["kind"] = "polygon",
                        ["vertices"] = new SequenceValue(TypeRef.SequenceOf(LineFindSchema.PointType), vertices),
                        ["closed"] = true
                    })
                }));
            }
        }
        return new ResultGeometrySnapshot(sourceFrame, RoiDeclarations.ImageFrame, passed, groups);

        void AddBoxes(string port, ResultGeometryRole role)
        {
            if (!values.Contains(port) || values.Get<object?>(port) is not SequenceValue boxes) return;
            var shapes = new List<RecordValue>();
            foreach (var item in boxes)
            {
                if (item is not RecordValue box) throw new ArgumentException("卡尺框必须是已声明的矩形记录。");
                shapes.Add(Shape(box));
            }
            groups.Add(new ResultGeometryGroup(role,
                shapes.Count == 0 ? ResultGeometryCoverage.Unavailable : ResultGeometryCoverage.Explicit, shapes));
        }

        static RecordValue Shape(RecordValue box)
        {
            var center = box.Get<RecordValue>("center");
            return new RecordValue(RoiDeclarations.Shape, new Dictionary<string, object?>
            {
                ["kind"] = "rectangle",
                ["center"] = new PointGeometry(RoiDeclarations.ImageFrame,
                    new Point2(center.Get<double>("x"), center.Get<double>("y"))),
                ["width"] = box.Get<double>("width"),
                ["height"] = box.Get<double>("height"),
                ["angle-degrees"] = box.Get<double>("angle-degrees")
            });
        }
    }

    public IReadOnlyDictionary<string, object?> ToValues()
    {
        ObjectDisposedException.ThrowIf(Volatile.Read(ref _owned) is null, this);
        return _values.CopyValues();
    }

    public void Dispose() => Interlocked.Exchange(ref _owned, null)?.Dispose();

    internal static RecordValue FreezeBox(double centerX, double centerY, double width, double height, double angleDegrees)
        => new(LineFindSchema.BoxType, new Dictionary<string, object?>
        {
            ["center"] = new RecordValue(FixtureDeclarations.Point,
                new Dictionary<string, object?> { ["x"] = (double)(float)centerX, ["y"] = (double)(float)centerY }),
            ["width"] = (double)(float)width,
            ["height"] = (double)(float)height,
            ["angle-degrees"] = (double)(float)angleDegrees
        });

    internal static RecordValue FreezeRow(long id, LineGeometry line, double angle, double fitError, RecordValue rectangle, bool passed)
    {
        var mid = new Point2((line.Start.X + line.End.X) / 2d, (line.Start.Y + line.End.Y) / 2d);
        return new(LineFindSchema.ResultType, new Dictionary<string, object?>
        {
            ["element-id"] = id,
            ["start-x"] = (double)(float)line.Start.X, ["start-y"] = (double)(float)line.Start.Y,
            ["end-x"] = (double)(float)line.End.X, ["end-y"] = (double)(float)line.End.Y,
            ["mid-x"] = (double)(float)mid.X, ["mid-y"] = (double)(float)mid.Y,
            ["angle-degrees"] = (double)(float)angle,
            ["fit-error"] = (double)(float)fitError,
            ["line"] = line,
            ["mid-point"] = LineFindSchema.Point(mid.X, mid.Y),
            ["rectangle"] = rectangle,
            ["region"] = null,
            ["judgment-passed"] = passed
        });
    }
}
