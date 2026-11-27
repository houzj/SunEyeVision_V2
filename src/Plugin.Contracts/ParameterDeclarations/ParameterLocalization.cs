using System.Xml.Linq;

namespace SunEyeVision.Plugin.Contracts.ParameterDeclarations;

/// <summary>
/// 声明显示名的语言键解析：声明里的 <c>DisplayName</c> 可能是语言资源键
/// （与界面语言文件里的 <c>x:Key</c> 同名），也可能是英文原文。
/// 未命中时返回原键本身，绝不返回空串（报错优先，避免把"没翻译"伪装成"没有文案"）。
/// </summary>
public sealed class ParameterLocalization
{
    private static readonly XNamespace XamlNamespace = "http://schemas.microsoft.com/winfx/2006/xaml";

    private readonly IReadOnlyDictionary<string, string> _texts;

    private ParameterLocalization(IReadOnlyDictionary<string, string> texts) => _texts = texts;

    /// <summary>空解析器：所有键按原样返回。</summary>
    public static ParameterLocalization Empty { get; } =
        new(new Dictionary<string, string>(StringComparer.Ordinal));

    /// <summary>从语言资源文件加载。</summary>
    public static ParameterLocalization Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        using var stream = File.OpenRead(path);
        return Parse(stream, path);
    }

    /// <summary>从语言资源流加载（键 → 文本）。</summary>
    public static ParameterLocalization Parse(Stream stream, string? source = null)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var root = XDocument.Load(stream, LoadOptions.None).Root
            ?? throw new InvalidDataException($"语言资源缺少根元素：{source ?? "<stream>"}。");

        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var element in root.Descendants())
        {
            var key = (string?)element.Attribute(XamlNamespace + "Key");
            if (string.IsNullOrWhiteSpace(key)) continue;
            if (!texts.TryAdd(key, element.Value))
                throw new InvalidDataException($"语言资源键重复：{key}（{source ?? "<stream>"}）。");
        }
        return new ParameterLocalization(texts);
    }

    /// <summary>已加载的键数量。</summary>
    public int Count => _texts.Count;

    /// <summary>尝试按键取文本。</summary>
    public bool TryResolve(string? key, out string text)
    {
        if (!string.IsNullOrWhiteSpace(key) && _texts.TryGetValue(key, out var value))
        {
            text = value;
            return true;
        }
        text = string.Empty;
        return false;
    }

    /// <summary>解析显示名：命中返回译文；未命中返回原键；两者皆空时返回给定兜底文案。</summary>
    public string Resolve(string? key, string? fallback = null)
    {
        if (TryResolve(key, out var text)) return text;
        if (!string.IsNullOrWhiteSpace(key)) return key;
        return fallback ?? string.Empty;
    }
}
