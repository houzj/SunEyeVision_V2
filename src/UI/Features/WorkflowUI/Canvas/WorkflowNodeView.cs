using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.UI.Features.WorkflowUI.Canvas;

/// <summary>
/// 节点视图宿主：对应原件 DiagramItem，由控件自身维护命中状态与端口显隐。
/// 状态与可见性都由代码直接控制，不依赖模板内的绑定解析。
/// </summary>
public class WorkflowNodeView : ContentControl
{
    public static readonly DependencyProperty IsHitedProperty = DependencyProperty.Register(
        nameof(IsHited),
        typeof(bool),
        typeof(WorkflowNodeView),
        new PropertyMetadata(false, OnIsHitedChanged));

    public static readonly DependencyProperty IsWorkAreaLockedProperty = DependencyProperty.Register(
        nameof(IsWorkAreaLocked), typeof(bool), typeof(WorkflowNodeView),
        new PropertyMetadata(false, OnIsHitedChanged));

    public bool IsWorkAreaLocked
    {
        get => (bool)GetValue(IsWorkAreaLockedProperty);
        set => SetValue(IsWorkAreaLockedProperty, value);
    }

    private const string PortLayerName = "PortLayer";
    private FrameworkElement? _portLayer;

    public WorkflowNodeView()
    {
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        // 原厂「断开连接」子菜单的数据源是节点的 DisLinkTo；本仓在菜单打开前按当前连线重建。
        ContextMenuOpening += OnNodeContextMenuOpening;
    }

    private void OnNodeContextMenuOpening(object sender, ContextMenuEventArgs e)
    {
        if (DataContext is not CanvasNodeProjection node) return;
        if (FindAncestorCanvas(this) is not { } canvas) return;
        node.ReplaceLinkSources(canvas.BuildLinkSources(node));
    }

    /// <summary>节点是否被鼠标命中；命中时四向端口显示，与原件 DiagramItem.IsHited 同名同义。</summary>
    public bool IsHited
    {
        get => (bool)GetValue(IsHitedProperty);
        set => SetValue(IsHitedProperty, value);
    }

    protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        if (e.Property == IsMouseOverProperty)
        {
            IsHited = (bool)e.NewValue;
        }
        else if (e.Property == IsEnabledProperty)
        {
            ApplyPortVisibility();
        }
    }

    private static void OnIsHitedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((WorkflowNodeView)d).ApplyPortVisibility();

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplyPortVisibility();
        // 原厂右键菜单（diagramitemtemplate.xaml:801-925）的命令绑在节点数据对象上；
        // 本仓由画布实现命令，节点视图加载时注入给该节点的适配对象。
        if (DataContext is CanvasNodeProjection node && FindAncestorCanvas(this) is { } canvas)
        {
            node.VisualAdapter.Commands = canvas.NodeCommands;
        }
    }

    private static WorkflowCanvasControl? FindAncestorCanvas(DependencyObject start)
    {
        for (var current = VisualTreeHelper.GetParent(start); current is not null; current = VisualTreeHelper.GetParent(current))
        {
            if (current is WorkflowCanvasControl canvas) return canvas;
        }
        return null;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e) => _portLayer = null;

    /// <summary>按当前命中状态直接设置端口层可见性。</summary>
    private void ApplyPortVisibility()
    {
        _portLayer ??= FindDescendantByName(this, PortLayerName);
        if (_portLayer is null)
        {
            return;
        }

        _portLayer.Visibility = IsHited && IsEnabled && !IsWorkAreaLocked
            ? Visibility.Visible : Visibility.Collapsed;
    }

    private static FrameworkElement? FindDescendantByName(DependencyObject root, string name)
    {
        int count = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, i);
            if (child is FrameworkElement element && string.Equals(element.Name, name, StringComparison.Ordinal))
            {
                return element;
            }

            FrameworkElement? found = FindDescendantByName(child, name);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}
