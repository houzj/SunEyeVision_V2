using System.Windows;

// 原件 myLibs/Frontend.Controls.dll 在 Properties/AssemblyInfo.cs:16 声明了
// [assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]。
// 该特性是 WPF 加载本程序集 themes/generic.xaml 的唯一开关。缺失时本程序集控件（FWToggleButton 等，
// 其 DefaultStyleKey 指向自身，见 Frontend.Controls/FWToggleButton.cs:298）取不到隐式默认样式，
// 连带运行界面设计器属性面板的分组标题（Expander Header 用 FWToggleButton）与 BoolEditor 开关整体不可见。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
