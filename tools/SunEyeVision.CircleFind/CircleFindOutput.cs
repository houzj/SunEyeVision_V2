using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.CircleFind.Runtime;

/// <summary>
/// 圆查找输出对象：由 <see cref="CircleFindSession"/> 用真实 HALCON 检测结果构造，
/// 数值只来自本次图像与参数。结果资源所有权随调用作用域释放。
/// 卡尺框与卡尺框检测区同时以几何组发布（原厂 CaliperBox / DetectCaliperBox 两行显示），
/// 样式仍由显示声明的 <see cref="ResultDisplayAppearance.CaliperBox"/> 槽位提供。
/// </summary>
public sealed class CircleFindOutput : IToolOutput, IToolResultGeometryOutput, IDisposable
{
    private readonly InputValues _values;
    private IOutputResourceScope? _owned;

    internal CircleFindOutput(IReadOnlyDictionary<string, object?> values, IOutputResourceScope owned,
        ImageFrameAddress sourceFrame, bool passed)
    {
        ArgumentNullException.ThrowIfNull(values);
        _values = new InputValues(CircleFindSchema.Outputs, values);
        _owned = owned ?? throw new ArgumentNullException(nameof(owned));
        ResultGeometry = BuildGeometry(_values, sourceFrame, passed);
    }

    public ResultGeometrySnapshot ResultGeometry { get; }

    private static ResultGeometrySnapshot BuildGeometry(InputValues values, ImageFrameAddress sourceFrame, bool passed)
    {
        var groups = new List<ResultGeometryGroup>(4);
        AddBoxes(CircleFindSchema.CaliperBoxOutput, ResultGeometryRole.CaliperBox);
        AddBoxes(CircleFindSchema.DetectCaliperBoxOutput, ResultGeometryRole.DetectCaliperBox);
        // 原厂 Display.xml:92「ROI」Type="rect"：本次生效的检测区域，按检测区域槽位绘制。
        AddSingle(CircleFindSchema.RoiOutput, ResultGeometryRole.Inspection);
        AddAnnulus();
        AddMaskPolygon();
        return new ResultGeometrySnapshot(sourceFrame, RoiDeclarations.ImageFrame, passed, groups);

        void AddAnnulus()
        {
            if (!values.Contains(CircleFindSchema.AnnulusOutput) || values.Get<object?>(CircleFindSchema.AnnulusOutput) is not SequenceValue items)
                return;
            var shapes = new List<RecordValue>();
            foreach (var item in items)
            {
                if (item is not RecordValue annulus) throw new ArgumentException("扇环必须是已声明的扇环记录。");
                var center = annulus.Get<RecordValue>("center");
                var inner = annulus.Get<double>("inner-radius");
                var outer = annulus.Get<double>("outer-radius");
                var start = annulus.Get<double>("start-radians");
                var end = annulus.Get<double>("end-radians");
                // 记录值是 float32，2π 会被舍入到略大于 2π；夹回整圆，不因舍入丢掉扇环。
                if (end - start > 2 * Math.PI) end = start + 2 * Math.PI;
                var sweep = end - start;
                // 原厂只声明外径时（整圆搜索环）内径为 0；卡尺形状没写起止角时扫掠为 0，
                // 此时不发布扇环几何（输入合法，不是运行错误）。
                if (!(outer > inner) || !double.IsFinite(sweep) || Math.Abs(sweep) < 1e-9) continue;
                shapes.Add(new RecordValue(RoiDeclarations.Shape, new Dictionary<string, object?>
                {
                    ["kind"] = "annulus",
                    ["center"] = new PointGeometry(RoiDeclarations.ImageFrame,
                        new Point2(center.Get<double>("x"), center.Get<double>("y"))),
                    ["inner-radius"] = inner,
                    ["outer-radius"] = outer,
                    ["start-radians"] = start,
                    ["end-radians"] = end
                }));
            }
            if (shapes.Count != 0)
                groups.Add(new ResultGeometryGroup(ResultGeometryRole.Annulus, ResultGeometryCoverage.Explicit, shapes));
        }

        // 原厂 ExternROI（polygon）取 BlindPolygonPointNum 与 BlindPolygonPointsX/Y 平铺数组
        // （IMVSCircleFindModuDisplay.xml:166-172），即一条闭合多边形按点序绘制；
        // 我方端口 output.blind-points 与之一一对应。
        void AddMaskPolygon()
        {
            if (!values.Contains(CircleFindSchema.BlindPoints)
                || values.Get<object?>(CircleFindSchema.BlindPoints) is not SequenceValue points) return;
            var vertices = points.Cast<PointGeometry>().ToArray();
            // 少于三个相异顶点画不出多边形；此时屏蔽区实际不存在，不发布形状。
            if (vertices.Select(vertex => vertex.Point).Distinct().Count() < 3) return;
            var shape = new RecordValue(RoiDeclarations.Shape, new Dictionary<string, object?>
            {
                ["kind"] = "polygon",
                ["vertices"] = new SequenceValue(TypeRef.SequenceOf(CircleFindSchema.PointType), vertices),
                ["closed"] = true
            });
            groups.Add(new ResultGeometryGroup(ResultGeometryRole.Mask, ResultGeometryCoverage.Explicit, new[] { shape }));
        }

        void AddSingle(string port, ResultGeometryRole role)
        {
            if (!values.Contains(port) || values.Get<object?>(port) is not RecordValue box) return;
            groups.Add(new ResultGeometryGroup(role, ResultGeometryCoverage.Explicit, new[] { Shape(box) }));
        }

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
        => new(CircleFindSchema.BoxType, new Dictionary<string, object?>
        {
            ["center"] = new RecordValue(FixtureDeclarations.Point,
                new Dictionary<string, object?> { ["x"] = (double)(float)centerX, ["y"] = (double)(float)centerY }),
            ["width"] = (double)(float)width,
            ["height"] = (double)(float)height,
            ["angle-degrees"] = (double)(float)angleDegrees
        });

    internal static RecordValue FreezeRow(long id, double centerX, double centerY, double radius, double fitError,
        RecordValue rectangle, IReadOnlyRegion? region, bool passed)
        => new(CircleFindSchema.ResultType, new Dictionary<string, object?>
        {
            ["element-id"] = id,
            ["center-x"] = (double)(float)centerX,
            ["center-y"] = (double)(float)centerY,
            ["radius"] = (double)(float)radius,
            ["fit-error"] = (double)(float)fitError,
            ["circle"] = CircleFindSchema.Circle(centerX, centerY, radius),
            ["centre-point"] = CircleFindSchema.Point(centerX, centerY),
            ["rectangle"] = rectangle,
            ["region"] = region,
            ["judgment-passed"] = passed
        });
}
