using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Regions;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;

namespace SunEyeVision.Tool.LineFind.Runtime;

/// <summary>
/// 直线查找原厂 ROI Area 的工具层字段身份（ROISelecter、屏蔽区、继承）。
/// 证据：<c>IMVSLineFindModuAlgorithmTab.xml:6-31</c> 的 Tab_ROI Area 分类；
/// 形状只有 LineCaliper（<c>:21</c>，FullScreenEnable=False，13.3 实机无整图按钮）。
/// </summary>
public static class LineFindRoi
{
    public const string LocalDocumentId = "input.roi.local";
    public const string ModeId = "input.roi.inheritance-mode";
    public const string Local = "Local";
    public const string Rectangle = "Rectangle";
    public const string RectangleParameters = "RectangleParameters";
    public const string Annulus = "Annulus";
    public const string AnnulusParameters = "AnnulusParameters";
    public const string RectangleSource = "input.roi.rectangle";
    public const string AnnulusSource = "input.roi.annulus";
    public const string MaskSource = "input.roi.mask-source";
    public const string MaskInherited = "input.roi.mask-inherited";

    public static TypeRef RectangleType { get; } = TypeRef.RecordOf("linefind.roi.rectangle", new[]
    {
        new Port("center-x", DataType.Number), new Port("center-y", DataType.Number),
        new Port("width", DataType.Number), new Port("height", DataType.Number),
        new Port("angle-degrees", DataType.Number)
    });
    public static TypeRef AnnulusType { get; } = TypeRef.RecordOf("linefind.roi.annulus", new[]
    {
        new Port("center-x", DataType.Number), new Port("center-y", DataType.Number),
        new Port("inner-radius", DataType.Number), new Port("outer-radius", DataType.Number),
        new Port("start-degrees", DataType.Number), new Port("sweep-degrees", DataType.Number)
    });
    public static TypeRef PolygonStrings { get; } = TypeRef.SequenceOf(DataType.Text);

    public static IReadOnlyList<Port> Ports { get; } = new[]
    {
        new Port(ModeId, DataType.Text, Required: false, EditModes: FieldEditModes.Constant),
        new Port(RectangleSource, RectangleType, Required: false, Nullable: true, EditModes: FieldEditModes.Reference),
        new Port(AnnulusSource, AnnulusType, Required: false, Nullable: true, EditModes: FieldEditModes.Reference),
        new Port(MaskSource, PolygonStrings, Required: false, EditModes: FieldEditModes.Reference),
        new Port(MaskInherited, DataType.Boolean, Required: false, EditModes: FieldEditModes.Constant)
    }.Concat(new[] { "center-x", "center-y", "width", "height", "angle-degrees" }
        .Select(id => new Port(RectangleSource + "." + id, DataType.Number, Required: false, EditModes: FieldEditModes.Reference)))
     .Concat(new[] { "center-x", "center-y", "inner-radius", "outer-radius", "start-degrees", "sweep-degrees" }
        .Select(id => new Port(AnnulusSource + "." + id, DataType.Number, Required: false, EditModes: FieldEditModes.Reference)))
     .ToArray();
}

/// <summary>
/// 直线查找的 ROI 文档与继承声明。原厂链接 InheritWayGroup（<c>Group.xml:981-1030</c>）：
/// 只有两档「按区域 / 按参数」，选中后只出矩形参数 5 行（13.9 实机）。
/// </summary>
internal static class LineFindLocalRoi
{
    public const string InputId = LineFindRoi.LocalDocumentId;
    public const int MaximumInspectionCount = 16;
    public const int MaximumMaskCount = 8;

    public static IReadOnlyList<NativeRoiEditGroup> Groups { get; } = Array.AsReadOnly(new[]
    {
        new NativeRoiEditGroup(RoiDocumentValue.Inspection, "形状", false,
            MaximumInspectionCount, RoiDocumentValue.FullDomain),
        new NativeRoiEditGroup(RoiDocumentValue.Mask, "屏蔽区", true,
            MaximumMaskCount, RoiDocumentValue.None)
    });

    public static RoiInheritanceSpec Inheritance { get; } = new(
        LineFindRoi.ModeId, LineFindRoi.Local,
        new(LineFindRoi.Rectangle, LineFindRoi.RectangleParameters, LineFindRoi.RectangleSource,
            new[] { "center-x", "center-y", "width", "height", "angle-degrees" }, "rectangle",
            new[] { "ROI中心点X", "ROI中心点Y", "ROI宽度", "ROI高度", "ROI角度" }),
        // 原厂两档里没有圆形继承，圆形族的字段仍保留（公共模型需要），页面不呈现。
        new(LineFindRoi.Annulus, LineFindRoi.AnnulusParameters, LineFindRoi.AnnulusSource,
            new[] { "center-x", "center-y", "inner-radius", "outer-radius", "start-degrees", "sweep-degrees" }, "annulus",
            new[] { "圆中心X", "圆中心Y", "内径", "外径", "起始角度", "角度范围" }),
        RoiDocumentValue.MaximumInheritedCount);

    public static MaskInheritanceSpec MaskInheritance { get; } = new(
        LineFindRoi.MaskInherited, LineFindRoi.MaskSource, RoiDocumentValue.MaximumInheritedCount);

    /// <summary>框架按此声明创建/释放 ROI 节点与 Assist；工具只保留字段身份。</summary>
    public static RoiEditDeclaration RoiEdit { get; } = new(
        InputId, LineFindSchema.ImageInput,
        new[]
        {
            new RoiEditGroupDeclaration(RoiDocumentValue.Inspection, "形状", false,
                MaximumInspectionCount, RoiDocumentValue.FullDomain),
            new RoiEditGroupDeclaration(RoiDocumentValue.Mask, "屏蔽区", true,
                MaximumMaskCount, RoiDocumentValue.None)
        },
        Inheritance: Inheritance,
        MaskInheritance: new RoiMaskInheritanceDeclaration(
            LineFindRoi.MaskInherited, LineFindRoi.MaskSource, RoiDocumentValue.MaximumInheritedCount),
        ItemNames: new[] { "检测区域", "屏蔽区域" },
        RoiTypeFieldId: LineFindFields.RoiType,
        PositionCorrectionFieldId: LineFindFields.PositionCorrectionEnabled,
        AttachAnchorFieldId: LineFindFields.RoiType,
        // 原厂 AlgorithmTab.xml:21 的 ROISelection 只有 LineCaliper；
        // FullScreenEnable=False 不提供整图按钮（13.3 实机）。
        RoiShapes: new[] { "LineCaliper" },
        ShowAreaType: false, ShowMaskImage: false, ShowOutputMask: false,
        ShowMaskGroup: true, ShowAnnulusSource: false,
        // 原厂 InheritWayGroup 两档（Group.xml:983-1000）。
        InheritOptions: new[]
        {
            new RoiInheritOptionDeclaration(0, "RunParam_By Region"),
            new RoiInheritOptionDeclaration(1, "RunParam_By Parameter")
        },
        Assist: new RoiAssistDeclaration("ROI区域", LineFindAssist.Information, LineFindAssist.ModeId,
            new[]
            {
                new RoiChoiceDeclaration(0, "按信息"), new RoiChoiceDeclaration(1, "按点"), new RoiChoiceDeclaration(2, "按坐标")
            },
            new[]
            {
                new RoiAssistSourceDeclaration(1, LineFindAssist.BasePoint, "基准点"),
                new RoiAssistSourceDeclaration(2, LineFindAssist.BasePoint + ".x", "基准点X"),
                new RoiAssistSourceDeclaration(2, LineFindAssist.BasePoint + ".y", "基准点Y"),
                new RoiAssistSourceDeclaration(3, LineFindAssist.BasePoint + ".angle", "基准角度"),
                new RoiAssistSourceDeclaration(3, LineFindAssist.BasePoint + ".scale-x", "基准尺度X"),
                new RoiAssistSourceDeclaration(3, LineFindAssist.BasePoint + ".scale-y", "基准尺度Y"),
                new RoiAssistSourceDeclaration(1, LineFindAssist.RunPoint, "运行点"),
                new RoiAssistSourceDeclaration(2, LineFindAssist.RunPoint + ".x", "运行点X"),
                new RoiAssistSourceDeclaration(2, LineFindAssist.RunPoint + ".y", "运行点Y"),
                new RoiAssistSourceDeclaration(3, LineFindAssist.RunPoint + ".angle", "运行角度"),
                new RoiAssistSourceDeclaration(3, LineFindAssist.RunPoint + ".scale-x", "运行尺度X"),
                new RoiAssistSourceDeclaration(3, LineFindAssist.RunPoint + ".scale-y", "运行尺度Y")
            }),
        // 原厂「卡尺数量」行绑的就是几何成员 CaliperNum（ROIBindingPath），只有一份值。
        CaliperCountFieldId: LineFindFields.RayNum,
        SuppressedFieldIds: new[] { InputId }
            .Concat(LineFindRoi.Ports.Select(port => port.Id))
            .Concat(LineFindAssist.Ports.Select(port => port.Id))
            .Distinct(StringComparer.Ordinal).ToArray(),
        FullScreenEnable: false);

    public static INativeRoiEditDocument Create(DeclaredInputFieldsView inputs) => new RoiDocumentStore(
        inputs, InputId, Groups, LineFindSchema.ImageInput, Inheritance, MaskInheritance,
        new[] { "检测区域", "屏蔽区域" });
}

/// <summary>直线查找原厂 AssistGroup（位置修正）：开关 + 选择方式 + 修正信息。</summary>
public static class LineFindAssist
{
    public const string ModeId = "input.pose.mode";
    public const string Information = "input.pose.information";
    public const string BasePoint = "input.pose.base-point";
    public const string RunPoint = "input.pose.run-point";

    public static TypeRef PointType { get; } = TypeRef.RecordOf("linefind.pose.point", new[]
    {
        new Port("x", DataType.Number), new Port("y", DataType.Number)
    });

    public static IReadOnlyList<Port> Ports { get; } = new[]
    {
        new Port(ModeId, DataType.Integer, Required: false, EditModes: FieldEditModes.Constant),
        new Port(Information, DataType.Text, Required: false, EditModes: FieldEditModes.Reference),
        new Port(BasePoint, PointType, Required: false, Nullable: true, EditModes: FieldEditModes.Reference),
        new Port(RunPoint, PointType, Required: false, Nullable: true, EditModes: FieldEditModes.Reference)
    }
    .Concat(new[] { "x", "y" }.Select(id => new Port(BasePoint + "." + id, DataType.Number,
        Required: false, EditModes: FieldEditModes.Reference)))
    .Concat(new[] { "x", "y" }.Select(id => new Port(RunPoint + "." + id, DataType.Number,
        Required: false, EditModes: FieldEditModes.Reference)))
    .Concat(new[] { "angle", "scale-x", "scale-y" }.SelectMany(id => new[]
    {
        new Port(BasePoint + "." + id, DataType.Number, Required: false, EditModes: FieldEditModes.Reference),
        new Port(RunPoint + "." + id, DataType.Number, Required: false, EditModes: FieldEditModes.Reference)
    }))
    .ToArray();
}
