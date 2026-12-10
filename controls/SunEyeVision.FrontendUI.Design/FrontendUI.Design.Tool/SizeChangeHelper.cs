using System.Windows;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Helper;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class SizeChangeHelper
{
	public static void SizeChanged(DependencyObject d, Size newSize)
	{
		if (!(d is FrameworkElement frameworkElement))
		{
			return;
		}
		IAutoStretchBehavior val;
		if ((val = (IAutoStretchBehavior)(object)((frameworkElement is IAutoStretchBehavior) ? frameworkElement : null)) != null)
		{
			if (!val.AutoStrechA)
			{
				frameworkElement.Width = newSize.Width;
				frameworkElement.Height = newSize.Height;
				if (!frameworkElement.IsInDesignMode())
				{
					return;
				}
				FrameworkElement obj = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
				if (obj != null)
				{
					XamlObject xamlObject = ((IXamlObjectOwner)obj).XamlObject;
					if (xamlObject != null)
					{
						xamlObject.XmlElement?.SetAttribute("Width", string.Empty, frameworkElement.Width.ToString());
					}
				}
				FrameworkElement obj2 = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
				if (obj2 != null)
				{
					XamlObject xamlObject2 = ((IXamlObjectOwner)obj2).XamlObject;
					if (xamlObject2 != null)
					{
						xamlObject2.XmlElement?.SetAttribute("Height", string.Empty, frameworkElement.Height.ToString());
					}
				}
			}
			else
			{
				if (frameworkElement is RootControl)
				{
					return;
				}
				frameworkElement.Width = double.NaN;
				frameworkElement.Height = double.NaN;
				if (!frameworkElement.IsInDesignMode())
				{
					return;
				}
				FrameworkElement obj3 = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
				if (obj3 != null)
				{
					XamlObject xamlObject3 = ((IXamlObjectOwner)obj3).XamlObject;
					if (xamlObject3 != null)
					{
						xamlObject3.XmlElement?.SetAttribute("Width", string.Empty, "NaN");
					}
				}
				FrameworkElement obj4 = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
				if (obj4 != null)
				{
					XamlObject xamlObject4 = ((IXamlObjectOwner)obj4).XamlObject;
					if (xamlObject4 != null)
					{
						xamlObject4.XmlElement?.SetAttribute("Height", string.Empty, "NaN");
					}
				}
			}
			return;
		}
		if (frameworkElement is IFitSize fitSize)
		{
			if (fitSize.FitSize)
			{
				return;
			}
			frameworkElement.Width = newSize.Width;
			frameworkElement.Height = newSize.Height;
			if (!frameworkElement.IsInDesignMode())
			{
				return;
			}
			FrameworkElement obj5 = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
			if (obj5 != null)
			{
				XamlObject xamlObject5 = ((IXamlObjectOwner)obj5).XamlObject;
				if (xamlObject5 != null)
				{
					xamlObject5.XmlElement?.SetAttribute("Width", string.Empty, frameworkElement.Width.ToString());
				}
			}
			FrameworkElement obj6 = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
			if (obj6 != null)
			{
				XamlObject xamlObject6 = ((IXamlObjectOwner)obj6).XamlObject;
				if (xamlObject6 != null)
				{
					xamlObject6.XmlElement?.SetAttribute("Height", string.Empty, frameworkElement.Height.ToString());
				}
			}
			return;
		}
		frameworkElement.Width = newSize.Width;
		frameworkElement.Height = newSize.Height;
		if (!frameworkElement.IsInDesignMode())
		{
			return;
		}
		FrameworkElement obj7 = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
		if (obj7 != null)
		{
			XamlObject xamlObject7 = ((IXamlObjectOwner)obj7).XamlObject;
			if (xamlObject7 != null)
			{
				xamlObject7.XmlElement?.SetAttribute("Width", string.Empty, frameworkElement.Width.ToString());
			}
		}
		FrameworkElement obj8 = ((frameworkElement is IXamlObjectOwner) ? frameworkElement : null);
		if (obj8 != null)
		{
			XamlObject xamlObject8 = ((IXamlObjectOwner)obj8).XamlObject;
			if (xamlObject8 != null)
			{
				xamlObject8.XmlElement?.SetAttribute("Height", string.Empty, frameworkElement.Height.ToString());
			}
		}
	}
}
