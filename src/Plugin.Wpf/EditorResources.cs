using System.Windows;
using System.Windows.Controls;
namespace SunEyeVision.Plugin.Wpf;
public static class EditorResources
{
 // 对齐 VM 原件：主题资源以“共享字典实例”形式提供给各控件（globalresources.xaml 用 x:Static 单例），
 // 而不是靠“外层已合并”的运行时标志。共享实例只解析一次，控件各自引用同一份，资源边界仍由每个控件自己声明。
 // 注意：必须按 UI 线程缓存——ResourceDictionary 及其中的 Style/Brush 是 DispatcherObject，
 // 带创建线程亲和；进程级单份会让第二个 UI 线程（设计器、测试 STA 线程）在应用样式时抛
 // “调用线程无法访问此对象，因为另一个线程拥有该对象”。
 [ThreadStatic] private static ResourceDictionary? _shared;
 /// <summary>当前 UI 线程共享的主题字典实例。控件应把它加入自身 Resources.MergedDictionaries，保证挂树前也能解析 StaticResource。</summary>
 public static ResourceDictionary Shared=>_shared??=new(){Source=new Uri("/SunEyeVision.Plugin.Wpf;component/Themes/Generic.xaml",UriKind.Relative)};
 public static Style ErrorStyle()
 {
  var style=new Style(typeof(TextBlock));
  var empty=new Trigger{Property=TextBlock.TextProperty,Value=""};
  empty.Setters.Add(new Setter(UIElement.VisibilityProperty,Visibility.Collapsed));style.Triggers.Add(empty);return style;
 }
}
