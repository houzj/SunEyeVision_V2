using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Regions;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;

namespace SunEyeVision.Tool.CircleFind.Runtime;

/// <summary>
/// 圆查找原厂 ROI Area 的工具层字段身份（ROISelecter、屏蔽区、继承）。
/// 控件与生命周期由公共 ROI 组装器负责，工具只声明字段、模式和标签。
/// 证据：<c>IMVSCircleFindModuAlgorithmTab.xml:6-31</c> 的 Tab_ROI Area 分类
/// （<c>RoiSelectGroup</c> → <c>ROISelecter RoiType</c> → <c>InheritWayGroup2</c> →
/// <c>ExternROITypeGroup</c> → <c>AssistGroup</c>）。
/// </summary>
public static class CircleFindRoi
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

    public static TypeRef RectangleType { get; } = TypeRef.RecordOf("circlefind.roi.rectangle", new[]
    {
        new Port("center-x", DataType.Number), new Port("center-y", DataType.Number),
        new Port("width", DataType.Number), new Port("height", DataType.Number),
        new Port("angle-degrees", DataType.Number)
    });
    public static TypeRef AnnulusType { get; } = TypeRef.RecordOf("circlefind.roi.annulus", new[]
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
/// 圆查找的 ROI 文档与继承声明。四档按原厂 InheritWayGroup2（<c>Group.xml:1308-1333</c>）：
/// 按矩形区域 / 按矩形参数 / 按圆形区域 / 按圆形参数；实机行集合见取证文档 13.9。
/// </summary>
internal static class CircleFindLocalRoi
{
    public const string InputId = CircleFindRoi.LocalDocumentId;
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
        CircleFindRoi.ModeId, CircleFindRoi.Local,
        new(CircleFindRoi.Rectangle, CircleFindRoi.RectangleParameters, CircleFindRoi.RectangleSource,
            new[] { "center-x", "center-y", "width", "height", "angle-degrees" }, "rectangle",
            new[] { "ROI中心点X", "ROI中心点Y", "ROI宽度", "ROI高度", "ROI角度" }),
        new(CircleFindRoi.Annulus, CircleFindRoi.AnnulusParameters, CircleFindRoi.AnnulusSource,
            new[] { "center-x", "center-y", "inner-radius", "outer-radius", "start-degrees", "sweep-degrees" }, "annulus",
            new[] { "圆中心X", "圆中心Y", "内径", "外径", "起始角度", "角度范围" }),
        RoiDocumentValue.MaximumInheritedCount);

    public static MaskInheritanceSpec MaskInheritance { get; } = new(
        CircleFindRoi.MaskInherited, CircleFindRoi.MaskSource, RoiDocumentValue.MaximumInheritedCount);

    /// <summary>框架按此声明创建/释放 ROI 节点与 Assist；工具只保留字段身份。</summary>
    public static RoiEditDeclaration RoiEdit { get; } = new(
        InputId, CircleFindSchema.ImageInput,
        new[]
        {
            new RoiEditGroupDeclaration(RoiDocumentValue.Inspection, "形状", false,
                MaximumInspectionCount, RoiDocumentValue.FullDomain),
            new RoiEditGroupDeclaration(RoiDocumentValue.Mask, "屏蔽区", true,
                MaximumMaskCount, RoiDocumentValue.None)
        },
        Inheritance: Inheritance,
        MaskInheritance: new RoiMaskInheritanceDeclaration(
            CircleFindRoi.MaskInherited, CircleFindRoi.MaskSource, RoiDocumentValue.MaximumInheritedCount),
        ItemNames: new[] { "检测区域", "屏蔽区域" },
        RoiTypeFieldId: CircleFindFields.RoiType,
        PositionCorrectionFieldId: CircleFindFields.PositionCorrectionEnabled,
        // 节点路径不使用锚点插入，但组合器规格仍要求一个组内身份；用节点自身即可。
        AttachAnchorFieldId: CircleFindFields.RoiType,
        // 原厂 AlgorithmTab.xml:21 的 ROISelection；整图按钮来自 FullScreenEnable=True
        // （取证文档 13.2：形状行实机为 整图 + 矩形 + 圆卡尺 + 扇形卡尺）。
        RoiShapes: new[] { "Box", "CircleCaliper", "SectorCaliper" },
        // 原厂该页没有区域类型/掩膜图像/输出掩膜行，但有屏蔽区（ExternROITypeGroup）。
        ShowAreaType: false, ShowMaskImage: false, ShowOutputMask: false,
        ShowMaskGroup: true, ShowAnnulusSource: true,
        Assist: new RoiAssistDeclaration("ROI区域", CircleFindAssist.Information, CircleFindAssist.ModeId,
            new[]
            {
                new RoiChoiceDeclaration(0, "按信息"), new RoiChoiceDeclaration(1, "按点"), new RoiChoiceDeclaration(2, "按坐标")
            },
            new[]
            {
                new RoiAssistSourceDeclaration(1, CircleFindAssist.BasePoint, "基准点"),
                new RoiAssistSourceDeclaration(2, CircleFindAssist.BasePoint + ".x", "基准点X"),
                new RoiAssistSourceDeclaration(2, CircleFindAssist.BasePoint + ".y", "基准点Y"),
                new RoiAssistSourceDeclaration(3, CircleFindAssist.BasePoint + ".angle", "基准角度"),
                new RoiAssistSourceDeclaration(3, CircleFindAssist.BasePoint + ".scale-x", "基准尺度X"),
                new RoiAssistSourceDeclaration(3, CircleFindAssist.BasePoint + ".scale-y", "基准尺度Y"),
                new RoiAssistSourceDeclaration(1, CircleFindAssist.RunPoint, "运行点"),
                new RoiAssistSourceDeclaration(2, CircleFindAssist.RunPoint + ".x", "运行点X"),
                new RoiAssistSourceDeclaration(2, CircleFindAssist.RunPoint + ".y", "运行点Y"),
                new RoiAssistSourceDeclaration(3, CircleFindAssist.RunPoint + ".angle", "运行角度"),
                new RoiAssistSourceDeclaration(3, CircleFindAssist.RunPoint + ".scale-x", "运行尺度X"),
                new RoiAssistSourceDeclaration(3, CircleFindAssist.RunPoint + ".scale-y", "运行尺度Y")
            }),
        // 原厂「卡尺数量」行绑的就是几何成员 CaliperNum（ROIBindingPath），只有一份值。
        CaliperCountFieldId: CircleFindFields.RadNum,
        SuppressedFieldIds: new[] { InputId }
            .Concat(CircleFindRoi.Ports.Select(port => port.Id))
            .Concat(CircleFindAssist.Ports.Select(port => port.Id))
            .Distinct(StringComparer.Ordinal).ToArray());

    public static INativeRoiEditDocument Create(DeclaredInputFieldsView inputs) => new RoiDocumentStore(
        inputs, InputId, Groups, CircleFindSchema.ImageInput, Inheritance, MaskInheritance,
        new[] { "检测区域", "屏蔽区域" });
}

/// <summary>圆查找原厂 AssistGroup（位置修正）：开关 + 选择方式 + 修正信息。</summary>
public static class CircleFindAssist
{
    public const string ModeId = "input.pose.mode";
    public const string Information = "input.pose.information";
    public const string BasePoint = "input.pose.base-point";
    public const string RunPoint = "input.pose.run-point";

    public static TypeRef PointType { get; } = TypeRef.RecordOf("circlefind.pose.point", new[]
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
