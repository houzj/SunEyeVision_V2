using System;
using System.Globalization;
using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Common.Localization;

/// <summary>插件窗口内的语言资源；不写入宿主全局资源或厂商语言配置。</summary>
public sealed class LocalizationResourceDictionary : ResourceDictionary
{
    public static LocalizationResourceDictionary Instance { get; } = new();

    public string CultureName { get; }

    private LocalizationResourceDictionary()
    {
        CultureName = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh" ? "zh-cn" : "en-us";
        Source = new Uri("/SunEyeVision.Plugin.Wpf;component/Themes/Native/Localization/" + CultureName + ".xaml", UriKind.Relative);
        // 原厂把结果显示模板（Display.xml 的 datarecord Content）与声明显示名都当语言键解析
        // （Feature.cs:131-135）；运行时与工具不引用 UI 程序集，语言资源在这里把解析器注入契约层。
        // 注入的是当前语言包的只读快照：工具声明可能在非 UI 线程编译，不能在别的线程再访问资源字典。
        var texts = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var key in Keys)
            if (key is string text && this[key] is string value)
                texts[text] = value;
        Func<string, string?> resolve = key => texts.TryGetValue(key, out var value) ? value : null;
        SunEyeVision.Plugin.Contracts.Results.ResultTextLocalization.Translator = resolve;
        SunEyeVision.Plugin.Contracts.ParameterDeclarations.ParameterLocalization.HostResolver = resolve;
    }
}
