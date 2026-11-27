using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Fields;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;
using SunEyeVision.Tool.PixelCount.Runtime;

namespace SunEyeVision.Tool.PixelCount.Wpf.Views;

/// <summary>
/// 像素统计参数页：字段、默认值与显隐全部来自 Runtime 声明，本层只负责输入区落位与生命周期。
/// 输入区必须落在本工具 schema 真实存在的分组上，否则声明式视图会拒绝组装。
/// </summary>
public sealed class PixelCountParameterEditor : UserControl, IToolSettingsView, IToolSettingsViewReady
{
    private const string InputSection = "阈值范围";

    private static readonly NativeStandardBasicPageSpec BasicPageSpec = new()
    {
        RoiFieldIds = PixelCountRoi.Ports.Select(port => port.Id).ToArray(),
        PositionCorrectionFieldId = PixelCountFields.PositionCorrectionEnabled,
        ComposeRoi = (inputs, attach, observe) => PixelCountRoi.Add(inputs, attach, observe),
        ComposeAssist = PixelCountAssist.Add,
        CreateRoiDocument = PixelCountLocalRoi.Create,
        // 原厂 VA 的 ROISelection="Box SectorRing Sector"（非 VA 才多出 Polygon）。
        RoiShapes = new[] { "Box", "SectorRing", "Sector" }
    };

    private readonly DeclaredSettingsView _editor;
    private NativeStandardBasicPage? _basicPage;
    private DeclaredFieldsView? _settingsFields;
    private IToolSettingsDraft? _draft;
    private Action<FieldSettings>? _acceptCandidate;
    private PixelCountRangeCommands? _rangeCommands;
    private long _lastRangeCount = -1;
    private bool _disposed;

    public PixelCountParameterEditor()
    {
        _editor = new DeclaredSettingsView { SelectedPageIndex = 0 };
        Content = _editor;
    }

    public PixelCountParameterEditor(IToolSettingsDraft draft, ToolSettingsViewOptions options) : this()
        => Bind(draft, options);

    public void Bind(IToolSettingsDraft draft, ToolSettingsViewOptions options)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(options);
        _draft = draft;
        _acceptCandidate = options.AcceptCandidate;
        // 区间数量行本身不显示（原厂运行参数页只有「阈值范围」标题、区间行列表和底部命令条，
        // 见 IMVSPixelCountModuVAControl.UI/RangeConfigListPanel.xaml:17-39）；
        // 条数由底部命令条经宿主通道读写，行显隐由本类按条数切换。
        var previousPageBuilt = options.PageBuilt;
        var displayOptions = PixelCountDisplayUi.Configure(options);
        // 抑制集合要合并：显示声明层（基准点/运行点）与本类（区域类型/输出掩膜/区间数量）各自加项，
        // 覆盖会丢前者。
        var suppressed = new HashSet<string>(displayOptions.SuppressedFieldRows ?? new HashSet<string>(), StringComparer.Ordinal)
        {
            PixelCountFields.RoiAreaType,
            PixelCountFields.OutputMaskEnabled,
            PixelCountFields.RangeCount
        };
        // 原厂命令条在区间列表下方：锚到最后一条槽位行之后（隐藏槽位折叠后即视觉上的最后一行之下）。
        _rangeCommands = new PixelCountRangeCommands(ReadRangeCount, ApplyRangeCount);
        var anchored = (options.AdditionalAnchoredContents ?? Array.Empty<AnchoredSettingsContent>()).ToList();
        anchored.Add(new AnchoredSettingsContent(PixelCountFields.RangeMaximum(PixelCountRanges.MaximumCount - 1),
            _rangeCommands, FollowAnchorVisibility: false));
        _editor.Bind(draft, displayOptions with
        {
            InputSection = options.InputSection ?? "基本参数",
            PageOnlyPages = (options.PageOnlyPages ?? Array.Empty<string>()).Concat(new[] { "基本参数", "运行参数", "结果显示" }).Distinct(StringComparer.Ordinal).ToArray(),
            SuppressedFieldRows = suppressed,
            AdditionalAnchoredContents = anchored,
            PageBuilt = (page, fields, input) =>
            {
                previousPageBuilt?.Invoke(page, fields, input);
                if (page == "运行参数")
                {
                    _settingsFields = fields;
                    RefreshRangeVisibility();
                }
                if (page == "基本参数" && input is DeclaredInputFieldsView inputs)
                {
                    _basicPage?.Dispose();
                    _basicPage = NativeStandardBasicPage.Compose(inputs, fields, displayOptions, BasicPageSpec);
                }
            }
        });
        _lastRangeCount = ReadRangeCount();
        _editor.Changed += OnEditorChanged;
    }

    /// <summary>当前有效区间条数（读草稿已接受值，钳到声明上限）。</summary>
    private long ReadRangeCount()
        => _draft?.CaptureFields().Read(PixelCountFields.RangeCount) is ConstantSetting { Value: long raw }
            ? Math.Clamp(raw, 1, PixelCountRanges.MaximumCount)
            : 1;

    /// <summary>
    /// 原厂命令条改条数：写 <c>range.count</c> 并立即切换槽位行显隐。
    /// 写入走宿主通道（草稿候选 + 接受回调），与其它参数行同一套校验与提交。
    /// </summary>
    private void ApplyRangeCount(long count)
    {
        if (_disposed || _draft is null) return;
        var clamped = Math.Clamp(count, 1, PixelCountRanges.MaximumCount);
        try
        {
            _draft.ApplyFields(
                new Dictionary<string, ParameterSetting>(StringComparer.Ordinal)
                {
                    [PixelCountFields.RangeCount] = new ConstantSetting(clamped)
                },
                candidate => _acceptCandidate?.Invoke(candidate));
        }
        catch (ArgumentException error)
        {
            // 宿主拒绝（越界或校验失败）：保持原条数，错误由行状态投影。
            _lastRangeCount = ReadRangeCount();
            return;
        }
        _lastRangeCount = clamped;
        RefreshRangeVisibility();
        _rangeCommands?.Refresh();
    }

    /// <summary>
    /// 区间数量经模板命令条写入后刷新槽位行显隐。原来由面板回调触发，
    /// 现在行值走统一的 Changed 事件，这里只在条数真的变化时重算。
    /// </summary>
    private void OnEditorChanged()
    {
        if (_disposed || _settingsFields is null || _draft is null) return;
        var count = ReadRangeCount();
        _rangeCommands?.Refresh();
        if (count == _lastRangeCount) return;
        _lastRangeCount = count;
        RefreshRangeVisibility();
    }

    public FrameworkElement View => this;

    public bool HasInvalidInput => _editor.HasInvalidInput;

    public bool HasPendingEdits => _editor.HasPendingEdits;

    public long AcceptedRevision => _editor.AcceptedRevision;

    public IReadOnlyList<string> AcceptedFieldOrder => _editor.AcceptedFieldOrder;

    public event Action? Changed { add => _editor.Changed += value; remove => _editor.Changed -= value; }

    public FieldSettings CaptureAcceptedFields() => _editor.CaptureAcceptedFields();

    public IReadOnlyList<NumericModelReadResult> ReadNumericModels(NumericModelReadScope scope, string? fieldId = null)
        => _editor.ReadNumericModels(scope, fieldId);

    public bool TryCapture(out FieldSettings fields, out string error) => _editor.TryCapture(out fields, out error);

    /// <summary>参数页就绪信号：字段与输入区在 Bind 内同步构建完成。</summary>
    public Task ReadyTask => Task.CompletedTask;

    /// <summary>按当前有效条数切换 32 组区间槽位的行显隐；不销毁字段，引用随槽位保留。</summary>
    private void RefreshRangeVisibility()
    {
        if (_disposed || _settingsFields is null || _draft is null) return;
        var count = _draft.CaptureFields().Read(PixelCountFields.RangeCount) is ConstantSetting { Value: long raw }
            ? (int)Math.Clamp(raw, 1, PixelCountRanges.MaximumCount)
            : 1;
        var all = Enumerable.Range(0, PixelCountRanges.MaximumCount)
            .SelectMany(i => new[] { PixelCountFields.RangeMinimum(i), PixelCountFields.RangeMaximum(i) })
            .ToArray();
        _settingsFields.SetFieldRowsVisibility(all, true);
        if (count < PixelCountRanges.MaximumCount)
        {
            var hidden = Enumerable.Range(count, PixelCountRanges.MaximumCount - count)
                .SelectMany(i => new[] { PixelCountFields.RangeMinimum(i), PixelCountFields.RangeMaximum(i) })
                .ToArray();
            _settingsFields.SetFieldRowsVisibility(hidden, false);
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _editor.Changed -= OnEditorChanged;
        _settingsFields = null;
        _draft = null;
        _acceptCandidate = null;
        _rangeCommands = null;
        _basicPage?.Dispose();
        _basicPage = null;
        _editor.Dispose();
    }
}
