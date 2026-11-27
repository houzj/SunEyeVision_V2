namespace SunEyeVision.Plugin.Contracts.ParameterDeclarations;

/// <summary>
/// 公共组展开：把 <see cref="GroupReferenceElement"/> 按组名替换为该组声明的元素清单。
/// 原厂的做法是把组克隆到宿主页（触发器因此可以跨组指向目标），这里保持同一语义：
/// 展开发生在编译前，下游看到的是一棵平铺的声明树。
/// </summary>
public static class ParameterGroupLibrary
{
    /// <summary>展开元素清单中的组引用；未定义或递归引用直接报错。</summary>
    public static IReadOnlyList<ParameterDeclarationElement> Expand(
        IEnumerable<ParameterDeclarationElement> elements,
        IReadOnlyDictionary<string, IReadOnlyList<ParameterDeclarationElement>> groups)
    {
        ArgumentNullException.ThrowIfNull(elements);
        ArgumentNullException.ThrowIfNull(groups);
        return Expand(elements, groups, new HashSet<string>(StringComparer.Ordinal));
    }

    /// <summary>展开整份声明里的所有页签与分类。</summary>
    public static ParameterDeclarationFile Expand(
        ParameterDeclarationFile file,
        IReadOnlyDictionary<string, IReadOnlyList<ParameterDeclarationElement>> groups)
    {
        ArgumentNullException.ThrowIfNull(file);
        var tabs = file.Tabs
            .Select(tab => new ParameterDeclarationTab(
                tab.Name,
                tab.Categories
                    .Select(category => category with { Elements = Expand(category.Elements, groups) })
                    .ToArray()))
            .ToArray();
        // 底部命令同样可以用 GroupLinkItem 引用公共命令组，按同一规则展开。
        var bottom = new ParameterExecutionBottom(
            Expand(file.Bottom.LeftButtons, groups),
            Expand(file.Bottom.Commands, groups));
        return file with { Tabs = tabs, Bottom = bottom };
    }

    /// <summary>按声明顺序摊平分类边界，得到叶子元素序列（组内 Category 只作分节标题）。</summary>
    public static IEnumerable<ParameterDeclarationElement> Flatten(IEnumerable<ParameterDeclarationElement> elements)
    {
        ArgumentNullException.ThrowIfNull(elements);
        foreach (var element in elements)
        {
            if (element is CategoryDeclarationElement category)
            {
                foreach (var child in Flatten(category.Elements)) yield return child;
                continue;
            }
            yield return element;
        }
    }

    private static IReadOnlyList<ParameterDeclarationElement> Expand(
        IEnumerable<ParameterDeclarationElement> elements,
        IReadOnlyDictionary<string, IReadOnlyList<ParameterDeclarationElement>> groups,
        HashSet<string> visiting)
    {
        var result = new List<ParameterDeclarationElement>();
        foreach (var element in elements)
        {
            switch (element)
            {
                case GroupReferenceElement link:
                    if (!groups.TryGetValue(link.GroupName, out var group))
                        throw new InvalidDataException($"公共组 {link.GroupName} 未定义。");
                    if (!visiting.Add(link.GroupName))
                        throw new InvalidDataException($"公共组存在递归引用：{link.GroupName}。");
                    try
                    {
                        result.AddRange(Expand(group, groups, visiting));
                    }
                    finally
                    {
                        visiting.Remove(link.GroupName);
                    }
                    break;

                case RangeDeclarationElement range:
                    result.Add(range with { Bounds = Expand(range.Bounds, groups, visiting) });
                    break;

                default:
                    result.Add(element);
                    break;
            }
        }
        return result.AsReadOnly();
    }
}
