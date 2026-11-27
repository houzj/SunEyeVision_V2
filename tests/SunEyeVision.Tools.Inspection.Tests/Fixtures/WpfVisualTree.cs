using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SunEyeVision.Tools.Inspection.Tests.Fixtures;

/// <summary>
/// 参数页 UI 结构断言的视觉树辅助。
///
/// 存在理由：此前的呈现测试只断言「构造不抛异常」，因此漏掉了整组控件缺失
/// （ROI区域 消失）、输入行渲染成只读文本框、单选组退化成下拉、分组标题重复等
/// 结构性问题——这些场景下旧断言全部为绿。结构断言必须遍历真实视觉树。
/// </summary>
internal static class WpfVisualTree
{
    /// <summary>
    /// 测试宿主不在窗口里：必须显式 measure/arrange，否则模板未展开、视觉树为空，
    /// <see cref="VisualTreeHelper.GetChildrenCount"/> 恒为 0。
    /// </summary>
    internal static void Realize(FrameworkElement view, double width = 1200, double height = 900)
    {
        ArgumentNullException.ThrowIfNull(view);
        view.Measure(new Size(width, height));
        view.Arrange(new Rect(0, 0, width, height));
        view.UpdateLayout();
    }

    internal static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        ArgumentNullException.ThrowIfNull(root);
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            yield return child;
            foreach (var descendant in Descendants(child)) yield return descendant;
        }
    }

    internal static IEnumerable<string> Texts(DependencyObject root)
        => Descendants(root).OfType<TextBlock>().Select(block => block.Text ?? string.Empty);

    internal static TabControl Tabs(DependencyObject root)
        => Descendants(root).OfType<TabControl>().FirstOrDefault()
           ?? throw new InvalidOperationException("参数页没有 TabControl：视觉树未展开或页签未构建。");

    /// <summary>页签标题序列（原厂 AlgorithmTab.xml 的 Tab 顺序）。</summary>
    internal static string?[] TabHeaders(TabControl tabs)
        => tabs.Items.Cast<TabItem>().Select(item => item.Header?.ToString()).ToArray();

    /// <summary>
    /// 断言某个分组标题只出现一次。原厂 Category 是单一分组；若组装层每次
    /// 找不到分组元数据就新建组（DeclaredFieldsView.AddToGroupCore），标题会重复。
    /// </summary>
    internal static int CountText(DependencyObject root, string text)
        => Texts(root).Count(value => string.Equals(value, text, StringComparison.Ordinal));
}
