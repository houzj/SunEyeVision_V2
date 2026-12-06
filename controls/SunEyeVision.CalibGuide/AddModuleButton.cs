using SunEyeVision.Localization;

namespace SunEyeVision.CalibGuide;

public class AddModuleButton
{
	public string ItemName;

	public string ItemNameA => AppLocalizationService.GetLang(ItemName);

	public string NameA => ItemName;
}
