using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SunEyeVision.Plugin.Wpf.Native.Input.WorkspaceControls.Base;

/// <summary>
/// 节点标题的内联重命名输入框。
///
/// 原件 <c>Apps.PcUI.HeadReNameTextBox</c>（Apps.PcUI.dll，sha256 082EEC58…，用 ilspycmd 11.2 反编译）：
/// <c>TextBox</c> 子类，只加一个 <c>IsReName</c> 布尔——
/// 置 true 时 <c>Focus()</c> + <c>SelectAll()</c>；由 true 落回 false 时把绑定写回源（<c>UpdateSource</c>）。
///
/// 与原件的一处差异：原件用 <c>DefaultStyleKeyProperty.OverrideMetadata</c> 绑定自己的默认样式（在其 BAML 里），
/// 本仓没有该样式字典，故沿用 <c>TextBox</c> 默认样式——节点模板内已显式给出字体、前景、透明度与边框。
/// </summary>
public class HeadReNameTextBox : TextBox
{
    public static readonly DependencyProperty IsReNameProperty = DependencyProperty.Register(
        nameof(IsReName), typeof(bool), typeof(HeadReNameTextBox),
        new PropertyMetadata(false, OnIsReNameChanged));

    public HeadReNameTextBox()
    {
        // 非改名态它只是"显示名称的文本框"：不参与命中、不可聚焦。
        // 否则点节点会先点到文本框（文本被全选、节点选不中），节点命中区就形同虚设。
        ApplyEditable(false);
    }

    public bool IsReName
    {
        get => (bool)GetValue(IsReNameProperty);
        set => SetValue(IsReNameProperty, value);
    }

    private static void OnIsReNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not HeadReNameTextBox box)
        {
            return;
        }
        var wasRenaming = (bool)e.OldValue;
        if ((bool)e.NewValue)
        {
            box.ApplyEditable(true);
            box.Focus();
            box.SelectAll();
        }
        if (wasRenaming)
        {
            box.GetBindingExpression(TextProperty)?.UpdateSource();
            box.ApplyEditable(false);
        }
    }

    /// <summary>改名态才允许输入与命中；落回显示态时把文本写回源后再关掉编辑能力。</summary>
    private void ApplyEditable(bool editing)
    {
        IsReadOnly = !editing;
        Focusable = editing;
        IsTabStop = editing;
        IsHitTestVisible = editing;
    }
}
