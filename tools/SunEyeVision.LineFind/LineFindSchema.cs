using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Tool.LineFind.Runtime;

/// <summary>
/// 直线查找输出与结果声明，逐项对照 <c>parameters.json:765-1500</c> 的 15 项 Output
/// 与托管 <c>LineFindResult.cs</c>（OutputLine/Midpoint/LineAngle/LineFitError/LinearContourPoint/ROI 等）。
/// 位置修正相关输出尚未产出，该缺口在取证文档第十四节列为未实现项，不以伪造数值补齐。
/// </summary>
public static class LineFindSchema
{
    public static CoordinateFrame ImageFrame => RoiDeclarations.ImageFrame;
    public const string ImageInput = "input.image";
    public const string RoiInput = "input.roi";
    public const string FixtureInput = "input.fixture";

    public const string Status = "output.status";
    public const string RunTime = "output.run-time";
    public const string LineAngle = "output.line-angle";
    public const string LineFitError = "output.line-fit-error";
    /// <summary>原厂 CaliperBox：每个卡尺一个旋转矩形（CenterX/CenterY/Width/Height/Angle）。</summary>
    public const string CaliperBoxOutput = "output.caliper-box";
    /// <summary>原厂 DetectCaliperBox：实际参与拟合的卡尺框。</summary>
    public const string DetectCaliperBoxOutput = "output.detect-caliper-box";
    /// <summary>原厂 ROI：本次生效的检测区域（rect，单值）。</summary>
    public const string RoiOutput = "output.roi";
    /// <summary>原厂 BlindPolygonPointNum。</summary>
    public const string BlindPointNum = "output.blind-point-num";
    /// <summary>原厂 BlindPolygonPoints。</summary>
    public const string BlindPoints = "output.blind-points";
    /// <summary>原厂 BlindPolygonString。</summary>
    public const string BlindStrings = "output.blind-strings";
    public const string Rows = "linefind.rows";

    public static TypeRef PointType { get; } = TypeRef.GeometryOf(GeometryKind.Point, ImageFrame);
    public static TypeRef LineType { get; } = TypeRef.GeometryOf(GeometryKind.Line, ImageFrame);
    public static TypeRef BoxType { get; } = TypeRef.RecordOf("linefind.box", new[]
    {
        new Port("center", FixtureDeclarations.Point),
        new Port("width", DataType.Number, Storage: NumericStorage.Float32),
        new Port("height", DataType.Number, Storage: NumericStorage.Float32),
        new Port("angle-degrees", DataType.Number, Storage: NumericStorage.Float32)
    });

    /// <summary>一条直线查找结果：序号、起点、终点、中点、角度、拟合误差、线几何、外接矩形、判定。</summary>
    public static TypeRef ResultType { get; } = TypeRef.RecordOf("linefind.result", new[]
    {
        new Port("element-id", DataType.Integer, Storage: NumericStorage.Int32),
        new Port("start-x", DataType.Number, Storage: NumericStorage.Float32),
        new Port("start-y", DataType.Number, Storage: NumericStorage.Float32),
        new Port("end-x", DataType.Number, Storage: NumericStorage.Float32),
        new Port("end-y", DataType.Number, Storage: NumericStorage.Float32),
        new Port("mid-x", DataType.Number, Storage: NumericStorage.Float32),
        new Port("mid-y", DataType.Number, Storage: NumericStorage.Float32),
        new Port("angle-degrees", DataType.Number, Storage: NumericStorage.Float32),
        new Port("fit-error", DataType.Number, Storage: NumericStorage.Float32),
        new Port("line", LineType),
        new Port("mid-point", PointType),
        new Port("rectangle", BoxType),
        new Port("region", TypeRef.ResourceOf(ResourceKind.Region), Required: false, Nullable: true),
        new Port("judgment-passed", DataType.Boolean)
    });
    public static TypeRef RowsType { get; } = TypeRef.SequenceOf(ResultType);

    public static IReadOnlyList<Port> Outputs { get; } = Array.AsReadOnly(new[]
    {
        new Port(Status, DataType.Integer, Storage: NumericStorage.Int32),
        new Port(RunTime, DataType.Number, Storage: NumericStorage.Float32),
        new Port(LineAngle, DataType.Number, Storage: NumericStorage.Float32),
        new Port(LineFitError, DataType.Number, Storage: NumericStorage.Float32),
        // 原厂结果成员（LineFindResult）：卡尺框 / 检测卡尺框 / ROI / 屏蔽区。
        new Port(CaliperBoxOutput, TypeRef.SequenceOf(BoxType), Required: false, Nullable: true),
        new Port(DetectCaliperBoxOutput, TypeRef.SequenceOf(BoxType), Required: false, Nullable: true),
        new Port(RoiOutput, BoxType, Required: false, Nullable: true),
        new Port(BlindPointNum, DataType.Integer, Storage: NumericStorage.Int32, Required: false),
        new Port(BlindPoints, TypeRef.SequenceOf(PointType), Required: false, Nullable: true),
        new Port(BlindStrings, TypeRef.SequenceOf(DataType.Text), Required: false, Nullable: true),
        new Port(Rows, RowsType)
    });

    public static IReadOnlyList<OutputDisplayNode> OutputDisplay { get; } = Array.AsReadOnly(new[]
    {
        new OutputDisplayNode(Status, "模块状态", isModuleExecutionSummary: true),
        new OutputDisplayNode(RunTime, "模块耗时", isModuleExecutionSummary: true),
        new OutputDisplayNode(LineAngle, "直线角度"),
        new OutputDisplayNode(LineFitError, "拟合误差"),
        new OutputDisplayNode(CaliperBoxOutput, "卡尺框"),
        new OutputDisplayNode(DetectCaliperBoxOutput, "卡尺框检测区"),
        new OutputDisplayNode(RoiOutput, "检测区域"),
        new OutputDisplayNode(BlindStrings, "屏蔽区字符串"),
        new OutputDisplayNode(BlindPoints, "屏蔽区点"),
        new OutputDisplayNode(BlindPointNum, "屏蔽区点数"),
        new OutputDisplayNode(Rows, "直线查找结果行")
    });

    internal static PointGeometry Point(double x, double y) => new(ImageFrame, new Point2(x, y));
    internal static LineGeometry Line(double sx, double sy, double ex, double ey) => new(ImageFrame, new Point2(sx, sy), new Point2(ex, ey));
}
