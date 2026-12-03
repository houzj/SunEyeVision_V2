using System.Windows;

// 原厂每个带 themes/generic.xaml 的 WPF 程序集都声明本特性，
// 例如 VM.Controls.Full/Properties/AssemblyInfo.cs:16、
// BaseControls/Properties/AssemblyInfo.cs:19、SunEyeVision.PcUi.Full/Properties/AssemblyInfo.cs:19。
// 缺少它时 DefaultStyleKey 指向本程序集的自定义控件（BaseWindow 等）取不到隐式样式，
// 表现为窗口没有模板、内容区全黑。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
