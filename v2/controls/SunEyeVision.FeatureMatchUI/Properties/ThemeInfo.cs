using System.Windows;

// 本程序集带 themes/generic.xaml：缺少 ThemeInfo 时 WPF 不加载该主题字典，
// DefaultStyleKey 指向本程序集的自定义控件（FeatureMatchConfigPanal 等）取不到隐式样式，表现为区域空白。
// 依据：原厂 VM.ModuleControl / IMVSHPFeatureMatchModuControl 同样声明；本项目其它带 generic.xaml 的程序集亦然。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
