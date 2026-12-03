using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.CircleFind.Runtime;

/// <summary>
/// 圆查找「结果显示」页显示项，来自 <c>IMVSCircleFindModuAlgorithmTab.xml</c> 的 Tab_Image Display
/// 与 <c>IMVSCircleFindModuDisplay.xml</c> 的对象色值：
/// 圆结果 / 圆心点 / 轮廓点 / 检测区域 / 卡尺框 / 卡尺框检测区 / 基准点 / 运行点 / 文本 /
/// 屏蔽区多边形 / 扇环检测区域（11 行，13.7 实机顺序）。
/// 这些字段只随工具持久化，不是算法参数，也不进入执行输入。
/// </summary>
public static class CircleFindResultDisplay
{
    public const string Circle = "display.circle";
    public const string CentrePoint = "display.centre-point";
    public const string Outline = "display.outline";
    public const string CheckZone = "display.check-zone";
    public const string CaliperBox = "display.caliper-box";
    public const string DetectCaliperBox = "display.detect-caliper-box";
    public const string ReferencePoint = "display.reference-point";
    public const string RunPoint = "display.run-point";
    public const string BlindZone = "display.blind-zone";
    public const string Annulus = "display.annulus";
    public const string Text = "display.text";
    public static string Field(string group, string role) => group + "." + role;

    private sealed record Definition(Port Port, FieldPresentation Presentation, object Value);
    private static readonly IReadOnlyList<Definition> Definitions = Build();

    public static ToolSchema Schema { get; } = new(Definitions.Select(item => item.Port), Array.Empty<Port>(),
        new ToolPresentation(Definitions.Select(item => item.Presentation)));

    public static ResultDisplayDescriptor Descriptor { get; } = new(
        new(CircleFindSchema.Rows),
        new(CircleFindSchema.Rows, new[] { "element-id" }),
        new(CircleFindSchema.Rows, new[] { "rectangle" }),
        new(CircleFindSchema.Rows, new[] { "region" }),
        new(CircleFindSchema.Rows, new[] { "fit-error" }),
        new(CircleFindSchema.Rows, new[] { "judgment-passed" }),
        selectedRectangleColor: new(102, 255, 0),
        centroid: new(CircleFindSchema.Rows, new[] { "centre-point" }),
        // 原厂「圆结果」对象类型是 circle（IMVSCircleFindModuDisplay.xml:18），主图形按圆绘制。
        circle: new(CircleFindSchema.Rows, new[] { "circle" }));

    public static InputValues Defaults()
        => new(Schema.Inputs, Definitions.ToDictionary(item => item.Port.Id, item => (object?)item.Value, StringComparer.Ordinal));

    private static IReadOnlyList<Definition> Build()
    {
        var result = new List<Definition>();
        var order = 0;
        void Add(string id, string label, string section, TypeRef type, object value,
            double? minimum = null, double? maximum = null, double? increment = null, int? decimals = 2,
            string? dialog = null, bool primary = false, string? dialogTitle = null)
        {
            var modes = id == Field(Text, "content") ? FieldEditModes.Constant | FieldEditModes.DisplayExpression
                : id == Field(Text, "x") || id == Field(Text, "y") ? FieldEditModes.Constant | FieldEditModes.Reference
                : FieldEditModes.Constant;
            var port = new Port(id, type, EditModes: modes);
            result.Add(new(port, new(id, label, section, order++,
                type.Shape == ValueShape.Record ? FieldEditorKind.Record : FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.FromPort(type, type.Shape == ValueShape.Record ? FieldEditorKind.Record : FieldEditorKind.Scalar))
            {
                Layout = new FieldLayout("结果显示", section, Minimum: minimum, Maximum: maximum,
                    Increment: increment ?? 1, DecimalPlaces: type == DataType.Number ? decimals : 0,
                    DialogGroup: dialog, DialogTitle: dialogTitle, DialogPrimary: primary)
            }, value));
        }
        // 原厂 Display.xml 的 okcolor / ngcolor / opacity / linewidth（圆查找的四个对象同源）。
        var green = PresentationDeclarations.Color(102, 255, 0);
        var blue = PresentationDeclarations.Color(0, 0, 255);
        var ng = PresentationDeclarations.Color(255, 0, 0);
        void GraphicFields(string group, string label, RecordValue color, double opacity = 1, double width = 2)
        {
            Add(Field(group, "visible"), label, "图像显示", DataType.Boolean, true, dialog: group, primary: true, dialogTitle: label);
            Add(Field(group, "ok"), "OK颜色", "图像显示", PresentationDeclarations.Rgba, color, dialog: group, dialogTitle: label);
            Add(Field(group, "ng"), "NG颜色", "图像显示", PresentationDeclarations.Rgba, ng, dialog: group, dialogTitle: label);
            Add(Field(group, "opacity"), "透明度", "图像显示", DataType.Number, opacity, 0, 1, .01, dialog: group, dialogTitle: label);
            Add(Field(group, "width"), "线宽", "图像显示", DataType.Number, width, 1, 10, 1, dialog: group, dialogTitle: label);
        }
        GraphicFields(Circle, "圆结果", green, width: 1);
        GraphicFields(CentrePoint, "圆心点", green, width: 1);
        GraphicFields(Outline, "轮廓点", green, width: 1);
        GraphicFields(CheckZone, "检测区域", blue);
        // CaliperBox / DetectCaliperBox：rect，#0000ff / #ff0000。粗细按原厂界面读数 1.00
        // （13.14 现场读数；Display.xml:60/76 声明的是 linewidth=2，作为原厂声明值留档）。
        GraphicFields(CaliperBox, "卡尺框", blue, width: 1);
        GraphicFields(DetectCaliperBox, "卡尺框检测区", blue, width: 1);
        // Fixtured Point #66ff00、Unfixtured Point #ff0000（Display.xml:110/122）；位置修正关闭时隐藏。
        GraphicFields(ReferencePoint, "基准点", green, width: 1);
        GraphicFields(RunPoint, "运行点", ng, width: 1);
        Add(Field(Text, "visible"), "文本", "图像显示", DataType.Boolean, true);
        // ExternROI：polygon，#0000ff / opacity 0.5 / linewidth 2（Display.xml:166）。
        GraphicFields(BlindZone, "屏蔽区多边形", blue, .5);
        // Annular：#0000ff / linewidth 2（Display.xml:175）。
        GraphicFields(Annulus, "扇环检测区域", blue);
        // 文本样式（Display.xml Show Text）：只作为结果渲染默认值，页面上只出「文本」眼睛行。
        Add(Field(Text, "content"), "内容", "文本显示", DataType.Text, "圆心:({圆心X},{圆心Y}) 半径:{半径}");
        Add(Field(Text, "ok"), "OK颜色", "文本显示", PresentationDeclarations.Rgba, green);
        Add(Field(Text, "ng"), "NG颜色", "文本显示", PresentationDeclarations.Rgba, ng);
        Add(Field(Text, "size"), "字号", "文本显示", DataType.Number, 10d, 6, 72, 1);
        Add(Field(Text, "opacity"), "透明度", "文本显示", DataType.Number, 1d, 0, 1, .1);
        Add(Field(Text, "x"), "位置X", "文本显示", DataType.Number, 0d, decimals: 2);
        Add(Field(Text, "y"), "位置Y", "文本显示", DataType.Number, 0d, decimals: 2);
        return result.AsReadOnly();
    }

    public static ResultDisplayAppearance Capture(FieldSettings fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        T Read<T>(string id) => fields.Get<T>(id);
        double Number(string group, string role)
        {
            var id = Field(group, role);
            var value = Read<double>(id);
            var layout = Definitions.Single(item => item.Port.Id == id).Presentation.Layout!;
            if (!double.IsFinite(value) || value < layout.Minimum || value > layout.Maximum
                || layout.DecimalPlaces is { } digits && Math.Round(value, digits, MidpointRounding.ToEven) != value)
                throw new ArgumentException("显示数值超出范围或精度：" + id);
            return value;
        }
        ResultDisplayColor Color(string group, string role)
        {
            var value = Read<RecordValue>(Field(group, role));
            return new(checked((byte)value.Get<long>("r")), checked((byte)value.Get<long>("g")),
                checked((byte)value.Get<long>("b")), checked((byte)value.Get<long>("a")));
        }
        ResultGraphicAppearance Style(string group)
            => new(Read<bool>(Field(group, "visible")), Color(group, "ok"), Color(group, "ng"), Number(group, "opacity"), Number(group, "width"));
        var content = fields.Read(Field(Text, "content")) switch
        {
            DisplayExpressionSetting configured => configured.Text,
            ConstantSetting { Value: string raw } => raw,
            _ => throw new ArgumentException("文本内容设置无效。")
        };
        ParameterSetting Position(string role)
        {
            var setting = fields.Read(Field(Text, role));
            if (setting is ReferenceSetting) return setting;
            if (setting is ConstantSetting { Value: double number } && double.IsFinite(number)) return setting;
            throw new ArgumentException("文本位置必须是有限数或已声明数字来源。");
        }
        var x = Position("x");
        var y = Position("y");
        var size = Number(Text, "size");
        return new(Style(Circle),
            new(Read<bool>(Field(Text, "visible")), content, Color(Text, "ok"), Color(Text, "ng"),
                size == Math.Truncate(size) ? size : 10d, Number(Text, "opacity"),
                x is ConstantSetting { Value: double xv } ? xv : 0, y is ConstantSetting { Value: double yv } ? yv : 0,
                PositionX: x, PositionY: y),
            Style(CheckZone) with { ShowMeasurements = true },
            Style(BlindZone),
            Style(Annulus),
            new(Read<bool>(Field(Outline, "visible")), Color(Outline, "ok"), Color(Outline, "ng"),
                Number(Outline, "opacity"), Number(Outline, "width")),
            null,
            Style(ReferencePoint) with { FixedJudgment = true, PointLabel = "FixtureInitPoint" },
            Style(RunPoint) with { FixedJudgment = true, PointLabel = "FixtureRunPoint" },
            Style(CentrePoint) with { FixedJudgment = true, PointLabel = "CentrePoint" },
            Style(CaliperBox),
            Style(DetectCaliperBox));
    }
}
