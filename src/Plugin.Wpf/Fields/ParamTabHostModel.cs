using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using SunEyeVision.Plugin.Wpf.Adapters.Fields;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation;

namespace SunEyeVision.Plugin.Wpf.Fields;

/// <summary>
/// 一个页签：原厂 <c>ParamsTabUserControl</c> 的 <c>TabsA</c> 项契约。
/// 绑定名沿用原件（<c>NameA</c>/<c>TabTypeA</c>/<c>IsVisible</c>/<c>Collection</c>），
/// 由原厂模板直接消费，不做二次投影。
/// </summary>
public sealed class ParamTabHostItem : INotifyPropertyChanged
{
    private bool _isSelected;

    public required string NameA { get; init; }
    /// <summary>列表页（一组分组行）/ 面板页（单块自定义内容）。</summary>
    public TabTypeEnum TabTypeA { get; init; } = TabTypeEnum.List;
    public bool IsVisible { get; set; } = true;
    /// <summary>列表页的行集合（已按 <c>GroupName</c> 分好组），或面板页的单元素集合。</summary>
    public object? Collection { get; set; }

    /// <summary>
    /// 原厂页签模板把页签宽度绑到该项的 <c>ParamWidth</c>（原件按页名长度算），
    /// 这里按同一口径给出：每字 14px + 左右各 14px 内边距，最小 60px。
    /// </summary>
    public double ParamWidth => Math.Max(60d, NameA.Length * 14d + 28d);

    /// <summary>原厂页签模板把 <c>TabItem.IsSelected</c> 双向绑到该项。</summary>
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
        }
    }

    /// <summary>
    /// 原厂 <c>TopTabItemStyle</c> 的模板直接展示 <c>Header</c> 且不带模板，
    /// 页签文字因此取 <c>ToString()</c>；返回页名，等价于原先「Header=页键」的行为。
    /// </summary>
    public override string ToString() => NameA;

    public event PropertyChangedEventHandler? PropertyChanged;
}

/// <summary>
/// 原厂参数页宿主的桥接视图模型：把本方的「页 → 行」投影成宿主认的
/// <c>TabsA</c> + <c>TabIndex</c> + <c>ChangeSelectedSubParamCommand</c>，
/// 并提供页脚/外置参数行槽位。
///
/// 说明：<c>Plugin.Wpf</c> 不引用 SDK/Editing 层的 <c>ObservableObject</c>，这里与
/// <see cref="FieldRowModel"/> 保持同一做法——直接实现 <see cref="INotifyPropertyChanged"/>。
/// </summary>
public sealed class ParamTabHostModel : INotifyPropertyChanged
{
    private int _tabIndex;

    public ObservableCollection<ParamTabHostItem> TabsA { get; } = new();

    /// <summary>当前页签下标；与原厂 <c>TabIndex</c> 双向绑定。</summary>
    public int TabIndex
    {
        get => _tabIndex;
        set
        {
            if (_tabIndex == value) return;
            _tabIndex = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TabIndex)));
        }
    }

    /// <summary>页签切换回调（原件在 SelectionChanged 上触发同一个命令）。</summary>
    public ICommand ChangeSelectedSubParamCommand { get; }

    public IReadOnlyList<NativeParameterRow>? ExternParamsListA { get; set; }

    public IReadOnlyList<NativeParameterRow>? BottomExcuteButtonsLeftA { get; set; }

    public IReadOnlyList<NativeParameterRow>? BottomExcuteButtonsA { get; set; }

    public ParamTabHostModel(Action? pageChanged = null)
        => ChangeSelectedSubParamCommand = new Delegate(pageChanged);

    public event PropertyChangedEventHandler? PropertyChanged;

    private sealed class Delegate(Action? action) : ICommand
    {
        public bool CanExecute(object? parameter) => action is not null;
        public void Execute(object? parameter) => action?.Invoke();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
