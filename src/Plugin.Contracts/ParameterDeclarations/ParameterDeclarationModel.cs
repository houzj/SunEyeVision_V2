namespace SunEyeVision.Plugin.Contracts.ParameterDeclarations;

/// <summary>
/// 参数页声明文件（原厂模块目录下的参数页描述）与公共组定义的同构数据形状。
/// 只承载"声明里写了什么"，不做类型推导、不持运行时状态；控件到字段的映射由
/// <c>ParameterDeclarationCompiler</c> 完成。属性名与声明标签同名，便于逐条对照证据。
/// </summary>
/// <remarks>
/// 字段清单对照原厂 <c>ParamTab/NameValueItem</c>：
/// <c>Name/NameSpace/AlgorithmIndex/Description/DisplayName/Visibility/AccessMode/
/// Triggers/Initers/ExternIniters/DeIniters/CustomVisible/SubscribeVisible/
/// SupportCommTrigger/StayName/GroupRunParamEnable</c>。
/// </remarks>
/// <param name="Name">声明里的控件名；同时是字段身份（决策：控件名即唯一键）。</param>
/// <param name="DisplayName">显示名，可能是语言键（如 <c>RunParam_Threshold Mode</c>）或英文原文。</param>
/// <param name="AccessMode">访问模式：<c>RW</c>/<c>RO</c>/<c>O</c>/<c>R</c>。</param>
/// <param name="CustomVisible">自定义可见性；原厂用它表示<b>初始可见性</b>，触发器可翻回（不是永久隐藏）。</param>
/// <param name="SubscribeVisible">是否允许该行切换到订阅态；原厂缺省为允许。</param>
/// <param name="PanVisible">面板可见性；显示对象使用。</param>
/// <param name="AlgorithmIndex">算法槽位索引原样保留（只作追溯，不参与运行时）。</param>
public sealed record DeclarationCommon
{
    public required string Name { get; init; }
    public string? NameSpace { get; init; }
    public string? DisplayName { get; init; }
    public string? Description { get; init; }
    public string? AccessMode { get; init; }
    public string? Visibility { get; init; }
    public bool CustomVisible { get; init; } = true;
    public bool SubscribeVisible { get; init; } = true;
    public bool SupportCommTrigger { get; init; }
    public string? StayName { get; init; }
    public bool GroupRunParamEnable { get; init; } = true;
    /// <summary>面板可见性；原厂 <c>ImageViewConfig.PanVisible</c> 缺省为 true。</summary>
    public bool PanVisible { get; init; } = true;
    public string? AlgorithmIndex { get; init; }
    public DeclarationTriggers Triggers { get; init; } = DeclarationTriggers.Empty;
}

/// <summary>声明元素基类：公共属性集中在 <see cref="Common"/>。</summary>
public abstract record ParameterDeclarationElement(DeclarationCommon Common)
{
    public string Name => Common.Name;
    public string? DisplayName => Common.DisplayName;
    public string? Description => Common.Description;
    public string? AccessMode => Common.AccessMode;
    public string? Visibility => Common.Visibility;
    public bool CustomVisible => Common.CustomVisible;
    public bool SubscribeVisible => Common.SubscribeVisible;
    public bool SupportCommTrigger => Common.SupportCommTrigger;
    public string? StayName => Common.StayName;
    public bool GroupRunParamEnable => Common.GroupRunParamEnable;
    public string? NameSpace => Common.NameSpace;
    public bool PanVisible => Common.PanVisible;
    public string? AlgorithmIndex => Common.AlgorithmIndex;
    public DeclarationTriggers Triggers => Common.Triggers;

    /// <summary>声明元素名（控件类型），如 <c>Integer</c>、<c>Enumeration</c>、<c>ROISelecter</c>。</summary>
    public abstract string ElementKind { get; }
}

/// <summary>单值数值控件（<c>Integer</c>/<c>Float</c>）。</summary>
public sealed record NumberDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    /// <summary>元素名：<c>Integer</c> 或 <c>Float</c>。</summary>
    public required string NumericKind { get; init; }
    public string? DefaultValue { get; init; }
    public string? CurValue { get; init; }
    public string? MinValue { get; init; }
    public string? MaxValue { get; init; }
    public string? IncValue { get; init; }
    public string? Unit { get; init; }
    public override string ElementKind => NumericKind;
}

/// <summary>开关控件（<c>Boolean</c>）。</summary>
public sealed record BooleanDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public string? DefaultValue { get; init; }
    public string? CurValue { get; init; }
    /// <summary>选中/未选中提示文案。</summary>
    public string? SelectedTips { get; init; }
    public string? UnselectedTips { get; init; }
    public override string ElementKind => "Boolean";
}

/// <summary>枚举条目。</summary>
public sealed record EnumerationDeclarationEntry(
    string? Name,
    string? Value,
    string? DisplayName,
    string? Description,
    bool IsImplemented);

/// <summary>下拉枚举（<c>Enumeration</c>/<c>EnumerationG</c>/<c>EnumerationObj_sub</c> 等）。</summary>
public sealed record EnumerationDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public required string EnumerationKind { get; init; }
    public string? DefaultValue { get; init; }
    public string? CurValue { get; init; }
    /// <summary>未选中时的占位文案键；原厂缺省为 <c>Lang_PlzChoose</c>。</summary>
    public string? PlaceholderKey { get; init; }
    public IReadOnlyList<EnumerationDeclarationEntry> Entries { get; init; } = Array.Empty<EnumerationDeclarationEntry>();
    public override string ElementKind => EnumerationKind;
}

/// <summary>
/// 选择器条目（单选/多选/形状选择共用）。
/// 身份取 <see cref="Value"/>：原厂 <c>EnumEntry</c> 同时有 <c>Value(int)</c> 与可选 <c>Name</c>，
/// 而选择器样例条目只给 <c>Value</c> + <c>DisplayName</c>（Group.xml 的 RoiSelect）。
/// </summary>
public sealed record SelectorDeclarationEntry(
    string? Name,
    string? Value,
    string? DisplayName,
    string? Description,
    bool IsImplemented);

/// <summary>
/// 选择器族（形状选择、单选框、按钮选择等）。
/// 取值语义按原厂类区分：<c>RadioSelecter.CurValue</c> 是 <c>int</c>（ParamTab/RadioSelecter.cs），
/// 而 <c>ButtonSelecter.CurValue</c> 是 <c>string</c>（ParamTab/ButtonSelecter.cs），
/// 后者只能当不透明字符串，不得做数值归一。
/// </summary>
public sealed record SelectorDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public required string SelectorKind { get; init; }
    public string? DefaultValue { get; init; }
    public string? CurValue { get; init; }
    /// <summary>形状白名单（空格分隔），仅形状选择器使用。</summary>
    public string? ShapeSelection { get; init; }
    /// <summary>选择模式（Single/Multi）。</summary>
    public string? SelectType { get; init; }
    public bool? FullScreenEnable { get; init; }
    public string? RoiMaxNum { get; init; }
    /// <summary>
    /// 形状模块开关：原厂 <c>ROISelecter</c> 的 <c>Box_ModuleEnable</c> 等 14 个布尔，
    /// 决定该形状是否可选（比 <see cref="ShapeSelection"/> 更细的运行时开关）。
    /// </summary>
    public IReadOnlyDictionary<string, bool> ShapeModuleEnable { get; init; } =
        new Dictionary<string, bool>(StringComparer.Ordinal);
    public bool IsCurRoi { get; init; } = true;
    public bool IsDisplaySeq { get; init; }
    public bool IsListenResultView { get; init; }
    public bool IsShowCaliperParam { get; init; } = true;
    public bool IsDisplayLabel { get; init; }
    public string? DisplayLabel { get; init; }
    /// <summary>原厂 <c>IsAvoid</c>：<c>SelectType == "Avoid"</c>。</summary>
    public bool IsAvoid => string.Equals(SelectType, "Avoid", StringComparison.OrdinalIgnoreCase);
    public IReadOnlyList<SelectorDeclarationEntry> Entries { get; init; } = Array.Empty<SelectorDeclarationEntry>();
    /// <summary>原厂 <c>ButtonSelecter.ReadOnly</c>（ButtonSelecter.cs:30）：文本框只读。</summary>
    public bool ReadOnly { get; init; }
    /// <summary>原厂 <c>ButtonSelecter.SubscribeInPopWindowEnable</c>（ButtonSelecter.cs:59），缺省 true。</summary>
    public bool SubscribeInPopWindowEnable { get; init; } = true;
    /// <summary>原厂 <c>ButtonSelecter.ButtonParam</c>（ButtonSelecter.cs:43）。</summary>
    public string? ButtonParam { get; init; }
    public override string ElementKind => SelectorKind;
}

/// <summary>公共组引用（<c>GroupLinkItem</c>）。</summary>
public sealed record GroupReferenceElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    /// <summary>指向公共组定义里的组名。</summary>
    public required string GroupName { get; init; }
    public override string ElementKind => "GroupLinkItem";
}

/// <summary>成对区间容器（整数/浮点区间），子项为上下限。</summary>
public sealed record RangeDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public required string RangeKind { get; init; }
    public string? DefaultValue { get; init; }
    public string? MinValue { get; init; }
    public string? MaxValue { get; init; }
    public IReadOnlyList<ParameterDeclarationElement> Bounds { get; init; } = Array.Empty<ParameterDeclarationElement>();
    public override string ElementKind => RangeKind;
}

/// <summary>折叠容器（"更多"），自身无字段。</summary>
public sealed record ExpandDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public string? DefaultValue { get; init; }
    public string? CurValue { get; init; }
    public override string ElementKind => "Expand";
}

/// <summary>结果显示页的图像显示行。</summary>
public sealed record ImageViewDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    /// <summary>绑定的显示对象名（来自声明里的显示桥接参数）。</summary>
    public string? BoundDisplayObject { get; init; }
    public override string ElementKind => "ImageViewConfig";
}

/// <summary>组内的分类边界（公共组用 Category 包装子项，作为分组标题）。</summary>
public sealed record CategoryDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public IReadOnlyList<ParameterDeclarationElement> Elements { get; init; } = Array.Empty<ParameterDeclarationElement>();
    public override string ElementKind => "Category";
}

/// <summary>
/// 底部执行命令（原厂 <c>BottomCommand : Command : NameValueItem</c> 及其子类
/// <c>ExecuteOnceBottomCommand/ContinuousExecuteBottomCommand/StopExecuteBottomCommand</c>）。
/// 命令自身是一个参数项（有名字/显隐/触发器），并通过 <c>CommandSetter</c> 指定执行动作。
/// </summary>
public sealed record CommandDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public required string CommandKind { get; init; }
    public string? DefaultValue { get; init; }
    public string? CurValue { get; init; }
    public bool NeedPopTip { get; init; }
    public string? ToolTipMessage { get; init; }
    public string? MaxWidth { get; init; }
    /// <summary>命令动作（<c>CommandSetter/OperationName</c>）。</summary>
    public string? Operation { get; init; }
    /// <summary>命令动作参数（<c>CommandSetter/OperationParams</c>）。</summary>
    public string? OperationParameters { get; init; }
    public override string ElementKind => CommandKind;
}

/// <summary>未建模的声明元素；保留原文以便后续逐项迁移，不静默丢弃。</summary>
public sealed record UnmodelledDeclarationElement(DeclarationCommon Common) : ParameterDeclarationElement(Common)
{
    public required string DeclaredKind { get; init; }
    public override string ElementKind => DeclaredKind;
}

/// <summary>触发条件：属性名 + 期望值（值缺省表示"任意"）。</summary>
public sealed record DeclarationCondition(string Property, string? Value);

/// <summary>
/// 触发动作：目标名 + 操作名 + 参数 + 属性名 + 值。
/// 对照原厂 <c>ParamTab/Setter</c> 的 <c>TargetName/OperationName/OperationParams/PropertyName/Value</c>。
/// </summary>
public sealed record DeclarationSetter(
    string? TargetName,
    string OperationName,
    string? OperationParams,
    string? PropertyName = null,
    string? Value = null);

/// <summary>一条触发规则（单条件或多条件）。</summary>
public sealed record DeclarationTriggerRule(
    IReadOnlyList<DeclarationCondition> Conditions,
    /// <summary>多条件组合方式；null 视为 and，取值 <c>or</c>/<c>and</c>。</summary>
    string? LogicCondition,
    IReadOnlyList<DeclarationSetter> Setters);

/// <summary>
/// 触发规则与动作集合。原厂 <c>NameValueItem</c> 有四个集合：
/// <c>Triggers</c>（条件规则）、<c>Initers</c>（初始化动作）、
/// <c>ExternIniters</c>（外部初始化动作）、<c>DeIniters</c>（反初始化动作）。
/// </summary>
public sealed record DeclarationTriggers(
    IReadOnlyList<DeclarationTriggerRule> Rules,
    IReadOnlyList<DeclarationSetter> Initers,
    IReadOnlyList<DeclarationSetter> ExternIniters,
    IReadOnlyList<DeclarationSetter> DeIniters)
{
    public static DeclarationTriggers Empty { get; } = new(
        Array.Empty<DeclarationTriggerRule>(),
        Array.Empty<DeclarationSetter>(),
        Array.Empty<DeclarationSetter>(),
        Array.Empty<DeclarationSetter>());
}

/// <summary>一个页签。</summary>
public sealed record ParameterDeclarationTab(string Name, IReadOnlyList<ParameterDeclarationCategory> Categories);

/// <summary>一个分类（原厂 Category），可带触发运行与订阅可见性。</summary>
public sealed record ParameterDeclarationCategory(
    string Name,
    string? DisplayName,
    bool CanTriggerRun,
    bool NoHeader,
    bool SubscribeVisible,
    IReadOnlyList<ParameterDeclarationElement> Elements);

/// <summary>底部执行区声明：左侧按钮与右侧命令，均由声明项承载。</summary>
public sealed record ParameterExecutionBottom(
    IReadOnlyList<ParameterDeclarationElement> LeftButtons,
    IReadOnlyList<ParameterDeclarationElement> Commands);

/// <summary>一份参数页声明的解析结果。</summary>
public sealed record ParameterDeclarationFile(
    IReadOnlyList<ParameterDeclarationTab> Tabs,
    ParameterExecutionBottom Bottom);
