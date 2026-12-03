using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.ColorExtract.Runtime;

/// <summary>
/// 色彩提取的声明唯一真源（原件 <c>IMVSColorExtractModuAlgorithm.xml</c> +
/// <c>IMVSColorExtractModuAlgorithmTab.xml</c> + <c>IMVSColorExtractModuDisplay.xml</c>）。
/// </summary>
internal static class ColorExtractManifest
{
    public static ToolManifest Value { get; } = Build();

    private static IReadOnlyList<ToolResultField> ImageChildren() => new[]
    {
        new ToolResultField(ColorExtractOutput.ImageData, "图像数据", TypeRef.ResourceOf(ResourceKind.Image)),
        new ToolResultField(ColorExtractOutput.ImageWidth, "图像宽度", DataType.Integer),
        new ToolResultField(ColorExtractOutput.ImageHeight, "图像高度", DataType.Integer),
        new ToolResultField(ColorExtractOutput.ImageFormat, "图像像素格式", DataType.Integer)
    };

    private static IReadOnlyList<ToolResultField> RoiChildren() => new[]
    {
        new ToolResultField(ColorExtractOutput.RoiCenter, "矩形中心", ColorExtractOutput.CenterType),
        new ToolResultField(ColorExtractOutput.RoiWidth, "矩形宽度", DataType.Number),
        new ToolResultField(ColorExtractOutput.RoiHeight, "矩形高度", DataType.Number),
        new ToolResultField(ColorExtractOutput.RoiAngle, "矩形角度", DataType.Number)
    };

    /// <summary>
    /// 组合体输入：本地 ROI 文档 + ROI 几何端口 + Assist 端口
    /// （原厂 Tab_ROI Area 的 RoiSelectGroup/InheritWayGroup2/AssistGroup）。
    /// </summary>
    private static IReadOnlyList<Port> ExtraInputs() => new[]
    {
        new Port(ColorExtractRoi.LocalDocumentId, RoiDocumentValue.Declaration,
            Required: false, EditModes: FieldEditModes.Constant)
    }.Concat(ColorExtractRoi.Ports).Concat(ColorExtractAssist.Ports).ToArray();

    private static ToolManifest Build() => new(
        ColorExtractTool.Id, "颜色抽取",
        "按颜色区间提取符合范围的像素并输出提取面积与外接矩形",
        "color-extract", "ColorProcessing", 10,
        new[]
        {
            // 原厂 AlgorithmTab.xml:14-22 的 ROISelecter：普通节点行，不是工具自造容器。
            new ToolParameterDeclaration(ColorExtractFields.RoiType, "Shape", "ROI区域", DataType.Integer, 0,
                minimum: int.MinValue, maximum: int.MaxValue, step: 1, decimals: 0,
                storage: NumericStorage.Int32, propertyName: nameof(ColorExtractSettings.RoiType),
                displayType: DeclaredFieldTemplateKey.ROISelecter),
            // 原厂 AssistGroup（Assist0 = Fixture）开关，位于基本参数/ROI区域末尾。
            new ToolParameterDeclaration(ColorExtractFields.PositionCorrectionEnabled, "位置修正",
                "ROI区域", DataType.Boolean, false,
                propertyName: nameof(ColorExtractSettings.PositionCorrectionEnabled),
                displayType: DeclaredFieldTemplateKey.Boolean),
            // 原厂 InputColorRange：'#' 分隔区间、',' 分隔 9 项，按文本保存。
            new ToolParameterDeclaration(ColorExtractFields.ColorRange, "颜色区间",
                ColorExtractFields.RangeSection, DataType.Text, ColorExtractRanges.DefaultSerialized,
                propertyName: nameof(ColorExtractSettings.ColorRange),
                displayType: DeclaredFieldTemplateKey.String),
            new ToolParameterDeclaration(ColorExtractFields.AreaLimitEnabled, "颜色面积判断",
                ColorExtractFields.LimitSection, DataType.Boolean, false,
                propertyName: nameof(ColorExtractSettings.AreaLimitEnabled),
                displayType: DeclaredFieldTemplateKey.Boolean),
            // 原厂 RangeAreaLimit 是 FloatBettween（Float 子项，0~9999999，步长 1，默认 1 / 9999999），
            // 不是整数范围；下限行用 FloatBettween、上限行用 Float，行名为“面积范围”。
            new ToolParameterDeclaration(ColorExtractFields.AreaLimitLow, "面积下限",
                ColorExtractFields.LimitSection, DataType.Number, 1d,
                minimum: ColorExtractFields.MinimumAreaLimit,
                maximum: ColorExtractFields.MaximumAreaLimit, step: 1, decimals: 0,
                storage: NumericStorage.Float64, propertyName: nameof(ColorExtractSettings.AreaLimitLow),
                displayType: DeclaredFieldTemplateKey.FloatBettween),
            new ToolParameterDeclaration(ColorExtractFields.AreaLimitHigh, "面积上限",
                ColorExtractFields.LimitSection, DataType.Number, (double)ColorExtractFields.MaximumAreaLimit,
                minimum: ColorExtractFields.MinimumAreaLimit,
                maximum: ColorExtractFields.MaximumAreaLimit, step: 1, decimals: 0,
                storage: NumericStorage.Float64, propertyName: nameof(ColorExtractSettings.AreaLimitHigh),
                displayType: DeclaredFieldTemplateKey.Float)
        },
        new ToolResultDeclaration(null,
            new[]
            {
                new ToolResultField(ColorExtractOutput.Image, "提取图像", ColorExtractOutput.ImageType,
                    children: ImageChildren()),
                new ToolResultField(ColorExtractOutput.TotalArea, "提取总面积", DataType.Number,
                    storage: NumericStorage.Float32),
                new ToolResultField(ColorExtractOutput.Roi, "提取区域外接矩形", ColorExtractOutput.RoiType,
                    nullable: true, children: RoiChildren()),
                new ToolResultField(ColorExtractOutput.ModuleRunTime, "模块耗时 (ms)", DataType.Number,
                    storage: NumericStorage.Float32),
                new ToolResultField(ColorExtractOutput.ModuleStatus, "模块状态", DataType.Integer,
                    storage: NumericStorage.Int32, showInResultPanel: false)
            },
            slots: null,
            // 列标识沿用原投影键，保证已保存方案的列选择不变。
            columns: new[]
            {
                new ToolResultColumn(ColorExtractOutput.Image, "提取图像", key: "DEFAULT"),
                new ToolResultColumn(ColorExtractOutput.TotalArea, "提取总面积", 0, key: "area"),
                new ToolResultColumn(ColorExtractOutput.Roi, "提取区域外接矩形", key: "roi"),
                new ToolResultColumn(ColorExtractOutput.ModuleRunTime, "模块耗时", 3, "ms", key: "time")
            },
            kind: ResultProjectionKind.PropertyList,
            shape: ToolResultShape.PropertyList,
            // 原厂 Data Record：Content="Module Status:{0} area:{1}" Mapping="ModuStatus,TotalArea"
            // （IMVSColorExtractModuDisplay.xml 的 datarecord）。
            records: new[]
            {
                new ToolResultRecord("Module Status:{0} area:{1}",
                    new[] { ColorExtractOutput.ModuleStatus, ColorExtractOutput.TotalArea })
            },
            // 原厂 Display.xml 的 OutImage 对象（Object Name="OutImage"，zh-cn：输出图像数据）：
            // 结果区图像下拉的条目名按这份声明。InImage 是输入图像（输入侧下拉），不是本工具输出。
            imageObjects: new[]
            {
                new ToolResultImageObject(ColorExtractOutput.Image, "输出图像数据")
            }),
        new ToolDisplayDeclaration(new[]
        {
            // 原厂 ResultShow 的四个 ImageViewConfig；ok/ng 与线宽取自 Display.xml。
            new ToolDisplayItem(ToolDisplayRole.Inspection, "检测区域",
                groupKey: "check-zone",
                ok: new ResultDisplayColor(0, 0, 255), ng: new ResultDisplayColor(255, 0, 0), width: 2),
            new ToolDisplayItem(ToolDisplayRole.ReferencePoint, "基准点",
                groupKey: "fixture-init-point",
                ok: new ResultDisplayColor(102, 255, 0), ng: new ResultDisplayColor(255, 0, 0), width: 1),
            new ToolDisplayItem(ToolDisplayRole.RunPoint, "运行点",
                groupKey: "fixture-run-point",
                ok: new ResultDisplayColor(255, 0, 0), ng: new ResultDisplayColor(255, 0, 0), width: 1),
            // 原件 Display.xml 的 Annular 是 annularsector，与 ROI(rect) 是两个独立对象；
            // 此前误用 Inspection 角色，导致外观槽位被「检测区域」覆盖。
            // 行名取 zh-cn 的 Annular = 扇环检测区域（与亮度测量/Blob 标签一致）。
            new ToolDisplayItem(ToolDisplayRole.Annulus, "扇环检测区域",
                groupKey: "check-zone-annular",
                ok: new ResultDisplayColor(0, 0, 255), ng: new ResultDisplayColor(255, 0, 0), width: 2),
            // 原件 Display.xml 的 Show Text：Content="Result:{0}" 绑定 ModuStatus。
            // 原厂 Tab_Image Display 只有 CheckZone / FixtureInitPoint(CustomVisible=False) /
            // FixtureRunPoint(CustomVisible=False) / CheckZoneAnnular 四项，没有 ResutlText，
            // 所以「图像显示」里不该出现文本开关行；文本只在 TextDisplayGroup（文本显示）里配置。
            new ToolDisplayItem(ToolDisplayRole.Text, "文本",
                groupKey: "text", textContent: ColorExtractResultDisplay.TextContent, showVisible: false)
        }),
        ToolInputTemplate.Image,
        sections: new[]
        {
            // 证据 IMVSColorExtractModuAlgorithmTab.xml：
            //   Tab_ROI Area / Tab_Run Params / Tab_Check Result 三个 Category 标 CanTriggerRun="TRUE"；
            //   Tab_Check Result 另标 SubscribeVisible="False"。
            new ToolSectionDeclaration("基本参数", "ROI区域", canTriggerRun: true),
            // 区间列表段由工具的「颜色区间」卡片整体承载（卡片自带标题），本段不再显示分组标题：
            // 该语义原先由参数组合在视图层按锚点指定，现改为声明直给。
            new ToolSectionDeclaration(ColorExtractFields.RunPage, ColorExtractFields.RangeSection,
                noHeader: true, canTriggerRun: true),
            new ToolSectionDeclaration(ColorExtractFields.ResultPage, ColorExtractFields.LimitSection,
                canTriggerRun: true, allowReference: false)
        },
        visibility: new[]
        {
            new FieldVisibilityRule(ColorExtractFields.AreaLimitEnabled, new[] { "true" },
                new[] { ColorExtractFields.AreaLimitLow, ColorExtractFields.AreaLimitHigh })
        },
        pairs: new[]
        {
            // 原厂 FloatBettween 的 DisplayName = RunParam_Area Range（zh-cn：面积范围）。
            new ToolPairGroupDeclaration("proc.area-limit", ColorExtractFields.AreaLimitLow,
                ColorExtractFields.AreaLimitHigh, label: "面积范围")
        },
        inputPresentations: new[]
        {
            new ToolInputPresentation(ColorExtractTool.ImageInput, "图像输入", "基本参数", "图像输入")
        },
        extraInputs: ExtraInputs());
}
