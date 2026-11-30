using System.Windows;

// 本程序集把控件主题放在 themes/generic.xaml。WPF 只有在程序集声明主题字典位于自身时
// 才会去加载 Generic.xaml；缺这条特性时，BaseWindow / HikMessageBox 等自定义控件的
// 隐式样式与模板都不会被应用（窗口退化成系统标题栏、内容区空白）。
[assembly: ThemeInfo(ResourceDictionaryLocation.None, ResourceDictionaryLocation.SourceAssembly)]
