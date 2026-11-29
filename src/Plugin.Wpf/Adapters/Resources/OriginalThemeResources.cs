using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Adapters.Resources;

/// <summary>
/// 原件颜色键按 <b>UI 线程</b>只解析一份。控件通过资源查找继承同一份字典，不再每个控件各自实例化 BAML——
/// 这是参数页首帧的主要成本来源（控件多时成本线性叠加）。
/// <para>
/// 不能做成进程级单例：<see cref="ResourceDictionary"/> 及其中的 Style/Brush 都是 DispatcherObject，
/// 带创建线程亲和。主窗、设计器、各测试 STA 线程若共用一份，第二个线程应用样式时会抛
/// "调用线程无法访问此对象，因为另一个线程拥有该对象"。因此缓存按线程隔离。
/// </para>
/// </summary>
public static class OriginalThemeResources
{
    private const string Root = "/SunEyeVision.Plugin.Wpf;component/";

    [ThreadStatic] private static ResourceDictionary? _shared;
    [ThreadStatic] private static Dictionary<string, ResourceDictionary>? _nativeInputs;

    /// <summary>原件颜色键，当前 UI 线程内唯一实例。</summary>
    public static ResourceDictionary Shared =>
        _shared ??= new ResourceDictionary { Source = new Uri(Root + "Themes/Native/OriginalTheme.xaml", UriKind.Relative) };

    /// <summary>按相对路径取原生输入控件字典，同一线程内同名只解析一次。</summary>
    public static ResourceDictionary NativeInput(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var cache = _nativeInputs ??= new Dictionary<string, ResourceDictionary>(StringComparer.Ordinal);
        if (!cache.TryGetValue(name, out var dictionary))
        {
            dictionary = new ResourceDictionary { Source = new Uri(Root + name, UriKind.Relative) };
            cache.Add(name, dictionary);
        }
        return dictionary;
    }
}
