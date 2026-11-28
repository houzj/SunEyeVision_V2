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
        // 原厂把结果显示模板（Display.xml 的 datarecord Content）当语言键解析（Feature.cs:131-135）；
        // 运行时无法引用 UI 程序集，语言资源在这里把解析器注入契约层。
        SunEyeVision.Plugin.Contracts.Results.ResultTextLocalization.Translator = AppLocalizationService.GetLang;
    }
}
