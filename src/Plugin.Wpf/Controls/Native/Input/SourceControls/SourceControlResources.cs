using SunEyeVision.Plugin.Wpf.Native.Display.SourceControls;
using SunEyeVision.Plugin.Wpf.Native.Input.SourceControls;
using System;
using System.Runtime.CompilerServices;using System.Windows;using System.Windows.Threading;
namespace SunEyeVision.Plugin.Wpf.Native.Input.SourceControls;
public static class SourceControlResources{static readonly ConditionalWeakTable<Dispatcher,ResourceDictionary> dictionaries=new();public static ResourceDictionary Current=>dictionaries.GetValue(Dispatcher.CurrentDispatcher,_=>new(){Source=new Uri("/SunEyeVision.Plugin.Wpf;component/Themes/Native/Input/SourceControls/SourceControlStyles.xaml",UriKind.Relative)});}
