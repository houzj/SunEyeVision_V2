using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Tool.MarkFind.Runtime;

/// <summary>
/// 输出与结果声明。输入图像端口与原件一致；搜索结果按行声明，行内携带匹配点、匹配框、区域、
/// 轮廓与判定，供结果页叠加与判定表使用。
/// </summary>
public static class MarkFindSchema
{
    public static CoordinateFrame ImageFrame => RoiDeclarations.ImageFrame;
    public const string ImageInput = "input.image";
    public const string RoiInput = "input.roi";
    public const string FixtureInput = "input.fixture";

    public const string Status = "output.status";
    public const string RunTime = "output.run-time";
    public const string Count = "output.count";
    public const string Scores = "output.scores";
    public const string MatchPoints = "output.match-points";
    public const string Angles = "output.angles";
    public const string Boxes = "output.boxes";
    public const string OutlinePoints = "output.outline-points";
    public const string OutputFixture = "output.fixture";
    public const string Rows = "markfind.rows";

    public static TypeRef PointType { get; } = TypeRef.GeometryOf(GeometryKind.Point, ImageFrame);
    public static TypeRef BoxType { get; } = TypeRef.RecordOf("markfind.box", new[]
    {
        new Port("center", FixtureDeclarations.Point),
        new Port("width", DataType.Number, Storage: NumericStorage.Float32),
        new Port("height", DataType.Number, Storage: NumericStorage.Float32),
        new Port("angle-degrees", DataType.Number, Storage: NumericStorage.Float32)
    });
    public static TypeRef OutlineSetType { get; } = TypeRef.RecordOf("markfind.outline-points", new[]
    {
        new Port("x", DataType.NumberArray, Storage: NumericStorage.Float32),
        new Port("y", DataType.NumberArray, Storage: NumericStorage.Float32),
        new Port("match-index", TypeRef.SequenceOf(DataType.Integer), Storage: NumericStorage.Int32),
        new Port("count", DataType.Integer, Storage: NumericStorage.Int32)
    });
    public static TypeRef ResultType { get; } = TypeRef.RecordOf("markfind.result", new[]
    {
        new Port("element-id", DataType.Integer),
        new Port("match-point", PointType),
        new Port("center-x", DataType.Number),
        new Port("center-y", DataType.Number),
        new Port("angle-degrees", DataType.Number),
        new Port("score", DataType.Number),
        new Port("box", BoxType),
        new Port("region", TypeRef.ResourceOf(ResourceKind.Region)),
        new Port("outline", TypeRef.SequenceOf(PointType), false),
        new Port("judgment-passed", DataType.Boolean),
        new Port("failed-limits", TypeRef.SequenceOf(DataType.Text), false)
    });
    public static TypeRef RowsType { get; } = TypeRef.SequenceOf(ResultType);
    /// <summary>
    /// 原厂 OutputMask（<c>IMVSMarkFindModuDisplay.xml</c> 的 <c>Object Name="OutputMask"</c>
    /// → 语言包 zh-cn.xaml:1971「输出掩膜图像」）：全部匹配目标区域的并集栅格图，
    /// 由 <c>OutputMaskImageGroup</c> 开关（默认 False）控制是否产出。
    /// </summary>
    public const string Mask = "output.mask";
    /// <summary>掩膜记录里的图像成员名（与 Blob 的掩膜记录同构）。</summary>
    public const string MaskData = "data";
    /// <summary>
    /// 原厂 MatchScaleX/MatchScaleY：<c>IMVSMarkFindModu.xml:132-133</c> 声明
    /// <c>ValueType="float" IsArray="true"</c>；同文件 <c>:130-131</c> 的标量 MatchScale
    /// 已被注释掉，当前版本没有单值缩放输出。原厂缩放范围参数全部 IsAbandon
    /// （<c>IMVSMarkFindModuAlgorithmTab.xml:145/236/271</c>），即不搜索缩放，两者都等于模型尺度。
    /// </summary>
    public const string ScaleX = "output.scale-x";
    public const string ScaleY = "output.scale-y";
    /// <summary>原厂 OutMask 记录：data/width/height/pixel-format。</summary>
    public static TypeRef MaskType { get; } = TypeRef.RecordOf("markfind.mask-image", new[]
    {
        new Port(MaskData, TypeRef.ResourceOf(ResourceKind.Image)),
        new Port("width", DataType.Integer, Storage: NumericStorage.Int32),
        new Port("height", DataType.Integer, Storage: NumericStorage.Int32),
        new Port("pixel-format", DataType.Integer, Storage: NumericStorage.Int32)
    });

    public static IReadOnlyList<Port> Outputs { get; } = Array.AsReadOnly(new[]
    {
        new Port(RunTime, DataType.Number, Storage: NumericStorage.Float32),
        new Port(Status, DataType.Integer, Storage: NumericStorage.Int32),
        new Port(Count, DataType.Integer, Storage: NumericStorage.Int32),
        new Port(Scores, DataType.NumberArray, Storage: NumericStorage.Float32),
        new Port(MatchPoints, TypeRef.SequenceOf(PointType)),
        new Port(Angles, DataType.NumberArray, Storage: NumericStorage.Float32),
        new Port(ScaleX, DataType.NumberArray, Storage: NumericStorage.Float32),
        new Port(ScaleY, DataType.NumberArray, Storage: NumericStorage.Float32),
        new Port(Boxes, TypeRef.SequenceOf(BoxType)),
        new Port(OutlinePoints, OutlineSetType, Nullable: true),
        new Port(OutputFixture, FixtureDeclarations.Info, Nullable: true),
        new Port(Mask, MaskType, Nullable: true),
        new Port(Rows, RowsType)
    });

    public static IReadOnlyList<OutputDisplayNode> OutputDisplay { get; } = Array.AsReadOnly(new[]
    {
        new OutputDisplayNode(Status, "模块状态", isModuleExecutionSummary: true),
        new OutputDisplayNode(RunTime, "模块耗时", isModuleExecutionSummary: true),
        new OutputDisplayNode(Count, "匹配个数"),
        new OutputDisplayNode(Scores, "匹配分数"),
        new OutputDisplayNode(MatchPoints, "匹配点"),
        new OutputDisplayNode(Angles, "匹配角度"),
        new OutputDisplayNode(ScaleX, "尺度X"),
        new OutputDisplayNode(ScaleY, "尺度Y"),
        new OutputDisplayNode(Boxes, "匹配框"),
        new OutputDisplayNode(OutlinePoints, "轮廓点"),
        new OutputDisplayNode(OutputFixture, "位置修正"),
        new OutputDisplayNode(Mask, "输出掩膜", isAuxiliaryImage: true),
        new OutputDisplayNode(Rows, "匹配结果行")
    });

    internal static RecordValue FreezePoint(double x, double y) => new(FixtureDeclarations.Point,
        new Dictionary<string, object?> { ["x"] = (double)(float)x, ["y"] = (double)(float)y });

    internal static PointGeometry Point(double x, double y) => new(ImageFrame, new Point2(x, y));

    internal static RecordValue FreezeBox(double centerX, double centerY, double width, double height, double angleDegrees)
        => new(BoxType, new Dictionary<string, object?>
        {
            ["center"] = FreezePoint(centerX, centerY),
            ["width"] = (double)(float)width,
            ["height"] = (double)(float)height,
            ["angle-degrees"] = (double)(float)angleDegrees
        });

    /// <summary>把掩膜图像冻结成原厂 OutMask 记录；掩膜固定是 RegionToBin 产出的 8 位单通道图。</summary>
    internal static RecordValue FreezeMask(IReadOnlyImage image)
    {
        ArgumentNullException.ThrowIfNull(image);
        if (image.Layout.Format != PixelLayout.Gray8)
            throw new ArgumentException("输出掩膜必须是 8 位单通道图像，实际为 " + image.Layout.Format + "。");
        return new(MaskType, new Dictionary<string, object?>
        {
            [MaskData] = image,
            ["width"] = (long)image.Width,
            ["height"] = (long)image.Height,
            ["pixel-format"] = 17301505L
        });
    }
}
