using System.Windows;

// 原厂 FrontendUI.Design 程序集在 AssemblyInfo 里声明了 ThemeInfo
// （见 docs/07-工具逆向/decompiled/FrontendUIDesign/Properties/AssemblyInfo.cs:18）。
// 机械改名迁入时该特性未随行带入：缺失 ThemeInfo 时 WPF 不会加载本程序集 themes/generic.xaml，
// 本程序集控件（DockControl / FrontendTabControl / FrontendTabItem / TitleBar / SubRoot 等）取不到隐式样式，
// 表现为运行界面设计器画布里的窗口内容整体空白。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
