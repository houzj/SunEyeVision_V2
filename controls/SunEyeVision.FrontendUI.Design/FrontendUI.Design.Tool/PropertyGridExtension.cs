using System.Reflection;
using System.Windows;
using SunEyeVision.Localization;
using SunEyeVision.DesignerModifyDataSource;

namespace SunEyeVision.FrontendUI.Design.Tool;

public static class PropertyGridExtension
{
	public static string GetContorlType(this FrameworkElement fe)
	{
		if (fe.GetType().GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) is ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute)
		{
			return AppLocalizationService.GetLang(showInDesignerAsDataSourceAttribute.DisplayNameA);
		}
		return fe.GetType().Name;
	}
}
