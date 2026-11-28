using SunEyeVision.Plugin.Wpf.Adapters.Fields;
using SunEyeVision.Plugin.Wpf.Adapters.References;
using System.Windows;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Adapters.Text;

namespace SunEyeVision.Plugin.Wpf.Presenters.Parameters;

public sealed record AnchoredSettingsContent(string FieldId,FrameworkElement Content,FieldCondition? Condition=null,bool FollowAnchorVisibility=true,bool InsertBefore=false);

/// <summary>InputContent ownership transfers to the settings view on successful attachment.
/// Rebinding the same instance retains it; replacement and final disposal release IDisposable content.
/// If creation fails before attachment, the creating caller releases its unaccepted content.
/// AdditionalPageContents follows the same ownership rule; the same instances are retained on rebind.</summary>
public sealed record ToolSettingsViewOptions(
    ReferenceFieldOptions? ReferenceOptions=null,
    Func<OutputReference,string>? FormatReference=null,
    string? InputSection=null,FrameworkElement? InputContent=null,
    Action<FieldSettings>? AcceptCandidate=null,
    IReadOnlyDictionary<string,NativeIntegerRadioOptions>? IntegerRadios=null,
    Func<FieldGroupCandidate,string?>? ValidateComposition=null,
    IReadOnlyDictionary<string,Func<IReadOnlyList<DeclaredReferenceCandidate>>>? ImageSources=null,
IReadOnlyDictionary<string,ICameraSelectionSource>? CameraSources=null,
    IReadOnlyDictionary<string,IReadOnlyList<FieldCondition>>? ParentConditions=null,
    IReadOnlySet<string>? InlineConstants=null,
    IReadOnlyDictionary<string,TextExpressionOptions>? TextExpressions=null,
    IReadOnlyList<NativeGraphicDisplayOptions>? GraphicDisplays=null,
    IReadOnlyList<NativeTextDisplayOptions>? TextDisplays=null,
    IReadOnlyList<NativeAssistOptions>? AssistCompositions=null,
    string? InputAfterField=null,FieldCondition? InputCondition=null,
    IReadOnlyDictionary<string,FrameworkElement>? AdditionalPageContents=null,
    // 整页内容：对应原厂 DataTemplate 根承载（如 FeatureMatchConfigPanal 独占"特征模板"Tab）。
    // key=参数页名，value=独占该页内容区的视图；不进 NativeParameterRow，由页容器直接 Stretch 铺满。
    IReadOnlyDictionary<string,FrameworkElement>? PageContents=null,
    string? AdditionalAfterField=null,FrameworkElement? AdditionalAfterContent=null,
    FieldCondition? AdditionalAfterCondition=null,
    IReadOnlyList<AnchoredSettingsContent>? AdditionalAnchoredContents=null,
    IReadOnlyDictionary<string,double>? PageLabelWidths=null,
    Func<string?>? ValidateUiState=null,
    IReadOnlySet<string>? SuppressedFieldRows=null,
    IReadOnlyDictionary<string,FrameworkElement>? FieldVisibilitySources=null,
    IReadOnlyDictionary<string,DeclaredChoiceDisplayOptions>? ChoiceDisplays=null,
    SunEyeVision.Plugin.Wpf.Adapters.Regions.NativeRoiFrameSource? RoiFrames=null,
    Func<string?>? RoiDrawBlockReason=null,
    /// <summary>
    /// 工具的 ROI 编辑声明。与 <see cref="ToolSchema.RoiGroups"/>（参数页组结构）配对使用：
    /// 原件由框架按 AlgorithmTab.xml 的 ROISelecter/GroupLinkItem 直接建控件
    /// （RoiGroupDeclaration.cs:16-18「平台据此在分组内直接创建控件，工具不再于运行时挂接」），
    /// 本参数就是框架建控件所需的那份声明。
    /// </summary>
    RoiEditDeclaration? RoiEdit=null,
    /// <summary>
    /// 额外的参数页分组声明（(页, 分组)）。原厂 Category 与参数行同源，
    /// ROI/位置修正这类组内没有设置字段的分组也必须登记，否则工具按声明归组时
    /// DeclaredFieldsView 会抛「Unknown declared presentation group.」。
    /// 由宿主从工具的执行契约注入，工具不再自己造组。
    /// </summary>
    IReadOnlyList<(string Page,string Section)>? ExtraSections=null,
    IReadOnlyList<NativeVisibilityDisplayOptions>? VisibilityDisplays=null,
    Action<string,DeclaredFieldsView,FrameworkElement?>? PageBuilt=null,
    // 基本参数页由平台按声明装配：工具只提供 ROI/Assist 组合工厂与字段身份，
    // 行抑制、ROI 编辑宿主、位置修正开关与生命周期由 NativeStandardBasicPage 统一完成。
    // 为空表示工具自己装配（现状），迁移到声明装配的工具才设置它。
    NativeStandardBasicPageSpec? StandardBasicPage=null,
    // 平台按 options.RoiEdit 自动装配 ROI 组（原厂 ROISelecter 节点 + 模板的等价物）：
    // 工具只声明 ROI 编辑声明，不再自己调组合器与编辑宿主。
    bool ComposeRoiFromDeclaration=false,
    Func<DeclaredFieldsView,FrameworkElement>? InputContentFactory=null,
    bool EagerlyComposePages=false,
    Func<string,ParameterSetting>? ReadInputSetting=null,
    IReadOnlyDictionary<string,NativeInputPlacement>? InputPlacements=null,
    IReadOnlySet<string>? ToolOwnedInputFields=null,
    IReadOnlyList<string>? PageOnlyPages=null,
    /// <summary>
    /// 不呈现的页签：原厂 AlgorithmTab 把整个 Tab 注释掉时（如划片拆分的 ResultShow，
    /// IMVSDivideImageModuAlgorithmTab.xml:85-103），对应设置页不建页签、不组装内容，
    /// 字段与取值仍保留在契约里（原厂参数仍在配置文件中）。
    /// 与 <see cref="PageOnlyPages"/> 不同：后者只决定页顺序，不隐藏页面。
    /// </summary>
    IReadOnlyList<string>? HiddenPages=null,
    /// <summary>编译器从触发器折出的 AND 可见性条件；与 ParentConditions 合并后交给 DeclaredFieldsView。</summary>
    IReadOnlyDictionary<string,IReadOnlyList<FieldCondition>>? VisibilityGates=null,
    InputCompositionMode CompositionMode=InputCompositionMode.NestedLegacy,
    // 引用式呈现字段（原厂 ButtonSelecter 一类）的端口来源：它们的端口由工具执行契约声明，
    // 不进设置契约，参数页据此为这些字段建行。
    IReadOnlyList<Port>? PresentationPorts=null,
    /// <summary>框架按 ROI 声明创建编辑宿主后通知工具复用同一形状状态。</summary>
    Action<SunEyeVision.Plugin.Wpf.Presenters.Regions.NativeRoiEditHost>? RoiHostReady=null,
    Func<string,long?>? ReadRuntimeInteger=null,
    Func<IReadOnlyList<int>>? ReadRuntimeModuleIds=null)
{
    private IReadOnlyDictionary<string,DeclaredChoiceDisplayOptions>? _choiceDisplays=FreezeChoiceDisplays(ChoiceDisplays);
    public IReadOnlyDictionary<string,DeclaredChoiceDisplayOptions>? ChoiceDisplays
    {
        get=>_choiceDisplays;
        init=>_choiceDisplays=FreezeChoiceDisplays(value);
    }
    private static IReadOnlyDictionary<string,DeclaredChoiceDisplayOptions>? FreezeChoiceDisplays(IReadOnlyDictionary<string,DeclaredChoiceDisplayOptions>? values)
        =>values is null?null:new System.Collections.ObjectModel.ReadOnlyDictionary<string,DeclaredChoiceDisplayOptions>(
            values.ToDictionary(entry=>entry.Key,entry=>entry.Value??throw new ArgumentException("枚举展示配置不能为空。"),StringComparer.Ordinal));
}

public interface IToolSettingsView : IDisposable
{
    FrameworkElement View { get; }
    bool HasInvalidInput { get; }
    bool HasPendingEdits { get; }
    bool HasPendingEditsOutside(IReadOnlySet<string> excludedFields) => HasPendingEdits || HasInvalidInput;
    long AcceptedRevision { get; }
    IReadOnlyList<string> AcceptedFieldOrder { get; }
    FieldSettings CaptureAcceptedFields();
    IReadOnlyList<NumericModelReadResult> ReadNumericModels(NumericModelReadScope scope,string? fieldId=null);
    event Action? Changed;
    bool TryCapture(out FieldSettings fields,out string error);
}

/// <summary>Optional readiness contract for views that assemble their selected page asynchronously.</summary>
public interface IToolSettingsViewReady
{
    Task ReadyTask { get; }
}

/// <summary>Refresh input projections when the host adopts a receipt without replacing the view.</summary>
public interface IToolSettingsViewInputProjection
{
    void RefreshAcceptedInputs();
}

/// <summary>Refreshes an original control whose visible state comes from the latest debug result.</summary>
public interface IToolSettingsRuntimeState
{
    void RefreshRuntimeState();
}
