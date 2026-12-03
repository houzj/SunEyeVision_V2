using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SunEyeVision.Plugin.Wpf.Native.Composition.ParameterPresentation.ParamTab;
using SunEyeVision.Plugin.Wpf.Presenters.Regions;

namespace SunEyeVision.Plugin.Wpf.Presenters.Parameters;

/// <summary>
/// 运行参数模板里的「颜色区域选择」行。
/// 证据：原厂 <c>IMVSColorExtractModuControl/datatemplate/paramusercontroldatatemplate.xaml:93</c>
/// 在颜色空间之下、通道一之上重挂了一份 <c>RoiSelectControl</c>；标签取节点 DisplayName
/// （<c>IMVSColorExtractModuAlgorithmTab.xml:38-45</c> 的 <c>ColorAreaSelection</c>，zh-cn：颜色区域选择），
/// 按钮集合按该条目的 <c>ROISelection</c> 过滤（本工具有效值只有 Box）。
/// 控件不存状态：白名单与选中态都来自 ROI 编辑宿主，和基本参数页的 ROI 行是同一份。
/// </summary>
public sealed class NativeRoiShapeRow : ContentControl, IDisposable
{
    /// <summary>原厂 RoiSelectControl 的形状顺序与按钮样式键（SectorRing → Sector → Box → Polygon）。</summary>
    private static readonly (string Declared, string Kind, string StyleKey)[] Catalog =
    {
        ("SectorRing", "annulus", "RingRoiBtnStyle"),
        ("Sector", "sector", "SectorRoiBtnStyle"),
        ("Box", "rectangle", "BoxRoiBtnStyle"),
        ("Polygon", "polygon", "PolygonRoiBtnStyle"),
        ("OverSector", "over-sector", "OverSectorRoiBtnStyle"),
        ("UroBox", "uro-box", "UroBoxRoiBtnStyle"),
        ("LineBox", "line-box", "LineBoxRoiBtnStyle"),
        ("SeqBox", "seq-box", "LineBoxRoiBtnStyle"),
        ("PolygonCaliper", "polygon-caliper", "PolygonCaliperRoiBtnStyle"),
        ("SectorCaliper", "sector-caliper", "SectorCaliperRoiBtnStyle"),
        ("CircleCaliper", "circle-caliper", "CircleCaliperRoiBtnStyle"),
        ("LineCaliper", "line-caliper", "LineCaliperRoiBtnStyle"),
        ("Point", "point", "PointRoiBtnStyle"),
        ("Line", "line", "LineRoiBtnStyle"),
        ("CircleMes", "circle", "CircleMesRoiBtnStyle")
    };

    private readonly NativeRoiEditHost _host;
    private readonly List<(ToggleButton Button, string Kind)> _buttons = new();
    private bool _disposed;

    /// <param name="declaredShapes">原厂 ROISelection 声明（如 <c>Box</c>）；为空表示不按声明过滤。</param>
    /// <param name="displayNameKey">行标签的资源键；为空时用 <c>ColorAreaSelection</c>。</param>
    public NativeRoiShapeRow(NativeRoiEditHost host, IReadOnlyList<string>? declaredShapes,
        string? displayNameKey = null)
    {
        ArgumentNullException.ThrowIfNull(host);
        _host = host;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Resources = new ResourceDictionary
        {
            MergedDictionaries =
            {
                new ResourceDictionary
                {
                    Source = new Uri(
                        "/SunEyeVision.Plugin.Wpf;component/Themes/Native/Composition/Regions/RoiResources.xaml",
                        UriKind.Relative)
                }
            }
        };
        Content = Compose(declaredShapes ?? Array.Empty<string>(), displayNameKey ?? "ColorAreaSelection");
        _host.ShapeChanged += OnShapeChanged;
        Refresh();
    }

    /// <summary>本行实际显示的声明形状名（顺序同原厂）。</summary>
    public IReadOnlyList<string> DeclaredShapes { get; private set; } = Array.Empty<string>();

    /// <summary>把按钮选中态重新对齐宿主当前形状（点按钮、起画、取消绘制后调用）。</summary>
    public void Refresh()
    {
        if (_disposed) return;
        var shape = _host.Shape;
        foreach (var (button, kind) in _buttons)
            button.IsChecked = string.Equals(shape, kind, StringComparison.Ordinal);
    }

    private FrameworkElement Compose(IReadOnlyList<string> declaredShapes, string displayNameKey)
    {
        ValidateDeclaredShapes(declaredShapes);
        var allowed = declaredShapes.Select(Declaration).Where(key => key.Length != 0)
            .ToHashSet(StringComparer.Ordinal);
        var shapes = Catalog.Where(entry => allowed.Count == 0 || allowed.Contains(entry.Declared)).ToArray();
        DeclaredShapes = shapes.Select(entry => entry.Declared).ToArray();

        var row = new LeftRightControl { Height = 32, ChildLeftWidth = 108, Margin = new Thickness(0) };
        var label = new TextBlock { VerticalAlignment = VerticalAlignment.Center };
        label.SetResourceReference(TextBlock.TextProperty, displayNameKey);
        AutomationProperties.SetName(label, displayNameKey);
        row.LeftContent = label;

        var panel = new WrapPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
        foreach (var entry in shapes)
        {
            var button = new ToggleButton { Background = Brushes.Transparent };
            button.SetResourceReference(StyleProperty, entry.StyleKey);
            button.SetResourceReference(FrameworkElement.ToolTipProperty, entry.Declared);
            AutomationProperties.SetName(button, entry.Declared);
            var kind = entry.Kind;
            button.Click += (_, _) => OnShapeClick(kind);
            _buttons.Add((button, kind));
            panel.Children.Add(button);
        }
        row.RightContent = panel;
        return row;
    }

    private void OnShapeClick(string kind)
    {
        if (_disposed) return;
        _host.ToggleShape(kind);
        // 宿主拒绝（当前不在本地绘制）时按钮不能停在用户点击后的勾选态。
        Refresh();
    }

    private void OnShapeChanged()
    {
        if (!_disposed) Refresh();
    }

    /// <summary>
    /// 原厂 <c>RoiSelectControl.xaml:23-83</c> 有 20 个形状按钮，本行只迁移了 Catalog 的 4 个。
    /// 声明里出现尚未迁移的形状时直接报错，不能静默少画按钮（其他形状开关见 6.11 台账）。
    /// </summary>
    internal static void ValidateDeclaredShapes(IReadOnlyList<string> declaredShapes)
    {
        ArgumentNullException.ThrowIfNull(declaredShapes);
        var unknown = declaredShapes
            .Where(item => !string.IsNullOrWhiteSpace(item) && Declaration(item).Length == 0)
            .ToArray();
        if (unknown.Length > 0)
            throw new NotSupportedException(
                $"原厂形状 {string.Join(",", unknown)} 的行按钮样式尚未迁移（RoiSelectControl.xaml:23-83），不能渲染不完整的形状行。");
    }

    /// <summary>声明名归一到 Catalog 的声明名；也接受绘制名，便于工具直接写 kind。</summary>
    private static string Declaration(string declared)
    {
        if (string.IsNullOrWhiteSpace(declared)) return "";
        var value = declared.Trim();
        return Catalog
            .Where(entry => string.Equals(entry.Declared, value, StringComparison.OrdinalIgnoreCase)
                || string.Equals(entry.Kind, value, StringComparison.OrdinalIgnoreCase))
            .Select(entry => entry.Declared)
            .FirstOrDefault() ?? "";
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _host.ShapeChanged -= OnShapeChanged;
        _buttons.Clear();
        Content = null;
    }
}
