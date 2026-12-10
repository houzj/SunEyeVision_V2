using System.Windows;

// 原件 myLibs/PropertyGrid.dll 在 Properties/AssemblyInfo.cs:15 声明了
// [assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]。
// 该特性是 WPF 加载本程序集 themes/generic.xaml 的唯一开关：缺失时控件（PropertyGrid 等）
// 取不到隐式默认样式，PropertyGrid 模板（themes/propertygrid.xaml:143-178，内含 PART_ItemsControl）
// 不会实例化，表现为运行界面设计器右侧「基础设置 / 布局分割样式」属性页整页空白。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
