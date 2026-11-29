using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using SunEyeVision.Plugin.Contracts;

namespace SunEyeVision.Tool.LineFind.Runtime;

/// <summary>
/// 直线查找字段身份与页签布局。原厂三页签（<c>IMVSLineFindModuAlgorithmTab.xml:4/36/…</c>）：
/// Tab_Basic Params（图像输入 + ROI 区域组）、Tab_Run Params（平铺一行，底部「高级参数」折叠 5 行）、
/// ResultShow（结果判断 + 图像显示）。
/// 文案按取证文档 13.12 的解析口径逐键落实（zh-cn.xaml）；折叠与条件行见 13.6。
/// </summary>
public static class LineFindFields
{
    // 基本参数（Tab_Basic Params）
    /// <summary>
    /// 原厂 <c>ROISelecter Name="RoiType"</c> 节点
    /// （<c>IMVSLineFindModuAlgorithmTab.xml:18-22</c>，形状只有 LineCaliper）；旧方案缺省 0。
    /// </summary>
    public const string RoiType = "RoiType";
    /// <summary>原厂 <c>AssistGroup</c> 的启用开关「位置修正」。</summary>
    public const string PositionCorrectionEnabled = "roi.position-correction";

    // Tab_Run Params / 边缘与卡尺
    public const string FindMode = "find-mode";
    public const string EdgePolarity = "edge-polarity";
    public const string EdgeStrength = "edge-strength";
    public const string KernelSize = "kernel-size";
    public const string RayNum = "ray-num";
    public const string RejectNum = "reject-num";
    public const string RevertFindOrient = "revert-find-orient";
    public const string AngleNormalization = "angle-normalization";
    // 高级参数折叠区（原厂 Expand，13.6 实机 5 行）
    public const string RejectDist = "reject-dist";
    public const string RegionWidth = "region-width";
    public const string InitType = "init-type";
    public const string FitFun = "fit-fun";
    public const string LineAngleEnable = "line-angle-enable";
    public const string ExpectAngle = "expect-angle";
    public const string RotateTolerance = "rotate-tolerance";
    // ResultShow / 结果判断
    public const string FitPointsLimitEnable = "fitpoints-limit-enable";
    public const string FitPointsLimitLow = "fitpoints-limit-low";
    public const string FitPointsLimitHigh = "fitpoints-limit-high";
    public const string AngleLimitEnable = "angle-limit-enable";
    public const string AngleLimitLow = "angle-limit-low";
    public const string AngleLimitHigh = "angle-limit-high";
    public const string ScoreLimitEnable = "score-limit-enable";
    public const string ScoreLimitLow = "score-limit-low";
    public const string ScoreLimitHigh = "score-limit-high";

    private const string BasicPage = "基本参数";
    private const string RoiSection = "ROI区域";
    private const string RunPage = "运行参数";
    private const string RunSection = "运行参数";
    private const string AdvancedSection = "高级参数";
    private const string ResultPage = "结果显示";
    private const string JudgeSection = "结果判断";

    private static readonly TypeRef Boolean = TypeRef.ScalarOf(ScalarKind.Boolean);
    private static readonly TypeRef Integer = TypeRef.ScalarOf(ScalarKind.Int64);
    private static readonly TypeRef Number = TypeRef.ScalarOf(ScalarKind.Float64);
    private static readonly TypeRef Text = TypeRef.ScalarOf(ScalarKind.Text);

    // 原厂枚举以整数码存储，界面以下拉中文显示。
    private static TextChoiceConstraint CodeChoice(params string[] codes) => new(codes);
    private static IReadOnlyDictionary<string, string> CodeLabels(params (string Code, string Label)[] labels)
        => labels.ToDictionary(item => item.Code, item => item.Label, StringComparer.Ordinal);

    // 原厂 EnumEntry：1 Best(RunParam_Max) / 2 First / 3 Last(RunParam_Last) / 4 Mid(RunParam_Close To Mid)。
    private static readonly string[] FindModeCodes = { "1", "2", "3", "4" };
    private static readonly IReadOnlyDictionary<string, string> FindModeLabels =
        CodeLabels(("1", "最强"), ("2", "第一条"), ("3", "最后一条"), ("4", "接近中线"));
    private static readonly string[] EdgePolarityCodes = { "1", "2", "3" };
    private static readonly IReadOnlyDictionary<string, string> EdgePolarityLabels =
        CodeLabels(("1", "从黑到白"), ("2", "从白到黑"), ("3", "任意极性"));
    private static readonly string[] InitTypeCodes = { "1", "2" };
    private static readonly IReadOnlyDictionary<string, string> InitTypeLabels =
        CodeLabels(("1", "全局"), ("2", "局部"));
    private static readonly string[] FitFunCodes = { "1", "2", "3" };
    private static readonly IReadOnlyDictionary<string, string> FitFunLabels =
        CodeLabels(("1", "最小二乘"), ("2", "huber"), ("3", "tukey"));

    public static ToolSchema Schema { get; } = new(
        new[]
        {
            // Tab_Basic Params / ROI区域
            new Port(RoiType, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant),
            new Port(PositionCorrectionEnabled, Boolean, EditModes: FieldEditModes.Constant),
            new Port(LineFindRoi.LocalDocumentId, RoiDocumentValue.Declaration,
                Required: false, EditModes: FieldEditModes.Constant),
            // Tab_Run Params / 边缘与卡尺（原厂该页只有一个无标题 Category）
            new Port(FindMode, Text, Choices: CodeChoice(FindModeCodes), EditModes: FieldEditModes.Constant),
            new Port(EdgePolarity, Text, Choices: CodeChoice(EdgePolarityCodes), EditModes: FieldEditModes.Constant),
            new Port(EdgeStrength, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant | FieldEditModes.Reference),
            new Port(KernelSize, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant | FieldEditModes.Reference),
            new Port(RayNum, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant),
            new Port(RejectNum, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant | FieldEditModes.Reference),
            new Port(RevertFindOrient, Boolean, EditModes: FieldEditModes.Constant),
            new Port(AngleNormalization, Boolean, EditModes: FieldEditModes.Constant),
            // 高级参数折叠区
            new Port(RejectDist, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant | FieldEditModes.Reference),
            new Port(RegionWidth, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant | FieldEditModes.Reference),
            new Port(InitType, Text, Choices: CodeChoice(InitTypeCodes), EditModes: FieldEditModes.Constant),
            new Port(FitFun, Text, Choices: CodeChoice(FitFunCodes), EditModes: FieldEditModes.Constant),
            new Port(LineAngleEnable, Boolean, EditModes: FieldEditModes.Constant),
            new Port(ExpectAngle, Number, Storage: NumericStorage.Float32, EditModes: FieldEditModes.Constant),
            new Port(RotateTolerance, Number, Storage: NumericStorage.Float32, EditModes: FieldEditModes.Constant),
            // ResultShow / 结果判断
            new Port(FitPointsLimitEnable, Boolean, EditModes: FieldEditModes.Constant),
            new Port(FitPointsLimitLow, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant),
            new Port(FitPointsLimitHigh, Integer, Storage: NumericStorage.Int32, EditModes: FieldEditModes.Constant),
            new Port(AngleLimitEnable, Boolean, EditModes: FieldEditModes.Constant),
            new Port(AngleLimitLow, Number, Storage: NumericStorage.Float32, EditModes: FieldEditModes.Constant),
            new Port(AngleLimitHigh, Number, Storage: NumericStorage.Float32, EditModes: FieldEditModes.Constant),
            new Port(ScoreLimitEnable, Boolean, EditModes: FieldEditModes.Constant),
            new Port(ScoreLimitLow, Number, Storage: NumericStorage.Float32, EditModes: FieldEditModes.Constant),
            new Port(ScoreLimitHigh, Number, Storage: NumericStorage.Float32, EditModes: FieldEditModes.Constant)
        }
        .Concat(LineFindRoi.Ports)
        .Concat(LineFindAssist.Ports)
        .ToArray(), Array.Empty<Port>(), new ToolPresentation(new[]
    {
        // Tab_Basic Params / ROI区域
        new FieldPresentation(RoiType, "形状", RoiSection, 50, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.ROISelecter)
        { Layout = new(BasicPage, RoiSection, AllowReference: false) },
        new FieldPresentation(PositionCorrectionEnabled, "位置修正", RoiSection, 51, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Boolean)
        { Layout = new(BasicPage, RoiSection, AllowReference: false) },
        // Tab_Run Params（13.4 实机顺序）
        new FieldPresentation(FindMode, "边缘类型", RunSection, 0, FieldEditorKind.Choice, FindModeCodes, FindModeLabels, DeclaredFieldTemplateKey.Enumeration)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: false) },
        new FieldPresentation(EdgePolarity, "边缘极性", RunSection, 1, FieldEditorKind.Choice, EdgePolarityCodes, EdgePolarityLabels, DeclaredFieldTemplateKey.Enumeration)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: false) },
        new FieldPresentation(EdgeStrength, "边缘阈值", RunSection, 2, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Integer)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: true, Minimum: 1, Maximum: 255, DecimalPlaces: 0, Increment: 1) },
        new FieldPresentation(KernelSize, "滤波尺寸", RunSection, 3, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Integer)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: true, Minimum: 1, Maximum: 50, DecimalPlaces: 0, Increment: 1) },
        new FieldPresentation(RayNum, "卡尺数量", RunSection, 4, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Integer)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: false, Minimum: 2, Maximum: 1000, DecimalPlaces: 0, Increment: 1) },
        new FieldPresentation(RevertFindOrient, "直线查找反向", RunSection, 5, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.BooleanTips)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: false, BooleanTips: new("启用", "关闭")) },
        new FieldPresentation(AngleNormalization, "角度归一化", RunSection, 6, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.BooleanTips)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: false, BooleanTips: new("启用", "关闭")) },
        new FieldPresentation(RejectNum, "剔除点数", RunSection, 7, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Integer)
        { Layout = new(RunPage, RunSection, NoHeader: true, AllowReference: true, Minimum: 0, Maximum: 998, DecimalPlaces: 0, Increment: 1) },
        // 原厂 Expand 折叠区：底部「高级参数 ⌄」，5 行（13.6 实机）。
        new FieldPresentation(RejectDist, "剔除距离", AdvancedSection, 20, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Integer)
        { Layout = new(RunPage, AdvancedSection, AllowReference: true, Advanced: true, Minimum: 1, Maximum: 1000, DecimalPlaces: 0, Increment: 1) },
        new FieldPresentation(RegionWidth, "投影宽度", AdvancedSection, 21, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Integer)
        { Layout = new(RunPage, AdvancedSection, AllowReference: true, Advanced: true, Minimum: 1, Maximum: 100, DecimalPlaces: 0, Increment: 1) },
        new FieldPresentation(InitType, "初始拟合", AdvancedSection, 22, FieldEditorKind.Choice, InitTypeCodes, InitTypeLabels, DeclaredFieldTemplateKey.Enumeration)
        { Layout = new(RunPage, AdvancedSection, AllowReference: false, Advanced: true) },
        new FieldPresentation(FitFun, "拟合方式", AdvancedSection, 23, FieldEditorKind.Choice, FitFunCodes, FitFunLabels, DeclaredFieldTemplateKey.Enumeration)
        { Layout = new(RunPage, AdvancedSection, AllowReference: false, Advanced: true) },
        new FieldPresentation(LineAngleEnable, "角度拟合约束", AdvancedSection, 24, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.BooleanTips)
        { Layout = new(RunPage, AdvancedSection, AllowReference: false, Advanced: true, BooleanTips: new("启用", "关闭")) },
        // 原厂 LineAngleEnable 的触发器：True 时显示期望直线角度 / 直线角度容忍范围。
        new FieldPresentation(ExpectAngle, "期望直线角度", AdvancedSection, 25, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Float)
        { Layout = new(RunPage, AdvancedSection, new(LineAngleEnable, true), Advanced: true, Minimum: -180, Maximum: 180, DecimalPlaces: 2, Increment: 1) },
        new FieldPresentation(RotateTolerance, "直线角度容忍范围", AdvancedSection, 26, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Float)
        { Layout = new(RunPage, AdvancedSection, new(LineAngleEnable, true), Advanced: true, Minimum: 0, Maximum: 180, DecimalPlaces: 2, Increment: 1) },
        // ResultShow / 结果判断
        new FieldPresentation(FitPointsLimitEnable, "拟合点数判断", JudgeSection, 30, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.BooleanTips)
        { Layout = new(ResultPage, JudgeSection, AllowReference: false, BooleanTips: new("启用", "关闭")) },
        new FieldPresentation(FitPointsLimitLow, "拟合点数范围下限", JudgeSection, 31, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.IntegerBettween)
        { Layout = new(ResultPage, JudgeSection, new(FitPointsLimitEnable, true), PairWith: FitPointsLimitHigh, Minimum: 2, Maximum: 99999, DecimalPlaces: 0, Increment: 1, PairMinimum: 2, PairMaximum: 99999, PairDisplayName: "拟合点数范围") },
        new FieldPresentation(FitPointsLimitHigh, "拟合点数范围上限", JudgeSection, 32, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Integer)
        { Layout = new(ResultPage, JudgeSection, new(FitPointsLimitEnable, true), Minimum: 2, Maximum: 99999, DecimalPlaces: 0, Increment: 1) },
        new FieldPresentation(AngleLimitEnable, "角度判断", JudgeSection, 33, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.BooleanTips)
        { Layout = new(ResultPage, JudgeSection, AllowReference: false, BooleanTips: new("启用", "关闭")) },
        new FieldPresentation(AngleLimitLow, "角度范围下限", JudgeSection, 34, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.FloatBettween)
        { Layout = new(ResultPage, JudgeSection, new(AngleLimitEnable, true), PairWith: AngleLimitHigh, Minimum: -180, Maximum: 180, DecimalPlaces: 2, Increment: 1, PairMinimum: -180, PairMaximum: 180, PairDisplayName: "角度范围") },
        new FieldPresentation(AngleLimitHigh, "角度范围上限", JudgeSection, 35, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Float)
        { Layout = new(ResultPage, JudgeSection, new(AngleLimitEnable, true), Minimum: -180, Maximum: 180, DecimalPlaces: 2, Increment: 1) },
        new FieldPresentation(ScoreLimitEnable, "拟合误差判断", JudgeSection, 36, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.BooleanTips)
        { Layout = new(ResultPage, JudgeSection, AllowReference: false, BooleanTips: new("启用", "关闭")) },
        new FieldPresentation(ScoreLimitLow, "拟合误差范围下限", JudgeSection, 37, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.FloatBettween)
        { Layout = new(ResultPage, JudgeSection, new(ScoreLimitEnable, true), PairWith: ScoreLimitHigh, Minimum: 0, Maximum: 9999, DecimalPlaces: 2, Increment: 1, PairMinimum: 0, PairMaximum: 9999, PairDisplayName: "拟合误差范围") },
        new FieldPresentation(ScoreLimitHigh, "拟合误差范围上限", JudgeSection, 38, FieldEditorKind.Scalar, null, null, DeclaredFieldTemplateKey.Float)
        { Layout = new(ResultPage, JudgeSection, new(ScoreLimitEnable, true), Minimum: 0, Maximum: 9999, DecimalPlaces: 2, Increment: 1) }
    }));

    public static InputValues Read(LineFindSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new(Schema.Inputs, new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            [RoiType] = (long)settings.RoiType,
            [PositionCorrectionEnabled] = settings.PositionCorrectionEnabled,
            [FindMode] = settings.FindMode.ToString(CultureInfo.InvariantCulture),
            [EdgePolarity] = settings.EdgePolarity.ToString(CultureInfo.InvariantCulture),
            [EdgeStrength] = (long)settings.EdgeStrength, [KernelSize] = (long)settings.KernelSize,
            [RayNum] = (long)settings.RayNum, [RejectNum] = (long)settings.RejectNum,
            [RevertFindOrient] = settings.RevertFindOrient, [AngleNormalization] = settings.AngleNormalization,
            [RejectDist] = (long)settings.RejectDist, [RegionWidth] = (long)settings.RegionWidth,
            [InitType] = settings.InitType.ToString(CultureInfo.InvariantCulture),
            [FitFun] = settings.FitFun.ToString(CultureInfo.InvariantCulture),
            [LineAngleEnable] = settings.LineAngleEnable, [ExpectAngle] = settings.ExpectAngle, [RotateTolerance] = settings.RotateTolerance,
            [FitPointsLimitEnable] = settings.FitPointsLimitEnable, [FitPointsLimitLow] = (long)settings.FitPointsLimitLow, [FitPointsLimitHigh] = (long)settings.FitPointsLimitHigh,
            [AngleLimitEnable] = settings.AngleLimitEnable, [AngleLimitLow] = settings.AngleLimitLow, [AngleLimitHigh] = settings.AngleLimitHigh,
            [ScoreLimitEnable] = settings.ScoreLimitEnable, [ScoreLimitLow] = settings.ScoreLimitLow, [ScoreLimitHigh] = settings.ScoreLimitHigh
        });
    }

    public static LineFindSettings Materialize(InputValues values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var candidate = new InputValues(Schema.Inputs, values.CopyValues());
        long I(string id) => ToInteger(candidate.Get<object?>(id), id);
        double N(string id) => ToNumber(candidate.Get<object?>(id), id);
        int C(string id) => ToCode(candidate.Get<string>(id), id);
        var result = new LineFindSettings
        {
            RoiType = I(RoiType), PositionCorrectionEnabled = candidate.Get<bool>(PositionCorrectionEnabled),
            FindMode = C(FindMode), EdgePolarity = C(EdgePolarity), EdgeStrength = (int)I(EdgeStrength),
            KernelSize = (int)I(KernelSize), RayNum = (int)I(RayNum), RejectNum = (int)I(RejectNum),
            RevertFindOrient = candidate.Get<bool>(RevertFindOrient), AngleNormalization = candidate.Get<bool>(AngleNormalization),
            RejectDist = (int)I(RejectDist), RegionWidth = (int)I(RegionWidth), InitType = C(InitType), FitFun = C(FitFun),
            LineAngleEnable = candidate.Get<bool>(LineAngleEnable), ExpectAngle = N(ExpectAngle), RotateTolerance = N(RotateTolerance),
            FitPointsLimitEnable = candidate.Get<bool>(FitPointsLimitEnable), FitPointsLimitLow = (int)I(FitPointsLimitLow), FitPointsLimitHigh = (int)I(FitPointsLimitHigh),
            AngleLimitEnable = candidate.Get<bool>(AngleLimitEnable), AngleLimitLow = N(AngleLimitLow), AngleLimitHigh = N(AngleLimitHigh),
            ScoreLimitEnable = candidate.Get<bool>(ScoreLimitEnable), ScoreLimitLow = N(ScoreLimitLow), ScoreLimitHigh = N(ScoreLimitHigh)
        };
        var errors = result.Validate();
        if (errors.Count != 0) throw new ArgumentException(string.Join("；", errors.Select(error => error.Message)));
        return result.Freeze();
    }

    /// <summary>把原厂整数枚举码（下拉选项文本）还原为整数值；未声明选项直接报错，不静默回退。</summary>
    private static int ToCode(object? value, string field)
    {
        if (value is string text && int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var code))
            return code;
        throw new ArgumentException($"字段 {field} 必须是已声明的枚举选项，实际为 {value ?? "空值"}。");
    }

    private static long ToInteger(object? value, string field) => value switch
    {
        long integer => integer,
        int integer => integer,
        _ => throw new ArgumentException($"字段 {field} 必须是整数，实际为 {value?.GetType().Name ?? "空值"}。")
    };

    private static double ToNumber(object? value, string field) => value switch
    {
        double number when double.IsFinite(number) => number,
        float single when float.IsFinite(single) => single,
        long integer => integer,
        int integer => integer,
        _ => throw new ArgumentException($"字段 {field} 必须是有限数值，实际为 {value?.GetType().Name ?? "空值"}。")
    };
}
