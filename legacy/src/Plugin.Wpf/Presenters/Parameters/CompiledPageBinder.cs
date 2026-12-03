using System.Globalization;
using SunEyeVision.Plugin.Contracts;
using SunEyeVision.Plugin.Contracts.ParameterDeclarations;

namespace SunEyeVision.Plugin.Wpf.Presenters.Parameters;

/// <summary>
/// 把编译后的参数页声明折成 <c>DeclaredFieldsView</c> 需要的三元组。
/// 复用编译产物里的 DeclaredDefaults，不另建默认值表；缺省值缺失时显式 Unset，不猜。
/// </summary>
public static class CompiledPageBinder
{
    public static IReadOnlyList<(Port Port, FieldPresentation Presentation, ParameterSetting Value)> Bind(CompiledParameterPage page)
    {
        ArgumentNullException.ThrowIfNull(page);
        var presentations = page.Presentation.Fields.ToDictionary(field => field.FieldId, StringComparer.Ordinal);
        var result = new List<(Port, FieldPresentation, ParameterSetting)>(page.Schema.Inputs.Count);
        foreach (var port in page.Schema.Inputs)
        {
            if (!presentations.TryGetValue(port.Id, out var presentation))
                throw new InvalidOperationException($"编译产物缺少字段呈现：{port.Id}");
            result.Add((port, presentation, Setting(port, page.DeclaredDefaults.GetValueOrDefault(port.Id))));
        }
        return result.AsReadOnly();
    }

    private static ParameterSetting Setting(Port port, string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return new UnsetSetting();
        if (port.Type == DataType.Boolean)
            return new ConstantSetting(bool.Parse(raw.Trim()));
        if (port.Type == DataType.Integer)
            return new ConstantSetting(Number(raw, integer: true));
        if (port.Type == DataType.Number)
            return new ConstantSetting(Number(raw, integer: false));
        return new ConstantSetting(raw);
    }

    private static object Number(string raw, bool integer)
    {
        var text = raw.Trim();
        if (integer)
            return text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? long.Parse(text[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture)
                : long.Parse(text, NumberStyles.Integer, CultureInfo.InvariantCulture);
        return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
    }
}
