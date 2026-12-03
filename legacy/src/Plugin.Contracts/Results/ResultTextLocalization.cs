namespace SunEyeVision.Plugin.Contracts.Results;

/// <summary>
/// 结果记录模板的语言解析入口。原厂把 datarecord 的 <c>Content</c> 当语言键，在显示对象里用
/// <c>AppLocalizationService.GetLang(Value)</c> 解析（decompiled/XmlParser/.../Feature.cs:131-135）。
/// 运行时不引用 UI 程序集，因此由宿主语言资源在初始化时注入解析器；
/// 未注入时按声明原文输出，与原厂 <c>GetLang</c> 未命中时返回原键一致。
/// </summary>
public static class ResultTextLocalization
{
    private static Func<string, string?>? _translator;

    /// <summary>宿主注入的模板解析器（键 → 文本）；返回 null 表示没有该键。</summary>
    public static Func<string, string?>? Translator
    {
        get => _translator;
        set => _translator = value;
    }

    /// <summary>解析结果记录模板；没有注入解析器时返回原模板。</summary>
    public static string Resolve(string template)
    {
        ArgumentNullException.ThrowIfNull(template);
        return _translator?.Invoke(template) is { Length: > 0 } text ? text : template;
    }
}
