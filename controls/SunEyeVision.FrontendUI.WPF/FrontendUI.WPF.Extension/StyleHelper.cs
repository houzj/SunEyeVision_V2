using System;
using System.Windows;

namespace SunEyeVision.FrontendUI.WPF.Extension;

internal static class StyleHelper
{
	internal static void OverrideMetadata(this DependencyProperty styleProperty, Type controlType)
	{
		try
		{
			ResourceDictionary resourceDictionary = new ResourceDictionary
			{
				Source = new Uri($"/SunEyeVision.FrontendUI.WPF;component/Controls/Styles/{controlType.Name}.xaml", UriKind.Relative)
			};
			if (resourceDictionary.Contains(controlType.Name))
			{
				styleProperty.OverrideMetadata(controlType, new FrameworkPropertyMetadata(resourceDictionary[controlType.Name]));
			}
		}
		catch
		{
		}
	}
}
