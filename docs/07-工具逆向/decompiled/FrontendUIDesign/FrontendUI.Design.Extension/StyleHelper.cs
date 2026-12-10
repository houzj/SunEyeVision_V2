using System;
using System.Windows;

namespace FrontendUI.Design.Extension;

internal static class StyleHelper
{
	internal static void OverrideMetadata(this DependencyProperty styleProperty, Type controlType)
	{
		try
		{
			ResourceDictionary resourceDictionary = new ResourceDictionary
			{
				Source = new Uri($"/FrontendUI.Design;component/Controls/Themes/{controlType.Name}.xaml", UriKind.Relative)
			};
			if (resourceDictionary.Contains(controlType.Name))
			{
				styleProperty.OverrideMetadata(controlType, new FrameworkPropertyMetadata(resourceDictionary[controlType.Name]));
			}
		}
		catch (Exception)
		{
		}
	}
}
