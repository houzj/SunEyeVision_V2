using System.Reflection;
using System.Windows;
using Apps.Localization;
using DesignerModifyDataSource;

namespace FrontendUI.Design.Tool;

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
