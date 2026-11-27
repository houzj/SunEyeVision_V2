using SunEyeVision.Plugin.Wpf.Native.Common.Localization;

namespace SunEyeVision.Plugin.Wpf.Native.Input.Interaction.Controls;

/// <summary>
/// 下拉框里的多语言条目：<see cref="Key"/> 是稳定标识，<see cref="DisplayValue"/> 按当前语言解析。
/// 用于图表系列类型下拉（系列名即标识）。
/// </summary>
public class MultiLangItem
{
	private string key;

	private string displayValue;

	public string Key
	{
		get
		{
			return key;
		}
		set
		{
			key = value;
		}
	}

	public string DisplayValue
	{
		get
		{
			displayValue = AppLocalizationService.GetLang(key);
			if (string.IsNullOrWhiteSpace(displayValue))
			{
				return key;
			}
			return displayValue;
		}
	}

	public MultiLangItem(string key)
	{
		this.key = key;
	}

	public override string ToString()
	{
		return key;
	}
}
