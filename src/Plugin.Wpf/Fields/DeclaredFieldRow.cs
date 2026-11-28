using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Wpf.Adapters.Fields;
using SunEyeVision.Plugin.Wpf.Adapters.References;
using SunEyeVision.Plugin.Wpf.Adapters.Text;
using SunEyeVision.Plugin.Wpf.Presenters.Display;
using SunEyeVision.Plugin.Wpf.Presenters.Numeric;
using SunEyeVision.Plugin.Wpf.Presenters.Parameters;

namespace SunEyeVision.Plugin.Wpf.Fields;

/// <summary>
/// 编辑一条声明字段的行宿主：逻辑（状态订阅、校验、提交、引用）保留在 C#，
/// 视觉全部由原参数行 DataTemplate 提供（<see cref="ParameterRowTemplateSelector"/> 按键实例化）。
/// 模板未物化前本类只创建行视图模型，不构造任何逐字段控件树；会话类逻辑由
/// <see cref="ParameterFieldHost"/> 在模板控件 Loaded 后挂接。
/// </summary>
public sealed partial class DeclaredFieldRow : ContentControl, IDisposable, IParameterVisibility
{
    private readonly Port _port;
    private readonly DeclaredFieldState _state;
    private readonly bool _ownsState;
    private readonly ReferenceFieldOptions? _referenceOptions;
    private readonly Func<OutputReference,string>? _formatReference;
    private readonly IReadOnlyDictionary<string,string>? _choiceLabels;
    private readonly DeclaredChoiceDisplayOptions? _choiceDisplay;
    private string? ChoiceError => _choiceDisplay?.ValidateProposal(_state.Accepted);
    private ParameterSetting _setting => _state.Accepted;
    private readonly FieldPresentation? _presentation;
    private bool _referenceMode => _state.IsReferenceMode;
    private TextExpressionOptions? _textExpressions;
    private readonly NativeIntegerRadioOptions? _integerRadioOptions;
    private bool _updatingInput;
    private bool _inlineConstantReference;
    private readonly bool _numericSequence;
    private bool _disposed;
    private string _editError => _state.EditError;
    private readonly bool _allowUnboundReference;
    private readonly bool _showClearButton;
    private readonly bool _composedNumeric;
    private readonly bool _canReference;
    private readonly FieldRowModel? _model;
    private readonly ParameterFieldHost _host;
    private readonly List<DeclaredFieldRow> _children = new();
    private UIElement? _slotContent;
    private bool _presentationVisible = true;
    private double? _labelWidth;

    internal DeclaredFieldState StateForHost => _state;
    internal FieldPresentation? Presentation => _presentation;
    internal ReferenceFieldOptions? ReferenceOptionsForHost => _referenceOptions;
    internal Func<OutputReference,string>? FormatReferenceForHost => _formatReference;
    internal TextExpressionOptions? TextExpressionOptionsForHost => _textExpressions;
    internal bool InlineConstantReference => _inlineConstantReference;
    internal bool NumericSequence => _numericSequence;

    internal void SetReferenceData(object? value) => _model?.SetReferenceData(value);
    internal void SetTextData(object? value) => _model?.SetTextData(value);
    /// <summary>ROISelecter 节点模板按原厂单节点单模板承载复合编辑控件。</summary>
    internal void UseRoiSelecter(FrameworkElement content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (_model?.TemplateKey != DeclaredFieldTemplateKey.ROISelecter)
            throw new InvalidOperationException($"字段 {FieldId} 不是 ROISelecter 节点。");
        _model.SetRoiSelecterSelector(content);
    }

    public string FieldId => _port.Id;
    internal string TemplateKey => _model?.TemplateKey ?? "Slot";
    /// <summary>主输入元素（数值文本框/文本框/订阅删除框/枚举下拉）。</summary>
    public FrameworkElement? InputElement => _host.InputElement;
    public ParameterSetting Setting => _setting;
    internal bool IsDisposed => _disposed || _state.IsDisposed;
    internal bool HasNumericModel => _state.NumericModel is not null;
    internal long NumericEditVersion => _host.NumericEditVersion;
    public bool HasInvalidText => _state.HasInvalidInput || ChoiceError is not null || _children.Any(child => child.HasInvalidText);
    public bool HasPendingEdits => !_disposed && (HasInvalidText || _host.HasPendingEdits || _children.Any(child => child.HasPendingEdits));
    public string Error => _state.Error.Length != 0 ? _state.Error : ChoiceError ?? _children.FirstOrDefault(child => child.HasInvalidText)?.Error ?? "";
    internal NativeParameterItemState NativeItemState => NativeParameterRow.ProjectState(new[] {_state},
        ChoiceError is not null || _children.Any(child => child.NativeItemState != NativeParameterItemState.Normal));
    public event Action? Changed;

    public DeclaredFieldRow(Port port, string label, ParameterSetting initial, Action<ParameterSetting> write,
        ReferenceFieldOptions? references = null, ConstantSetting? constantBackup = null,
        Func<OutputReference,string>? formatReference = null, IReadOnlyDictionary<string,string>? choiceLabels = null,
        FieldPresentation? presentation = null, bool allowUnboundReference = false,
        NativeIntegerRadioOptions? integerRadioOptions = null, DeclaredChoiceDisplayOptions? choiceDisplay = null,
        bool numericSequence = false, bool showClearButton = true)
        : this(new DeclaredFieldState(port, initial, write, constantBackup, allowUnboundReference,
            proposal => choiceDisplay?.ValidateProposal(proposal) ?? integerRadioOptions?.Validate(proposal) ?? references?.ValidateProposal?.Invoke(port, proposal),
            readCurrentValue: references?.ReadCurrentValue is {} read ? () => read(port) : null,
            referenceBehavior: references?.ReadBehavior?.Invoke(port) ?? ParameterReferenceBehavior.StrictExactlyOne),
            label, references, formatReference, choiceLabels, presentation, allowUnboundReference,
            integerRadioOptions, ownsState: true, choiceDisplay: choiceDisplay, numericSequence: numericSequence,
            showClearButton: showClearButton)
    { }

    internal DeclaredFieldRow(DeclaredFieldState state, string label,
        ReferenceFieldOptions? references = null, Func<OutputReference,string>? formatReference = null,
        IReadOnlyDictionary<string,string>? choiceLabels = null, FieldPresentation? presentation = null,
        bool allowUnboundReference = false, NativeIntegerRadioOptions? integerRadioOptions = null, bool ownsState = false,
        bool inlineConstantReference = false, DeclaredChoiceDisplayOptions? choiceDisplay = null, bool numericSequence = false,
        bool showClearButton = true)
    {
        var port = state.Port;
        _state = state; _port = state.Port; _referenceOptions = references; _ownsState = ownsState;
        _formatReference = formatReference; _choiceLabels = choiceLabels; _presentation = presentation;
        _choiceDisplay = choiceDisplay; _integerRadioOptions = integerRadioOptions;
        _allowUnboundReference = allowUnboundReference;
        _showClearButton = showClearButton;
        _numericSequence = numericSequence;
        _inlineConstantReference = inlineConstantReference;
        if (numericSequence && !NativeNumericSequenceProjection.Applies(port))
            throw new ArgumentException("原数值序列投影需要正式浮点序列声明。");
        try
        {
            _choiceDisplay?.ValidatePort(port);
            if (_choiceDisplay is not null && (integerRadioOptions is not null || inlineConstantReference))
                throw new ArgumentException("枚举展示与其他字段组合冲突。");
            if (inlineConstantReference)
            {
                if (port.Type.Shape != ValueShape.Scalar || port.Type.Scalar is not (ScalarKind.Int64 or ScalarKind.Float64)
                    || port.EditModes is not (FieldEditModes.Constant or (FieldEditModes.Constant|FieldEditModes.Reference)))
                    throw new ArgumentException("内联常量需要数值常量或常量/引用字段。");
            }

            if (integerRadioOptions is not null)
            {
                integerRadioOptions.ValidatePort(port);
                if (integerRadioOptions.Validate(_state.Accepted) is {} error)
                    _state.SetEditError(error);
            }

            if (!inlineConstantReference && integerRadioOptions is null && port.Choices is null
                && (numericSequence || port.EditModes != FieldEditModes.Reference && port.Type.Shape == ValueShape.Scalar && port.Type.Scalar is ScalarKind.Int64 or ScalarKind.Float64))
                _state.EnableNumericModel(presentation?.Layout);

            var composed = numericSequence || port.EditModes != FieldEditModes.Reference
                && port.Type.Shape == ValueShape.Scalar && port.Type.Scalar is ScalarKind.Int64 or ScalarKind.Float64;
            _composedNumeric = composed && DeclaredFieldTemplateRegistry.UsesOriginalModes(port, presentation, numericSequence);
            _canReference = references is not null && (port.EditModes & FieldEditModes.Reference) != 0
                && (presentation?.Layout?.AllowReference != false || _setting is (ReferenceSetting or VariableSetting));

            var key = ResolveRowTemplateKey(port, presentation, numericSequence, integerRadioOptions is not null, inlineConstantReference);
            _label = label;
            _model = BuildModel(key, label);
            _host = new ParameterFieldHost(this, _model.TemplateKey, _canReference, numericSequence);

            Tag = port.Id;
            Margin = new Thickness(0);
            MinHeight = 32;
            _slotContent = BuildSlotContent(label);
            if (_slotContent is not null)
            {
                // 原件组合行与普通行同构：左侧标签（LeftRightControl.PartText 经
                // ResourceBinding DisplayNameA）+ 右侧内容；此前组合槽直接替换整行，
                // 导致 OK颜色/NG颜色 等行丢失标签（用户实机 2026-11-13 对照原厂截图）。
                Content = new Native.Composition.ParameterPresentation.ParamTab.LeftRightControl
                {
                    Height = 32,
                    RightContent = _slotContent,
                    DataContext = _model
                };
            }
            else
            {
                // 模板字典必须自带：模板选择器在 Content 赋值时立即求值，
                // 依赖父级 DeclaredFieldsView 提供资源会让单独使用的行直接抛
                // 「未声明的原参数行模板」。原件模板是应用级全局资源，不依赖父级
                // （DeclaredRangeRow.cs:93-95 同样是行内自带）。
                Resources.MergedDictionaries.Add(EditorResources.Shared);
                Content = _model;
                ContentTemplateSelector = ParameterRowTemplateSelector.Instance;
                Loaded += ApplyLabelWidthWhenRealized;
            }
            _state.Changed += OnStateChanged;
            _state.ExplicitlyAccepted += OnExplicitlyAccepted;
            ProjectTemplate();
        }
        catch (Exception failure)
        {
            try
            {
                Dispose();
            }
            catch (Exception cleanup)
            {
                throw new AggregateException("字段行构造和清理均失败。", failure, cleanup);
            }

            throw;
        }
    }

    /// <summary>分类入口给模板键；没有展示声明的字段按端口类型就地归类。</summary>
    private static string ResolveRowTemplateKey(Port port, FieldPresentation? presentation, bool numericSequence,
        bool hasIntegerRadio, bool inlineConstantReference)
    {
        if (presentation is not null)
        {
            return DeclaredFieldTemplateRegistry.ResolveTemplateKey(port, presentation,
                numericSequence: numericSequence, hasIntegerRadio: hasIntegerRadio,
                inlineConstantReference: inlineConstantReference, isDialogPrimary: presentation.Layout?.DialogPrimary == true);
        }

        if (hasIntegerRadio)
            return DeclaredFieldTemplateRegistry.IntegerRadio;
        if (inlineConstantReference)
            return DeclaredFieldTemplateRegistry.Reference;
        if (port.Type.Shape == ValueShape.Resource && (port.EditModes & FieldEditModes.Reference) != 0)
            return DeclaredFieldTemplateRegistry.Reference;
        if (port.EditModes == FieldEditModes.Reference)
            return DeclaredFieldTemplateRegistry.Reference;
        return port.Type.Shape switch
        {
            ValueShape.Scalar => port.Type.Scalar switch
            {
                ScalarKind.Boolean => DeclaredFieldTemplateRegistry.Boolean,
                ScalarKind.Int64 => DeclaredFieldTemplateRegistry.Integer,
                ScalarKind.Float64 => DeclaredFieldTemplateRegistry.NumericPlain,
                ScalarKind.Text => DeclaredFieldTemplateRegistry.String,
                _ => throw new NotSupportedException($"未模板化的标量类型不支持行内模板：{port.Id}（{port.Type}）")
            },
            _ => throw new NotSupportedException($"未模板化的字段类型不支持行内模板：{port.Id}（{port.Type}）")
        };
    }

    private FieldRowModel BuildModel(string key, string label)
    {
        var layout = _presentation?.Layout;
        double minimum = -double.MaxValue, maximum = double.MaxValue, increment = 1;
        int? decimals = null;
        double radioWidth = 0;
        List<FieldRowModel.Entry> entries = new();
        var hasReferenceBranch = false;
        switch (key)
        {
            case DeclaredFieldTemplateRegistry.Integer:
            case DeclaredFieldTemplateRegistry.Float:
                if (layout is {Minimum: not null, Maximum: not null})
                {
                    minimum = layout.Minimum.Value;
                    maximum = layout.Maximum.Value;
                }
                else if (_numericSequence)
                {
                    minimum = -double.MaxValue;
                    maximum = double.MaxValue;
                }
                else if (key == DeclaredFieldTemplateRegistry.Float)
                {
                    // 浮点行没有显式边界即不设限（整数行才由存储精度定范围）。
                    minimum = -double.MaxValue;
                    maximum = double.MaxValue;
                }
                else
                {
                    // 原厂 Integer 节点即 int32：未声明存储精度时按 Int32 处理。
                    var storage = NumericStorageRules.Effective(_port.Type, _port.Storage)
                        ?? NumericStorage.Int32;
                    if (storage is not (NumericStorage.Int32 or NumericStorage.Int64))
                        throw new InvalidOperationException(
                            $"字段 {_port.Id} 的模板键是 {key}，但端口类型 {_port.Type} 的存储精度是 {storage}；" +
                            "整数行必须声明 Int32/Int64 存储（原厂 Integer 节点即 int32）。");
                    var range = NumericStorageRules.IntegerRange(storage);
                    minimum = range.Minimum;
                    maximum = range.Maximum;
                }

                increment = layout?.Increment ?? 1;
                if (key == DeclaredFieldTemplateRegistry.Float)
                    decimals = layout?.DecimalPlaces ?? 2;
                break;
            case DeclaredFieldTemplateRegistry.NumericPlain:
                minimum = layout?.Minimum ?? -double.MaxValue;
                maximum = layout?.Maximum ?? double.MaxValue;
                increment = layout?.Increment ?? 1;
                break;
            case DeclaredFieldTemplateRegistry.IntegerRadio:
                radioWidth = Native.Common.Localization.AppLocalizationService.GetLang("Language") == "English" ? 165 : 89;
                // 原厂单选行的选项来自声明；宿主没按声明传选项时直接失败，不渲染空行。
                if (_integerRadioOptions is null)
                    throw new InvalidOperationException($"字段 {_port.Id} 声明为原整数单选行，但宿主未提供选项。");
                entries = _integerRadioOptions.Choices.Select(choice => new FieldRowModel.Entry(choice.Label, (int)choice.Value)).ToList();
                break;
            case DeclaredFieldTemplateRegistry.Enumeration:
                entries = BuildChoiceEntries();
                break;
            case DeclaredFieldTemplateRegistry.String:
            case DeclaredFieldTemplateRegistry.Reference:
            case DeclaredFieldTemplateRegistry.Boolean:
            case DeclaredFieldTemplateRegistry.BooleanEye:
            case DeclaredFieldTemplateRegistry.BooleanTips:
                hasReferenceBranch = key is DeclaredFieldTemplateRegistry.String or DeclaredFieldTemplateRegistry.Reference;
                break;
        }

        var model = new FieldRowModel(this, key, label, minimum, maximum, increment, decimals, radioWidth, entries, hasReferenceBranch,layout?.BooleanTips);
        if (key == DeclaredFieldTemplateRegistry.IntegerRadio)
            model.TemplateKey = _integerRadioOptions!.UseFiveSlotTemplate ? "RadioSelecter3" : "RadioSelecter";
        return model;
    }

    private List<FieldRowModel.Entry> BuildChoiceEntries()
    {
        var choices = _port.Choices!;
        if (_choiceDisplay is {} display)
        {
            return display.Items.Select(item => new FieldRowModel.Entry(item.Label, item.FormalKey, item.IsAvailable, item.UnavailableReason)).ToList();
        }

        return choices.Keys.Select(key => new FieldRowModel.Entry(_choiceLabels?.GetValueOrDefault(key, key) ?? key, key)).ToList();
    }

    // ---- 组合槽（卡外字段族：图像来源、区域来源、记录/颜色、资源占位） ----
    /// <summary>没有对应行模板族、且工具已显式给出组合控件的字段，沿用原组合槽（单一控件，不逐字段造树）。</summary>
    private UIElement? BuildSlotContent(string label)
    {
        // A registered row template owns every value state, including unset
        // and retained constants. Value-driven slot construction must not
        // override it with record children or a second unset presentation.
        // Region/image selectors are the explicitly registered external slots.
        if (_model.TemplateKey != DeclaredFieldTemplateRegistry.ComposedSlot)
            return null;
        if (_setting is ReferenceSetting or VariableSetting)
            return null;
        // 未设置（如新节点尚未连接上游图像）时保持空槽，不构造内容。
        // 原件在同状态下打开参数页显示的是空输入框，节点可先配置后连接；
        // 抛异常会让整个参数页组装失败，节点变成完全打不开。
        if (_setting is UnsetSetting)
            return null;

        var value = _setting switch
        {
            ConstantSetting constant => constant.Value,
            DisplayExpressionSetting expression when _port.Type == DataType.Text && (_port.EditModes & FieldEditModes.DisplayExpression) != 0 => expression.Text,
            _ => throw new ArgumentException("字段设置与原编辑器声明不匹配：" + _port.Id)
        };

        if (_port.Type.Shape == ValueShape.Record && value is RecordValue record)
        {
            if (_port.Type.Equals(PresentationDeclarations.Rgba))
            {
                var input = new NativeColorPresenter {Height = 32, SelectedColor = Color.FromArgb(
                    checked((byte)record.Get<long>("a")), checked((byte)record.Get<long>("r")),
                    checked((byte)record.Get<long>("g")), checked((byte)record.Get<long>("b")))};
                input.SelectedColorChanged += OnNativeColorChanged;
                return input;
            }
            throw new NotSupportedException($"原件记录字段缺少正式组合模板：{_port.Id}");
        }

        if (_port.Type.Shape is ValueShape.Geometry or ValueShape.Sequence)
            throw new NotSupportedException($"原件几何/集合字段缺少正式组合模板：{_port.Id}");
        return null;
    }

    private bool CurrentSlotGate => !_disposed && IsEnabled && _presentationVisible;

    private void OnNativeColorChanged(object sender, RoutedPropertyChangedEventArgs<Color> e)
    {
        if (_disposed || _updatingInput || sender is not NativeColorPresenter input || !ReferenceEquals(input, _slotContent))
            return;
        if (CurrentSlotGate && IsLoaded && IsVisible && Set(new ConstantSetting(PresentationDeclarations.Color(e.NewValue.R, e.NewValue.G, e.NewValue.B, e.NewValue.A))))
            return;
        var accepted = (RecordValue)((ConstantSetting)_setting).Value!;
        _updatingInput = true;
        try
        {
            input.SetCurrentValue(NativeColorPresenter.SelectedColorProperty, Color.FromArgb(
                checked((byte)accepted.Get<long>("a")), checked((byte)accepted.Get<long>("r")),
                checked((byte)accepted.Get<long>("g")), checked((byte)accepted.Get<long>("b"))));
        }
        finally
        {
            _updatingInput = false;
        }
    }

    private void ApplyLabelWidthWhenRealized(object sender, RoutedEventArgs args)
    {
        if (_labelWidth is not {} width)
            return;
        var body = FindDescendant<Native.Composition.ParameterPresentation.ParamTab.LeftRightControl>(this);
        body?.SetCurrentValue(Native.Composition.ParameterPresentation.ParamTab.LeftRightControl.ChildLeftWidthProperty, width);
        Loaded -= ApplyLabelWidthWhenRealized;
    }

    private static T? FindDescendant<T>(DependencyObject root) where T : DependencyObject
    {
        if (root is T match)
            return match;
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
            if (FindDescendant<T>(VisualTreeHelper.GetChild(root, i)) is {} child)
                return child;
        return null;
    }

    // ---- 状态投影（模板动态绑定） ----
    private bool CurrentTemplateGate => !_disposed && !_updatingInput && IsEnabled && _presentationVisible && IsLoaded && IsVisible;

    private void OnStateChanged()
    {
        if (_disposed)
            return;
        ProjectTemplate();
        // 错误态投影给模板：行校验失败时由平台模板做视觉指示（工具不再自绘提示）。
        _model.Notify(nameof(FieldRowModel.ErrorA));
        _model.Notify(nameof(FieldRowModel.HasErrorA));
        _projectImageSourceSelection?.Invoke();
        Changed?.Invoke();
    }

    private void OnExplicitlyAccepted()
    {
        if (_disposed)
            return;
        ProjectTemplate();
    }

    private void ProjectTemplate()
    {
        if (_disposed || _model is null)
            return;
        _updatingInput = true;
        try
        {
            var unset = _setting is UnsetSetting;
            _model.SetIsSub(_referenceMode);
            _model.SetSubscribeVisible(_canReference && !_composedNumeric && (_port.EditModes & FieldEditModes.Constant) != 0);
            _model.SetClearVisible(_showClearButton && !_numericSequence && !_port.Required && !unset && _port.EditModes != FieldEditModes.Reference);
            _model.SetUnset(unset,
                unset && _port.Type.Shape != ValueShape.Resource
                && (_port.EditModes == FieldEditModes.None || (_port.EditModes & FieldEditModes.Constant) != 0));
            switch (_model.TemplateKey)
            {
                case DeclaredFieldTemplateRegistry.Boolean:
                case DeclaredFieldTemplateRegistry.BooleanEye:
                case DeclaredFieldTemplateRegistry.BooleanTips:
                    _model.SetCurValue(_setting is ConstantSetting {Value: bool accepted} && accepted);
                    break;
                case DeclaredFieldTemplateRegistry.Enumeration:
                    var current = (_setting as ConstantSetting)?.Value as string;
                    _model.SetCurValue(current);
                    if (current is not null && !_port.Choices!.Keys.Contains(current))
                        _state.SetEditError("当前枚举值不在声明选项中，请重新选择。");
                    break;
                case "RadioSelecter" or "RadioSelecter3" when _integerRadioOptions is not null:
                    _model.SetCurValue(_setting is ConstantSetting {Value: long radio}
                        && _integerRadioOptions.Choices.Any(choice => choice.Value == radio) ? (int)radio : null);
                    break;
            }
        }
        finally
        {
            _updatingInput = false;
        }
    }

    // ---- 模板命令回调 ----
    internal void HandleTemplateValueProposal(object? proposed)
    {
        if (_model is not null && proposed is null
            && _model.TemplateKey is DeclaredFieldTemplateRegistry.Boolean or DeclaredFieldTemplateRegistry.BooleanEye or DeclaredFieldTemplateRegistry.BooleanTips)
            return;
        if (_model is null || !CurrentTemplateGate)
        {
            RestoreTemplateProjection();
            return;
        }

        try
        {
            switch (proposed)
            {
                case bool boolean when _model.TemplateKey is DeclaredFieldTemplateRegistry.Boolean or DeclaredFieldTemplateRegistry.BooleanEye or DeclaredFieldTemplateRegistry.BooleanTips:
                    if (_setting is ConstantSetting {Value: bool accepted} && boolean == accepted && _editError.Length == 0)
                        return;
                    if (Set(new ConstantSetting(boolean)))
                        return;
                    break;
                case string key when _model.TemplateKey == DeclaredFieldTemplateRegistry.Enumeration:
                    if (_choiceDisplay is {} display)
                    {
                        var entry = display.Items.FirstOrDefault(item => Equals(item.FormalKey, key));
                        var error = entry is null ? "选项展示快照已经失效。" : !entry.IsAvailable ? entry.UnavailableReason : null;
                        if (error is not null)
                        {
                            _state.SetEditError(error);
                            break;
                        }
                    }

                    if (_setting is ConstantSetting {Value: string acceptedKey} && acceptedKey == key && _editError.Length == 0)
                        return;
                    Set(new ConstantSetting(key));
                    break;
                case int radio when _model.TemplateKey is "RadioSelecter" or "RadioSelecter3":
                    if (Set(new ConstantSetting((long)radio)))
                        return;
                    break;
                default:
                    throw new InvalidOperationException($"模板值提案与行模板不匹配（字段 {_port.Id}）：{proposed?.GetType().Name ?? "null"}");
            }
        }
        finally
        {
            RestoreTemplateProjection();
        }
    }

    internal void HandleTypeChange()
    {
        if (!CurrentTemplateGate)
        {
            RestoreTemplateProjection();
            return;
        }

        try
        {
            if (_referenceMode)
            {
                _state.TryUseConstant();
            }
            else
            {
                _state.EnterReferenceMode();
            }
        }
        finally
        {
            RestoreTemplateProjection();
        }
    }

    internal void HandleUnsetExit()
    {
        if (!CurrentTemplateGate)
            return;
        try
        {
            _state.TryUseConstant();
        }
        finally
        {
            RestoreTemplateProjection();
        }
    }

    internal void HandleClear()
    {
        if (!CurrentTemplateGate)
            return;
        try
        {
            Set(new UnsetSetting());
        }
        finally
        {
            RestoreTemplateProjection();
        }
    }

    private void RestoreTemplateProjection()
    {
        if (_disposed)
            return;
        ProjectTemplate();
        if(!_disposed)_model?.ReapplyCurrentValue();
    }

    private bool Set(ParameterSetting next)
    {
        if (_disposed)
            return false;
        if (_choiceDisplay?.ValidateProposal(next) is {} choiceError)
        {
            _state.SetEditError(choiceError);
            return false;
        }

        if (_integerRadioOptions?.Validate(next) is {} error)
        {
            _state.SetEditError(error);
            return false;
        }

        return _state.TrySet(next);
    }

    // ---- 公开窄 API（对齐原编辑器消费者） ----
    private string _label;
    private string? _referenceSummary;
    public void SetLabel(string text) => _model?.SetDisplayName(text);
    public void SetDescription(string text) => _model?.SetDescription(text);
    public void SetReferenceSummary(string? summary)
    {
        if (_disposed || summary == _referenceSummary) return;
        RetireInteractions();
        if (_disposed) return;
        _referenceSummary = summary;
        _host.SetReferenceSummary(summary);
    }

    /// <summary>为文本字段启用显示表达式会话（必须在行 Loaded 前调用）。</summary>
    public void UseTextExpressions(TextExpressionOptions options)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_textExpressions is not null)
            throw new InvalidOperationException("文本表达式已配置。");
        _textExpressions = options ?? throw new ArgumentNullException(nameof(options));
    }

    internal void SetLabelWidth(double width) => _labelWidth = width;
    internal bool TryApplySetting(ParameterSetting setting) => Set(setting) && !IsDisposed;
    internal void BrowseFolder()
    {
        if (_model.TemplateKey != DeclaredFieldTemplateRegistry.FolderPath || !CurrentTemplateGate ||
            Window.GetWindow(this) is not { IsVisible: true } owner) return;
        var version = _state.AcceptanceVersion;
        var dialog = new Microsoft.Win32.OpenFolderDialog { Title = _model.DisplayNameA };
        if (_setting is ConstantSetting { Value: string path } && System.IO.Directory.Exists(path))
            dialog.InitialDirectory = path;
        if (dialog.ShowDialog(owner) == true && CurrentTemplateGate && ReferenceEquals(Window.GetWindow(this), owner)
            && _state.AcceptanceVersion == version)
            TrySetConstant(dialog.FolderName);
    }
    public bool TrySetConstant(object value)
    {
        if (_host.TrySetConstant(value))
            return true;
        return false;
    }

    public bool TryClear()
    {
        return !IsDisposed && _host.TryClear();
    }

    public bool TryCommitPending()
    {
        if (IsDisposed || ChoiceError is not null)
            return false;
        if (_refreshImageSource is { } refresh)
        {
            var generation = _imageSourceGeneration;
            refresh();
            if (IsDisposed || generation != _imageSourceGeneration || _state.HasInvalidInput)
                return false;
        }
        if (!_host.TryCommitPending())
            return false;
        return _children.All(child => child.TryCommitPending());
    }

    /// <summary>Retire transient interactions without accepting or discarding pending input.</summary>
    public void RetireInteractions()
    {
        if (_disposed)
            return;
        var resume = _presentationVisible && IsVisible;
        ParameterCleanup.Run(new Action[]
        {
            () => ((IParameterVisibility)this).PrepareForVisibility(false),
            () => { if (resume && !_disposed && IsVisible) ((IParameterVisibility)this).PrepareForVisibility(true); }
        });
    }

    internal void RestoreUiProjectionRaw(string raw)
    {
        if (_disposed)
            return;
        _host.RestoreUiProjectionRaw(new NumericPendingEdit(raw, _state.AcceptanceVersion));
        PrepareForVisibilityCore(_presentationVisible && IsVisible);
    }

    internal NumericModelReadResult ReadNumericModel(Func<bool> current, Func<ConstantSetting?>? readCurrentValue = null)
        => _state.ReadNumericModel(() => !_disposed && current(), readCurrentValue);

    void IParameterVisibility.PrepareForVisibility(bool visible)
    {
        if (_disposed)
            return;
        PrepareForVisibilityCore(visible);
    }

    private void PrepareForVisibilityCore(bool visible)
    {
        _presentationVisible = visible;
        var cleanup = new List<Action>
        {
            () => _host.PrepareForVisibility(visible)
        };
        cleanup.AddRange(_children.ToArray().Select(child => (Action)(() => ((IParameterVisibility)child).PrepareForVisibility(visible))));
        if (!visible && _slotContent is ComboBox combo)
            cleanup.Add(() => combo.SetCurrentValue(ComboBox.IsDropDownOpenProperty, false));
        if (!visible && _slotContent is NativeColorPresenter color)
            cleanup.Add(color.ClosePalette);
        ParameterCleanup.Run(cleanup);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        _imageSources = null;
        _state.Changed -= OnStateChanged;
        _state.ExplicitlyAccepted -= OnExplicitlyAccepted;
        Changed = null;
        ParameterCleanup.Run(new Action[]
        {
            () => ParameterCleanup.Run(_children.ToArray().Select(child => (Action)child.Dispose)),
            () => _host?.Dispose(),
            DetachImageSource,
            () =>
            {
                if (_ownsState)
                    _state.Dispose();
            },
            () => { _children.Clear(); _slotContent = null; Content = null; _model?.DisposeProjection(); }
        });
    }

    private sealed record ChoiceItem(string Key, string Label);
}
