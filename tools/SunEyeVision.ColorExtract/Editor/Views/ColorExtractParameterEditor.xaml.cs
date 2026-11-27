using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Tool.ColorExtract.Runtime;

namespace SunEyeVision.Tool.ColorExtract.Wpf.Views;

/// <summary>设计器与运行时共用同一套参数组装链，不另造预览模型。</summary>
public partial class ColorExtractParameterEditor : UserControl, IToolSettingsView, IToolSettingsViewReady
{
    /// <summary>
    /// 原厂 Tab_ROI Area：RoiSelectGroup → ROISelecter(Box SectorRing Sector) →
    /// InheritWayGroup2（四个继承模式）→ AssistGroup；行抑制、编辑宿主与联动由平台统一完成。
    /// </summary>
    private static readonly NativeStandardBasicPageSpec BasicPageSpec = new()
    {
        RoiFieldIds = ColorExtractRoi.Ports.Select(port => port.Id).ToArray(),
        PositionCorrectionFieldId = Runtime.ColorExtractFields.PositionCorrectionEnabled,
        ComposeRoi = (inputs, attach, observe) => ColorExtractRoi.Add(inputs, attach, observe),
        ComposeAssist = ColorExtractAssist.Add,
        CreateRoiDocument = ColorExtractLocalRoi.Create,
        // 原厂 ROISelection="Box SectorRing Sector"。
        RoiShapes = new[] { "Box", "SectorRing", "Sector" }
    };

    private event Action? ViewChanged;
    private bool _disposed;
    private long _generation;
    private ColorExtractRangePanel? _rangePanel;
    private NativeStandardBasicPage? _basicPage;
    private NativeRoiShapeRow? _roiShapeRow;

    public ColorExtractParameterEditor()
    {
        InitializeComponent();
    }

    public ColorExtractParameterEditor(IToolSettingsDraft draft, ToolSettingsViewOptions options)
    {
        InitializeComponent();
        Bind(draft, options);
    }

    public void Bind(IToolSettingsDraft draft, ToolSettingsViewOptions options)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(options);
        var generation = ++_generation;
        Editor.Changed -= OnFieldsChanged;
        var panel = new ColorExtractRangePanel(draft, options.AcceptCandidate);
        var previousPageBuilt = options.PageBuilt;
        var displayOptions = ColorExtractDisplayUi.Configure(options);
        // 抑制集合要合并：显示声明层（基准点/运行点）与本类（颜色区间行）各自加项，覆盖会丢前者。
        var suppressed = new HashSet<string>(displayOptions.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal)
        {
            Runtime.ColorExtractFields.ColorRange
        };
        var anchored = (options.AdditionalAnchoredContents ?? Array.Empty<AnchoredSettingsContent>()).ToList();
        anchored.Add(new AnchoredSettingsContent(Runtime.ColorExtractFields.ColorRange, panel, InsertBefore: true));
        // 有图像输入就必须声明输入区落位；颜色卡片是本工具已声明的首个分组。
        Editor.Bind(draft, displayOptions with
        {
            InputSection = options.InputSection ?? Runtime.ColorExtractFields.BasicPage,
            PageOnlyPages = (options.PageOnlyPages ?? Array.Empty<string>())
                .Concat(new[] { "基本参数", "运行参数", "结果显示" })
                .Distinct(StringComparer.Ordinal)
                .ToArray(),
            SuppressedFieldRows = suppressed,
            HeaderlessSectionAnchors = (options.HeaderlessSectionAnchors ?? new HashSet<string>(StringComparer.Ordinal))
                .Append(Runtime.ColorExtractFields.ColorRange)
                .ToHashSet(StringComparer.Ordinal),
            AdditionalAnchoredContents = anchored,
            // ROI/Assist 组在基本参数页组装：原厂该页只有输入源 + ROI 区域。
            PageBuilt = (page, fields, input) =>
            {
                previousPageBuilt?.Invoke(page, fields, input);
                if (page != Runtime.ColorExtractFields.BasicPage || input is not DeclaredInputFieldsView inputs) return;
                _basicPage?.Dispose();
                _basicPage = NativeStandardBasicPage.Compose(inputs, fields, options, BasicPageSpec);
                // 原厂运行参数模板在颜色空间与通道一之间重挂了一份 RoiSelectControl，
                // 该条目 ROISelection="Box"，所以这里只出矩形一个形状按钮（两处读同一份形状状态）。
                _roiShapeRow?.Dispose();
                _roiShapeRow = _basicPage is null ? null : new NativeRoiShapeRow(_basicPage.RoiHost, new[] { "Box" });
                panel.SetRoiRow(_roiShapeRow);
            }
        });
        if (generation != _generation || _disposed) throw new InvalidOperationException("色彩提取参数组合已重新绑定或关闭。");
        Editor.Changed += OnFieldsChanged;
        _rangePanel = panel;
    }

    public IReadOnlyList<NumericModelReadResult> ReadNumericModels(NumericModelReadScope scope, string? fieldId = null)
    { ObjectDisposedException.ThrowIf(_disposed, this); return Editor.ReadNumericModels(scope, fieldId); }
    public FrameworkElement View => this;
    public bool HasInvalidInput => Editor.HasInvalidInput;
    public bool HasPendingEdits => Editor.HasPendingEdits || _rangePanel?.HasPendingEdits == true;
    public bool HasPendingEditsOutside(IReadOnlySet<string> excludedFields) => Editor.HasPendingEditsOutside(excludedFields);
    public long AcceptedRevision => Editor.AcceptedRevision;
    public IReadOnlyList<string> AcceptedFieldOrder => Editor.AcceptedFieldOrder;
    public FieldSettings CaptureAcceptedFields() => Editor.CaptureAcceptedFields();
    public event Action? Changed { add => ViewChanged += value; remove => ViewChanged -= value; }
    private void OnFieldsChanged() => ViewChanged?.Invoke();
    public bool TryCapture(out FieldSettings fields, out string error)
        => Editor.TryCapture(out fields, out error);
    /// <summary>参数页就绪信号：字段组合在构造内同步完成。</summary>
    public Task ReadyTask => Task.CompletedTask;
    public void Dispose()
    {
        if (_disposed) return; _disposed = true; _generation++;
        Editor.Changed -= OnFieldsChanged;
        ViewChanged = null; _rangePanel = null;
        _roiShapeRow?.Dispose(); _roiShapeRow = null;
        _basicPage?.Dispose(); _basicPage = null;
        Editor.Dispose();
    }
}
