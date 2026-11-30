using System;
using System.Collections.Generic;
using System.Windows;
using SunEyeVision.Plugin.Wpf.Native.Dependencies.PresentationControls.RenderInterface;

namespace SunEyeVision.Plugin.Wpf.Regions;

/// <summary>
/// ROI 形状的单一真源：哪种 kind 有几何定义、有常驻投影、有可绘制控件、以及对应的归一化接口。
/// 原厂这一层由 <c>ROISelecter.GetRoiModelType</c>（<c>ROISelecter.cs:1863-1872</c>）与
/// 渲染接口的 <c>[ROIDisplayForInterfaceType]</c> 注册共同决定；本仓这四处曾各写一份白名单，
/// 导致"能选中但不能画/不能提交"。凡新增形状只改这里。
/// </summary>
public static class RoiShapeCatalog
{
    /// <summary>归一化接口类型 → 形状 kind。ImageViewBox 按接口找绘制控件（ROITempConverter.cs:35-85）。</summary>
    private static readonly (string Kind, Type Model)[] Map =
    {
        ("rectangle", typeof(NormalizedRectROIModel)),
        ("annulus", typeof(NormalizedCircleROIModel)),
        ("sector", typeof(NormalizedSectorROIModel)),
        ("over-sector", typeof(NormalizedOverSectorROIModel)),
        ("polygon", typeof(NormalizedPolygonROIModel)),
        ("circle", typeof(NormalizedCircleMesROIModel)),
        ("line", typeof(NormalizedLineROIModel)),
        ("point", typeof(NormalizedPointROIModel)),
        ("line-caliper", typeof(NormalizedLineCaliperROIModel)),
        ("circle-caliper", typeof(NormalizedCircleCaliperROIModel)),
        ("sector-caliper", typeof(NormalizedSectorCaliperROIModel)),
        ("polygon-caliper", typeof(NormalizedPolygonCaliperROIModel)),
        ("uro-box", typeof(NormalizedUroRectROIModel)),
        ("line-box", typeof(NormalizedLineRectROIModel)),
        ("seq-box", typeof(NormalizedSeqRectROIModel))
    };

    private static readonly Dictionary<string, Type> Models = BuildInterfaces();
    private static readonly HashSet<string> DrawableSet = BuildDrawable();

    private static Dictionary<string, Type> BuildInterfaces()
    {
        var map = new Dictionary<string, Type>(StringComparer.Ordinal);
        foreach (var (kind, model) in Map) map[kind] = model;
        return map;
    }

    private static HashSet<string> BuildDrawable()
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (kind, _) in Map) set.Add(kind);
        return set;
    }

    /// <summary>可绘制、可投影、可回写的形状（14 种：几何与投影的交集，不含原厂 arc）。</summary>
    public static IReadOnlyCollection<string> DrawableKinds => DrawableSet;

    /// <summary>该 kind 是否有对应的绘制控件与常驻投影。</summary>
    public static bool IsDrawable(string? kind) => kind is not null && DrawableSet.Contains(kind);

    /// <summary>取归一化接口类型；没有绘制控件的形状返回 null（调用方据此显式报错）。</summary>
    public static Type? ModelType(string? kind)
        => kind is not null && Models.TryGetValue(kind, out var type) ? type : null;
}
