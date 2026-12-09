using System.Windows;

// 原厂 ICSharpCode.WpfDesign.Designer 程序集带本特性（实测：3rdLib\ICSharpCode\ICSharpCode.WpfDesign.Designer.dll
// 元数据含 ThemeInfoAttribute；本方机械迁移时未随行带入）。
// 缺少它时 WPF 不加载本程序集 themes/generic.xaml，DesignSurface 的隐式样式取不到 →
// Template 为 null → OnApplyTemplate 不执行 → PART_DesignContent 未挂载 → 设计根视图
// 永远 IsLoaded=false、ActualSize=0x0（画布空白、无法放置组件）。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
