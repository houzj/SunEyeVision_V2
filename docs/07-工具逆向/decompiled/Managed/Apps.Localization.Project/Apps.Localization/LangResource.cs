using System;
using System.Windows;

namespace Apps.Localization;

public class LangResource : DynamicResourceExtension
{
	public LangResource()
	{
	}

	public LangResource(object resourceKey)
		: base(resourceKey)
	{
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		return AppLocalizationService.GetLang(ResourceKey as string);
	}
}
