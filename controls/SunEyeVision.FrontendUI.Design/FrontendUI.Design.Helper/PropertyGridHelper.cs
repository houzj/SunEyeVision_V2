using System.Windows;
using SunEyeVision.PropertyGrid.Controls;
using ICSharpCode.WpfDesign;

namespace SunEyeVision.FrontendUI.Design.Helper;

internal static class PropertyGridHelper
{
	public static void HidePropertyGridProperty(this FrameworkElement fe, string strProperty)
	{
		DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
		if (val != null)
		{
			ServiceContainer services = val.Services;
			if (((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null) is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid)
			{
				propertyGrid.HideProperty(strProperty);
			}
		}
	}

	public static void ShowPropertyGridProperty(this FrameworkElement fe, string strProperty)
	{
		DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			ServiceContainer services = val.Services;
			obj = ((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null);
		}
		if (obj is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid)
		{
			propertyGrid.ShowProperty(strProperty);
		}
	}

	public static void EnalbePropertyGridProperty(this FrameworkElement fe, string strProperty)
	{
		DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			ServiceContainer services = val.Services;
			obj = ((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null);
		}
		if (obj is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid)
		{
			propertyGrid.SetPropertyEnable(strProperty, bIsEnable: true);
		}
	}

	public static void DisablePropertyGridProperty(this FrameworkElement fe, string strProperty)
	{
		DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			ServiceContainer services = val.Services;
			obj = ((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null);
		}
		if (obj is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid)
		{
			propertyGrid.SetPropertyEnable(strProperty, bIsEnable: false);
		}
	}

	public static void SetPropertyGridSelectObj(this FrameworkElement fe, object objSource)
	{
		DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			ServiceContainer services = val.Services;
			obj = ((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null);
		}
		if (obj is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid)
		{
			propertyGrid.SelectedObject = objSource;
		}
	}

	public static object GetPropertyGridSelectedObj(this FrameworkElement fe)
	{
		DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
		object obj;
		if (val == null)
		{
			obj = null;
		}
		else
		{
			ServiceContainer services = val.Services;
			obj = ((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null);
		}
		return (obj is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid) ? propertyGrid.SelectedObject : null;
	}
}
