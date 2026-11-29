using System;
using System.Collections.Generic;
using System.Linq;

namespace SunEyeVision.Plugin.Contracts;

/// <summary>
/// 节点字段身份的唯一空间。执行契约（原厂 Algorithm.xml 的端口）与设置契约（AlgorithmTab.xml 的参数页）
/// 是同一批字段的两份声明，同一身份出现两次就是同一个字段；显示字段的默认值按身份并入参数默认值，
/// 因此显示契约必须独占身份。合并时按声明顺序去重，同名声明类型/存储不一致直接报错。
/// </summary>
public static class ToolFieldSpace
{
    /// <summary>执行 + 设置 + 显示三份声明的字段身份并集（显示字段不得与其他两份重名）。</summary>
    public static IReadOnlyList<Port> Combine(ToolSchema execution, ToolSchema settings, ToolSchema display)
    {
        ArgumentNullException.ThrowIfNull(execution);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(display);
        var displayIds = display.Inputs.Select(port => port.Id).ToHashSet(StringComparer.Ordinal);
        var conflicting = execution.Inputs.Concat(settings.Inputs).Select(port => port.Id)
            .Where(displayIds.Contains).Distinct(StringComparer.Ordinal).ToArray();
        if (conflicting.Length != 0)
            throw new ArgumentException("显示字段不得与执行或参数身份重复：" + string.Join(",", conflicting));
        return Merge(execution.Inputs, settings.Inputs, display.Inputs);
    }

    /// <summary>只要执行与设置两份声明时的字段身份并集。</summary>
    public static IReadOnlyList<Port> Combine(ToolSchema execution, ToolSchema settings)
    {
        ArgumentNullException.ThrowIfNull(execution);
        ArgumentNullException.ThrowIfNull(settings);
        return Merge(execution.Inputs, settings.Inputs);
    }

    private static IReadOnlyList<Port> Merge(params IEnumerable<Port>[] groups)
    {
        var declared = new Dictionary<string, Port>(StringComparer.Ordinal);
        var merged = new List<Port>();
        foreach (var port in groups.SelectMany(group => group))
        {
            if (declared.TryGetValue(port.Id, out var first))
            {
                if (first.Type != port.Type || first.Storage != port.Storage)
                    throw new ArgumentException(
                        $"字段 {port.Id} 在多份契约里的类型或存储精度不一致：{first.Type.Fingerprint} / {port.Type.Fingerprint}。");
                continue;
            }
            declared.Add(port.Id, port);
            merged.Add(port);
        }
        return merged;
    }
}
