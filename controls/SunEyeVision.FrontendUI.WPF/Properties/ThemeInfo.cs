using System.Windows;

// 原厂 FrontendUI.WPF 程序集带本特性（原件 Properties/AssemblyInfo.cs:16 声明 ThemeInfo；
// 本方机械迁移时未随行带入）。缺少它时本程序集 themes/generic.xaml 不会被 WPF 自动加载，
// 运行界面控件（Root/RootControl 及各 BaseControl 派生）会取不到隐式样式。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
