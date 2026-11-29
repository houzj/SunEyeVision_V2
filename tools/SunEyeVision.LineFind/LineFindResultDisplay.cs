using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.LineFind.Runtime;

/// <summary>
/// 直线查找「结果显示」页显示项，来自 <c>IMVSLineFindModuAlgorithmTab.xml</c> 的 Tab_Image Display
/// 与 <c>IMVSLineFindModuDisplay.xml</c> 的对象色值：
/// 线结果 / 贯穿线 / 轮廓点 / 检测区域 / 卡尺框 / 卡尺框检测区 / 屏蔽区多边形（7 行），
/// 位置修正开启后再加基准点、运行点（9 行）；原厂该工具没有「文本」行（13.7）。
/// 只随工具持久化，不进入执行输入。
/// </summary>
public static class LineFindResultDisplay
{
    public const string Line = "display.line";
    public const string ThroughLine = "display.through-line";
    public const string Outline = "display.outline";
    public const string CheckZone = "display.check-zone";
    public const string CaliperBox = "display.caliper-box";
    public const string DetectCaliperBox = "display.detect-caliper-box";
    public const string ReferencePoint = "display.reference-point";
    public const string RunPoint = "display.run-point";
    public const string BlindZone = "display.blind-zone";
    /// <summary>Display.xml 的 Show Text 对象：只作为渲染默认值，原厂界面没有这一行。</summary>
    public const string Text = "display.text";
    public static string Field(string group, string role) => group + "." + role;

    private sealed record Definition(Port Port, FieldPresentation Presentation, object Value);
    private static readonly IReadOnlyList<Definition> Definitions = Build();

    public static ToolSchema Schema { get; } = new(Definitions.Select(item => item.Port), Array.Empty<Port>(),
        new ToolPresentation(Definitions.Select(item => item.Presentation)));

    public static ResultDisplayDescriptor Descriptor { get; } = new(
        new(LineFindSchema.Rows),
        new(LineFindSchema.Rows, new[] { "element-id" }),
        new(LineFindSchema.Rows, new[] { "rectangle" }),
        new(LineFindSchema.Rows, new[] { "region" }),
        new(LineFindSchema.Rows, new[] { "fit-error" }),
        new(LineFindSchema.Rows, new[] { "judgment-passed" }),
        selectedRectangleColor: new(102, 255, 0),
        centroid: new(LineFindSchema.Rows, new[] { "mid-point" }),
        // 原厂「直线结果」对象类型是 line（IMVSLineFindModuDisplay.xml:18），主图形按直线绘制。
        line: new(LineFindSchema.Rows, new[] { "line" }));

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
        // 原厂 Display.xml：Line Result / Through Line / Contour Point #66ff00；
        // ROI/CaliperBox/DetectCaliperBox/ExternROI/Annular #0000ff（线宽 2，ExternROI 透明度 0.5）。
        var green = PresentationDeclarations.Color(102, 255, 0);
        var blue = PresentationDeclarations.Color(0, 0, 255);
        var ng = PresentationDeclarations.Color(255, 0, 0);
        void GraphicFields(string group, string label, RecordValue color, double opacity = 1, double width = 2, bool visible = true)
        {
            Add(Field(group, "visible"), label, "图像显示", DataType.Boolean, visible, dialog: group, primary: true, dialogTitle: label);
            Add(Field(group, "ok"), "OK颜色", "图像显示", PresentationDeclarations.Rgba, color, dialog: group, dialogTitle: label);
            Add(Field(group, "ng"), "NG颜色", "图像显示", PresentationDeclarations.Rgba, ng, dialog: group, dialogTitle: label);
            Add(Field(group, "opacity"), "透明度", "图像显示", DataType.Number, opacity, 0, 1, .01, dialog: group, dialogTitle: label);
            Add(Field(group, "width"), "线宽", "图像显示", DataType.Number, width, 1, 10, 1, dialog: group, dialogTitle: label);
        }
        GraphicFields(Line, "线结果", green);
        // 贯穿线默认闭眼（Display.xml IsDisplay=false，13.7 实机）。
        GraphicFields(ThroughLine, "贯穿线", green, visible: false);
        GraphicFields(Outline, "轮廓点", green, width: 1);
        GraphicFields(CheckZone, "检测区域", blue);
        // 卡尺框粗细按原厂界面读数 1.00（13.14；Display.xml:66/82 声明 linewidth=2，留档）。
        GraphicFields(CaliperBox, "卡尺框", blue, width: 1);
        GraphicFields(DetectCaliperBox, "卡尺框检测区", blue, width: 1);
        GraphicFields(ReferencePoint, "基准点", green, width: 1);
        GraphicFields(RunPoint, "运行点", ng, width: 1);
        GraphicFields(BlindZone, "屏蔽区多边形", blue, .5);
        // Show Text 的样式字段：原厂界面没有这一行，仅作为结果渲染默认值保留在契约里。
        Add(Field(Text, "visible"), "文本", "文本显示", DataType.Boolean, false);
        Add(Field(Text, "content"), "内容", "文本显示", DataType.Text, "角度:{角度} 拟合误差:{拟合误差}");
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
        return new(Style(Line),
            new(Read<bool>(Field(Text, "visible")), content, Color(Text, "ok"), Color(Text, "ng"),
                size == Math.Truncate(size) ? size : 10d, Number(Text, "opacity"),
                x is ConstantSetting { Value: double xv } ? xv : 0, y is ConstantSetting { Value: double yv } ? yv : 0,
                PositionX: x, PositionY: y),
            Style(CheckZone) with { ShowMeasurements = true },
            Style(BlindZone),
            null,
            new(Read<bool>(Field(Outline, "visible")), Color(Outline, "ok"), Color(Outline, "ng"),
                Number(Outline, "opacity"), Number(Outline, "width")),
            null,
            Style(ReferencePoint) with { FixedJudgment = true, PointLabel = "FixtureInitPoint" },
            Style(RunPoint) with { FixedJudgment = true, PointLabel = "FixtureRunPoint" },
            null,
            Style(CaliperBox),
            Style(DetectCaliperBox),
            // 贯穿线与「线结果」平级、样式独立（IMVSLineFindModuDisplay.xml:34）。
            Style(ThroughLine));
    }
}
