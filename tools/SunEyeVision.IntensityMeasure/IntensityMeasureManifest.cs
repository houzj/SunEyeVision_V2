using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.Manifest;
using SunEyeVision.Plugin.Contracts.Results.Presentation;

namespace SunEyeVision.Tool.IntensityMeasure.Runtime;

/// <summary>
/// 亮度测量的声明唯一真源（原件 <c>IMVSIntensityMeasureModuAlgorithm.xml</c> +
/// <c>AlgorithmTab.xml</c> + <c>Display.xml</c>）。
/// </summary>
internal static class IntensityMeasureManifest
{
    public static ToolManifest Value { get; } = Build();

    /// <summary>五组判定：开关 + 上下限（下限负责区间显示名）。</summary>
    private static IEnumerable<ToolParameterDeclaration> Limits()
    {
        static ToolParameterDeclaration Enabled(string id, string label, string property) => new(
            id, label, IntensityMeasureFields.LimitSection, DataType.Boolean, false,
            propertyName: property, displayType: DeclaredFieldTemplateKey.Boolean);

        static ToolParameterDeclaration Bound(string id, string label, string property, TypeRef type,
            string defaultValue) => new(
            id, label, IntensityMeasureFields.LimitSection, type,
            type == DataType.Integer ? long.Parse(defaultValue) : double.Parse(defaultValue),
            minimum: IntensityMeasureFields.MinimumGray, maximum: IntensityMeasureFields.MaximumGray,
            step: type == DataType.Integer ? 1 : IntensityMeasureFields.NumberIncrement,
            decimals: type == DataType.Integer ? 0 : 2,
            storage: type == DataType.Integer ? NumericStorage.Int32 : null,
            propertyName: property, displayType: DeclaredFieldTemplateKey.Integer);

        // 最大值 / 最小值按整数（灰度级）声明，均值/标准差/对比度按浮点。
        yield return Enabled(IntensityMeasureFields.MaxValueLimitEnabled, "最大值判断", nameof(IntensityMeasureSettings.MaxValueLimitEnabled));
        yield return Bound(IntensityMeasureFields.MaxValueLimitLow, "最大值范围下限", nameof(IntensityMeasureSettings.MaxValueLimitLow), DataType.Integer, "0");
        yield return Bound(IntensityMeasureFields.MaxValueLimitHigh, "最大值范围上限", nameof(IntensityMeasureSettings.MaxValueLimitHigh), DataType.Integer, "255");
        yield return Enabled(IntensityMeasureFields.MinValueLimitEnabled, "最小值判断", nameof(IntensityMeasureSettings.MinValueLimitEnabled));
        yield return Bound(IntensityMeasureFields.MinValueLimitLow, "最小值范围下限", nameof(IntensityMeasureSettings.MinValueLimitLow), DataType.Integer, "0");
        yield return Bound(IntensityMeasureFields.MinValueLimitHigh, "最小值范围上限", nameof(IntensityMeasureSettings.MinValueLimitHigh), DataType.Integer, "255");
        yield return Enabled(IntensityMeasureFields.MeanLimitEnabled, "均值判断", nameof(IntensityMeasureSettings.MeanLimitEnabled));
        yield return Bound(IntensityMeasureFields.MeanLimitLow, "均值范围下限", nameof(IntensityMeasureSettings.MeanLimitLow), DataType.Number, "0");
        yield return Bound(IntensityMeasureFields.MeanLimitHigh, "均值范围上限", nameof(IntensityMeasureSettings.MeanLimitHigh), DataType.Number, "255");
        yield return Enabled(IntensityMeasureFields.StdLimitEnabled, "标准差判断", nameof(IntensityMeasureSettings.StdLimitEnabled));
        yield return Bound(IntensityMeasureFields.StdLimitLow, "标准差范围下限", nameof(IntensityMeasureSettings.StdLimitLow), DataType.Number, "0");
        yield return Bound(IntensityMeasureFields.StdLimitHigh, "标准差范围上限", nameof(IntensityMeasureSettings.StdLimitHigh), DataType.Number, "255");
        yield return Enabled(IntensityMeasureFields.ContrastLimitEnabled, "对比度判断", nameof(IntensityMeasureSettings.ContrastLimitEnabled));
        yield return Bound(IntensityMeasureFields.ContrastLimitLow, "对比度范围下限", nameof(IntensityMeasureSettings.ContrastLimitLow), DataType.Number, "0");
        yield return Bound(IntensityMeasureFields.ContrastLimitHigh, "对比度范围上限", nameof(IntensityMeasureSettings.ContrastLimitHigh), DataType.Number, "255");
    }

    private static IReadOnlyList<ToolResultField> RectChildren() => new[]
    {
        new ToolResultField("center", "矩形中心", FixtureDeclarations.Point),
        new ToolResultField("width", "矩形宽度", DataType.Number),
        new ToolResultField("height", "矩形高度", DataType.Number),
        new ToolResultField("angle-degrees", "矩形角度", DataType.Number)
    };

    private static IReadOnlyList<ToolResultField> MaskChildren() => new[]
    {
        new ToolResultField(IntensityMeasureOutput.ImageData, "图像数据", TypeRef.ResourceOf(ResourceKind.Image)),
        new ToolResultField(IntensityMeasureOutput.ImageWidth, "图像宽度", DataType.Integer),
        new ToolResultField(IntensityMeasureOutput.ImageHeight, "图像高度", DataType.Integer),
        new ToolResultField(IntensityMeasureOutput.ImageFormat, "图像像素格式", DataType.Integer)
    };

    private static ToolManifest Build() => new(
        IntensityMeasureTool.Id, "亮度测量",
        "统计检测区域内灰度的最小值、最大值、均值、标准差与直方图对比度，并按上下限判定",
        "intensity-measure", "Measurement", 8,
        Limits()
            .Concat(new[]
            {
                // 原厂 ROISelecter 节点（AlgorithmTab.xml:20-30）。
                new ToolParameterDeclaration(IntensityMeasureFields.RoiType, "Shape",
                    "ROI区域", DataType.Integer, 0,
                    minimum: int.MinValue, maximum: int.MaxValue, step: 1, decimals: 0,
                    storage: NumericStorage.Int32,
                    propertyName: nameof(IntensityMeasureSettings.RoiType),
                    displayType: DeclaredFieldTemplateKey.ROISelecter),
                // 位置修正开关（AssistGroup）；「ROI区域」分组锚点没有 C# 属性，
                // 由工具的 ExtendSettings 追加，不进参数表。
                new ToolParameterDeclaration(IntensityMeasureFields.PositionCorrectionEnabled, "位置修正",
                    "ROI区域", DataType.Boolean, false,
                    propertyName: nameof(IntensityMeasureSettings.PositionCorrectionEnabled),
                    displayType: DeclaredFieldTemplateKey.Boolean)
            })
            .ToArray(),
        new ToolResultDeclaration(IntensityMeasureOutput.Rows,
            new[]
            {
                new ToolResultField(IntensityMeasureOutput.Status, "模块状态", DataType.Integer,
                    storage: NumericStorage.Int32, showInResultPanel: false),
                new ToolResultField(IntensityMeasureOutput.RunTime, "模块耗时 (ms)", DataType.Number,
                    storage: NumericStorage.Float32),
                new ToolResultField(IntensityMeasureOutput.LumMin, "亮度最小值", DataType.Integer,
                    storage: NumericStorage.Int32),
                new ToolResultField(IntensityMeasureOutput.LumMax, "亮度最大值", DataType.Integer,
                    storage: NumericStorage.Int32),
                new ToolResultField(IntensityMeasureOutput.LumMean, "亮度均值", DataType.Number),
                new ToolResultField(IntensityMeasureOutput.LumStd, "亮度标准差", DataType.Number),
                new ToolResultField(IntensityMeasureOutput.HistContrast, "直方图对比度", DataType.Number),
                new ToolResultField(IntensityMeasureOutput.Histogram, "灰度直方图",
                    IntensityMeasureOutput.HistogramType),
                new ToolResultField(IntensityMeasureOutput.Roi, "检测区域", IntensityMeasureOutput.RectangleType,
                    nullable: true, children: RectChildren()),
                new ToolResultField(IntensityMeasureOutput.Mask, "输出掩膜", IntensityMeasureOutput.MaskType,
                    nullable: true, children: MaskChildren())
            },
            // 显示合同指向额外的行端口（原厂 Display.xml 与 Output 段是两份声明）。
            slots: new ToolResultSlots(
                IntensityMeasureOutput.RowIndex,
                IntensityMeasureOutput.Rectangle,
                IntensityMeasureOutput.Region,
                IntensityMeasureOutput.LumMean,
                IntensityMeasureOutput.JudgmentPassed),
            columns: new[]
            {
                // 原厂 Display.xml 的 Result List（datarecord/datalist 的列声明）：
                // Colume="LumMin,LumMax,LumMean,LumStd,HistContrast"
                // （IMVSIntensityMeasureModuDisplay.xml:57-62）。模块状态/耗时/直方图/
                // 检测区域/输出掩膜属于结果树与图表对象，不是当前结果表的列。
                new ToolResultColumn(IntensityMeasureOutput.LumMin, "亮度最小值", 0, key: "lum-min"),
                new ToolResultColumn(IntensityMeasureOutput.LumMax, "亮度最大值", 0, key: "lum-max"),
                new ToolResultColumn(IntensityMeasureOutput.LumMean, "亮度均值", 3, key: "lum-mean"),
                new ToolResultColumn(IntensityMeasureOutput.LumStd, "亮度标准差", 3, key: "lum-std"),
                new ToolResultColumn(IntensityMeasureOutput.HistContrast, "直方图对比度", 3, key: "hist-contrast")
            },
            // 原厂「当前结果」由 datalist 生成结果表（ModuleResultView.xaml:292-301）。
            kind: ResultProjectionKind.StandardTable,
            selectedRectangleColor: new ResultDisplayColor(0, 0, 255),
            shape: ToolResultShape.PropertyList,
            // 原厂 LumHistogram 是独立的 datachart 对象：
            // VerticalAxis Mapping="LumHistogram"，未声明 Width（图表与结果表并存）
            // （IMVSIntensityMeasureModuDisplay.xml:63-67）。
            chart: new ToolResultChart(IntensityMeasureOutput.Histogram, "LumHistogram"),
            // 原厂 Data Record：Content="ModuleStatus:{0}MinValue:{1} MaxValue:{2} AvgValue:{3} StdValue:{4} Contrast:{5}"
            // Mapping="ModuStatus,LumMin,LumMax,LumMean,LumStd,HistContrast"
            // （IMVSIntensityMeasureModuDisplay.xml:51-56）。
            records: new[]
            {
                new ToolResultRecord(
                    "ModuleStatus:{0}MinValue:{1} MaxValue:{2} AvgValue:{3} StdValue:{4} Contrast:{5}",
                    new[]
                    {
                        IntensityMeasureOutput.Status, IntensityMeasureOutput.LumMin, IntensityMeasureOutput.LumMax,
                        IntensityMeasureOutput.LumMean, IntensityMeasureOutput.LumStd, IntensityMeasureOutput.HistContrast
                    })
            }),
        new ToolDisplayDeclaration(new[]
        {
            // 原厂 Display.xml 的 Result List 主图形样式；结果页不显示该行。
            // 检测区域(ROI)、扇环(Annular)与文本(Show Text)才是 ResultShow 的可配置项。
            new ToolDisplayItem(ToolDisplayRole.Graphic, IntensityMeasureResultDisplay.ResultListTitle,
                groupKey: "result-list",
                ok: new ResultDisplayColor(102, 255, 0), ng: new ResultDisplayColor(255, 0, 0), width: 2),
            new ToolDisplayItem(ToolDisplayRole.Inspection, IntensityMeasureResultDisplay.RoiTitle,
                groupKey: "roi",
                ok: new ResultDisplayColor(0, 0, 255), ng: new ResultDisplayColor(255, 0, 0), width: 2),
            new ToolDisplayItem(ToolDisplayRole.ReferencePoint, "基准点",
                groupKey: "reference-point",
                ok: new ResultDisplayColor(102, 255, 0), ng: new ResultDisplayColor(255, 0, 0), width: 2),
            new ToolDisplayItem(ToolDisplayRole.RunPoint, "运行点",
                groupKey: "run-point",
                ok: new ResultDisplayColor(255, 0, 0), ng: new ResultDisplayColor(255, 0, 0), width: 2),
            // 原厂 Show Text 的默认样式保留给结果渲染，不在结果页形成“文本显示”组。
            new ToolDisplayItem(ToolDisplayRole.Text, "文本", groupKey: "text", showVisible: false,
                textContent: IntensityMeasureResultDisplay.DefaultTextContent),
            // ResultShow 的“文本”只有眼睛行，按原厂顺序位于检测区域之后、扇环之前。
            new ToolDisplayItem(ToolDisplayRole.Text, "文本", groupKey: "text-overlay", visibleOnly: true),
            new ToolDisplayItem(ToolDisplayRole.Annulus, "扇环检测区域",
                groupKey: "annulus",
                ok: new ResultDisplayColor(0, 0, 255), ng: new ResultDisplayColor(255, 0, 0), width: 2)
        }),
        ToolInputTemplate.ImageRoiMask,
        sections: new[]
        {
            // 证据 IMVSIntensityMeasureModuAlgorithmTab.xml：
            //   Category Name="Tab_ROI Area"     CanTriggerRun="TRUE"
            //   Category Name="Tab_Check Result" CanTriggerRun="TRUE" SubscribeVisible="False"
            new ToolSectionDeclaration("基本参数", "ROI区域", canTriggerRun: true),
            new ToolSectionDeclaration(IntensityMeasureFields.ResultPage, IntensityMeasureFields.LimitSection,
                canTriggerRun: true, allowReference: false)
        },
        visibility: new[]
        {
            new FieldVisibilityRule(IntensityMeasureFields.MaxValueLimitEnabled, new[] { "true" },
                new[] { IntensityMeasureFields.MaxValueLimitLow, IntensityMeasureFields.MaxValueLimitHigh }),
            new FieldVisibilityRule(IntensityMeasureFields.MinValueLimitEnabled, new[] { "true" },
                new[] { IntensityMeasureFields.MinValueLimitLow, IntensityMeasureFields.MinValueLimitHigh }),
            new FieldVisibilityRule(IntensityMeasureFields.MeanLimitEnabled, new[] { "true" },
                new[] { IntensityMeasureFields.MeanLimitLow, IntensityMeasureFields.MeanLimitHigh }),
            new FieldVisibilityRule(IntensityMeasureFields.StdLimitEnabled, new[] { "true" },
                new[] { IntensityMeasureFields.StdLimitLow, IntensityMeasureFields.StdLimitHigh }),
            new FieldVisibilityRule(IntensityMeasureFields.ContrastLimitEnabled, new[] { "true" },
                new[] { IntensityMeasureFields.ContrastLimitLow, IntensityMeasureFields.ContrastLimitHigh })
        },
        pairs: new[]
        {
            new ToolPairGroupDeclaration("limit.max-value", IntensityMeasureFields.MaxValueLimitLow,
                IntensityMeasureFields.MaxValueLimitHigh, label: "最大值范围"),
            new ToolPairGroupDeclaration("limit.min-value", IntensityMeasureFields.MinValueLimitLow,
                IntensityMeasureFields.MinValueLimitHigh, label: "最小值范围"),
            new ToolPairGroupDeclaration("limit.mean", IntensityMeasureFields.MeanLimitLow,
                IntensityMeasureFields.MeanLimitHigh, label: "均值范围"),
            new ToolPairGroupDeclaration("limit.std", IntensityMeasureFields.StdLimitLow,
                IntensityMeasureFields.StdLimitHigh, label: "标准差范围"),
            new ToolPairGroupDeclaration("limit.contrast", IntensityMeasureFields.ContrastLimitLow,
                IntensityMeasureFields.ContrastLimitHigh, label: "对比度范围")
        },
        inputPresentations: new[]
        {
            new ToolInputPresentation(IntensityMeasureTool.ImageInput, "输入源", "基本参数", "图像输入")
        },
        extraInputs: new[]
        {
            new Port(IntensityMeasureRoi.LocalDocumentId, RoiDocumentValue.Declaration,
                Required: false, EditModes: FieldEditModes.Constant)
        }.Concat(IntensityMeasureRoi.Ports).Concat(IntensityMeasureAssist.Ports).ToArray(),
        extraOutputs: new[] { new Port(IntensityMeasureOutput.Rows, IntensityMeasureOutput.RowsType) },
        manualReferenceSources: new[]
        {
            IntensityMeasureOutput.Status, IntensityMeasureOutput.RunTime,
            IntensityMeasureOutput.LumMin, IntensityMeasureOutput.LumMax,
            IntensityMeasureOutput.LumMean, IntensityMeasureOutput.LumStd,
            IntensityMeasureOutput.HistContrast
        });
}
