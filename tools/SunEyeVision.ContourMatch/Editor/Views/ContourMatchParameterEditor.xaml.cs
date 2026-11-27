using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Regions;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;
using SunEyeVision.Plugin.TemplateStudio.Views;
using SunEyeVision.Tool.ContourMatch.Runtime;

namespace SunEyeVision.Tool.ContourMatch.Wpf.Views;

/// <summary>
/// 原件参数面板的迁移：两个页签（模板参数 / 运行参数）来自参数声明，
/// 模型面板（新建/清空/导出/导入 + 模型摘要）挂在模板参数页「金字塔比例」之前，
/// 对应原件训练对话框 <c>HPPyramidMatchPat</c>（PyramidFeaturepatMatchConfigPanalData）的位置。
/// 宿主仍独占执行、捕获与释放。
/// </summary>
public partial class ContourMatchParameterEditor : UserControl, IToolSettingsView, IToolSettingsViewReady
{
    private ContourMatchTemplatePanel? _templatePanel;
    private NativeRoiEditHost? _roiHost;
    private INativeRoiEditDocument? _roiDocument;
    private NativeAssistUiDraftControls? _fixtureAssist;
    private DeclaredFieldRow? _fixtureSwitch;
    private bool _disposed;

    public ContourMatchParameterEditor()
    {
        InitializeComponent();
    }

    public ContourMatchParameterEditor(IToolSettingsDraft draft, ToolSettingsViewOptions options) : this()
        => Bind(draft, options);

    public void Bind(IToolSettingsDraft draft, ToolSettingsViewOptions options)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(options);
        // 业务宿主（原厂 PanalData 的角色）+ 共用面板（原厂 FeatureMatchConfigPanal 的角色）。
        // 面板负责列表/行内操作/预览，宿主只提供创建/载入/编辑/删除四个动作。
        var host = new ContourMatchTemplatePanel(draft, options.AcceptCandidate, options.RoiFrames);
        _templatePanel = host;
        var panel = new TemplateConfigPanel(new TemplateConfigPanelModel(host));
        // 原厂特征模板页只有模板列表/预览/创建/载入/编辑/删除；训练参数（尺度模式/速度尺度/特征尺度/
        // 阈值模式/边缘阈值/链长模式/最小链长/建模类型）只在 900x534 模板配置窗口右侧，不在参数页 Tab。
        // 证据：hppyramidfeaturepatmatchdialoguistyle.xaml:879-906 + IMVSContourMatchModuAlgorithmTab.xml。
        var suppressed = new HashSet<string>(options.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal)
        {
            ContourMatchFields.ModelData,
            // 训练参数只在模板配置窗口出现（原厂 hppyramid...xaml:879-906）。
            ContourMatchFields.PyramidMode, ContourMatchFields.PyramidScaleLevel, ContourMatchFields.PyramidScaleRLevel,
            ContourMatchFields.EdgeThresholdMode, ContourMatchFields.EdgeThreshold,
            // HALCON 创建参数（最小对比度/轮廓优化）只在模板窗口暴露；
            // 贪婪度/亚像素属于匹配参数，保留在运行参数页显示。
            ContourMatchFields.MinContrast, ContourMatchFields.Optimization
            // 注意：input.roi 是执行输入呈现字段，不属于 settings presentation，不能加入 SuppressedFieldRows。
        };
        // 原厂 FeatureMatchConfigPanal 是 DataTemplate 根、独占"特征模板"Tab 内容区，无自身宽高：
        // docs/07-工具逆向/decompiled/ModuleControls/IMVSHPFeatureMatchModuControl/datatemplate/paramusercontroldatatemplate.xaml:7-9。
        // 因此走框架整页内容挂载，不再当参数行锚点插入（行宿主无法 Stretch 铺满全页）。
        var pageContents = (options.PageContents ?? new Dictionary<string, FrameworkElement>(StringComparer.Ordinal))
            .ToDictionary(entry => entry.Key, entry => entry.Value, StringComparer.Ordinal);
        if (pageContents.TryGetValue(ContourMatchFields.TemplatePage, out var existing) && !ReferenceEquals(existing, panel))
            throw new InvalidOperationException("特征模板页已声明其他整页内容，不能重复挂载。");
        pageContents[ContourMatchFields.TemplatePage] = panel;
        var previousPageBuilt = options.PageBuilt;
        var composed = ContourMatchDisplayUi.Configure(options) with
        {
            // 输入区必须落在已声明的分组上。ModelData 是隐藏的基本页锚点，承载原厂图像输入和 ROI 区域。
            InputSection = options.InputSection ?? ContourMatchFields.ImageInputSection,
            // 原件 AlgorithmTab.xml 的 RangeScaleType 是 RadioSelecterEx2（两项横排单选），
            // 平台对应 IntegerRadio 模板；选项值即整数取值（0=尺度范围 / 1=尺度范围XY）。
            IntegerRadios = MergeIntegerRadios(options.IntegerRadios),
            SuppressedFieldRows = suppressed,
            PageContents = pageContents,
            PageBuilt = (page, fields, input) =>
            {
                previousPageBuilt?.Invoke(page, fields, input);
                // 原件允许节点未连接上游时打开参数页，且 ROI 区域整组照常显示：
                // ROI 是节点自有的本地文档，与上游图像行无关，只是未连接时不能绘制。
                // 未连接时宿主传入的输入 schema 不含 input.image 端口（日志实测 hasImageRow=False），
                // 因此这里不能再以输入行存在为条件，否则整组 ROI 消失。
                if (page == ContourMatchFields.BasicPage && input is DeclaredInputFieldsView inputs)
                {
                    // 原件 Tab_ROI Area 是独立 Category，组内是 7 个独立控件行（ROISelecter +
                    // 三个 GroupLinkItem + AssistGroup），不是一个整块容器。这里同样逐行归组：
                    // 分组键由 ToolSchema.RoiGroups 声明（ContourMatchTool.BuildRoiGroup），
                    // 框架在 DeclaredFieldsView 里按声明注册，AddToGroup 不依赖任何锚点。
                    var roiGroup = ContourMatchFields.RoiInputSection;
                    // 原厂顺序：ROI 组合（ROI区域类型 / ROI创建 / 形状 / 输出掩膜 / 输入掩膜 / 屏蔽区创建 / 屏蔽区）在前。
                    // 组合器传入的 group 是显示名（"ROI区域"），分组键是声明里的 Tab_ROI Area，故统一取声明键。
                    var roi = ContourMatchRoiComposer.Add(inputs, (fieldId, content, group) => fields.AddToGroup(roiGroup, content));
                    _roiDocument = ContourMatchRoiComposer.CreateDocument(inputs);
                    // 原厂 IMVSContourMatchModuAlgorithmTab.xml:29 <ROISelection>Box Polygon</ROISelection>：
                    // 轮廓匹配只支持矩形与多边形，按此声明收敛形状按钮（平台默认是 Box/SectorRing/Sector/Polygon 四种）。
                    _roiHost = new NativeRoiEditHost(inputs, roi, options.RoiFrames, _roiDocument,
                        options.RoiDrawBlockReason, new[] { "Box", "Polygon" });
                    // AssistGroup（位置修正）固定在 ROI 组末尾：开关行 + 选择方式/输入行（原厂四状态截图）。
                    _fixtureSwitch = ContourMatchFixtureComposer.ComposeSwitch(inputs);
                    fields.AddToGroup(roiGroup, _fixtureSwitch);
                    _fixtureAssist = ContourMatchFixtureComposer.Add(inputs, content => fields.AddToGroup(roiGroup, content));
                    _fixtureSwitch.Changed += OnFixtureSwitchChanged;
                    ApplyFixtureEnabled();
                }
            }
        };
        Editor.Bind(draft, composed);
        // _templatePanel 指向业务宿主（需 Dispose）；共用面板本身不持有资源。
        _templatePanel = host;
    }

    /// <summary>
    /// 保留调用方已有的单选组，并补上本工具用 IntegerRadio 模板声明的字段。
    /// 原件 RadioSelecterEx2 的选项在 IMVSContourMatchModuAlgorithmTab.xml 的 EnumEntry 里，
    /// 取值即整数（0=尺度范围 / 1=尺度范围XY）。
    /// </summary>
    private static IReadOnlyDictionary<string, NativeIntegerRadioOptions> MergeIntegerRadios(
        IReadOnlyDictionary<string, NativeIntegerRadioOptions>? existing)
    {
        var radios = existing is null
            ? new Dictionary<string, NativeIntegerRadioOptions>(StringComparer.Ordinal)
            : new Dictionary<string, NativeIntegerRadioOptions>(existing, StringComparer.Ordinal);
        radios[ContourMatchFields.RangeScaleType] = new NativeIntegerRadioOptions(new[]
        {
            new NativeIntegerRadioChoice(0, "尺度范围"),
            new NativeIntegerRadioChoice(1, "尺度范围XY")
        });
        return radios;
    }

    private void OnFixtureSwitchChanged() => ApplyFixtureEnabled();

    private void ApplyFixtureEnabled()
    {
        if (_fixtureAssist is null || _fixtureSwitch is null) return;
        var enabled = _fixtureSwitch.Setting is ConstantSetting { Value: bool value } && value;
        _fixtureAssist.SetPositionCorrectionEnabled(enabled);
        // 原厂 Assist0 的 or 分支（Group.xml:282-357）：位置修正关闭时清空
        // 修正信息与各修正点来源，不是只折叠界面。
        if (!enabled) _fixtureAssist.ClearValues();
    }

    public FrameworkElement View => this;
    public bool HasInvalidInput => Editor.HasInvalidInput;
    public bool HasPendingEdits => Editor.HasPendingEdits || _templatePanel?.HasPendingEdits == true;
    public long AcceptedRevision => Editor.AcceptedRevision;
    public IReadOnlyList<string> AcceptedFieldOrder => Editor.AcceptedFieldOrder;
    public FieldSettings CaptureAcceptedFields() => Editor.CaptureAcceptedFields();
    public IReadOnlyList<NumericModelReadResult> ReadNumericModels(NumericModelReadScope scope, string? fieldId = null)
        => Editor.ReadNumericModels(scope, fieldId);
    public event Action? Changed { add => Editor.Changed += value; remove => Editor.Changed -= value; }
    public bool TryCapture(out FieldSettings fields, out string error) => Editor.TryCapture(out fields, out error);
    /// <summary>参数页就绪信号：模型面板在 Bind 内同步构建。</summary>
    public Task ReadyTask => Task.CompletedTask;

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _roiHost?.Dispose();
        _roiHost = null;
        if (_fixtureSwitch is not null) _fixtureSwitch.Changed -= OnFixtureSwitchChanged;
        _fixtureSwitch = null;
        _fixtureAssist?.Dispose();
        _fixtureAssist = null;
        (_roiDocument as IDisposable)?.Dispose();
        _roiDocument = null;
        _templatePanel = null;
        Editor.Dispose();
    }
}

