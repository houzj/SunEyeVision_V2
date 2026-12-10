using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Localization;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class FrontendTabItem : TabItem, IShowPropertyFilter, IXamlObjectOwner
{
	private DesignItem _designItem;

	public XamlObject XamlObject { get; set; }

	public DesignItem DesignItemA
	{
		get
		{
			if (XamlObject != null)
			{
				XamlDocument ownerDocument = XamlObject.OwnerDocument;
				object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
				IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
				return val.GetDesignItem((object)this);
			}
			return null;
		}
	}

	[ShowInPropertyGrid("RunParam_Content", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string OverRideHeader
	{
		get
		{
			return Header?.ToString();
		}
		set
		{
			if (Header?.ToString() != value)
			{
				Header = value;
			}
		}
	}

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	static FrontendTabItem()
	{
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(FrontendTabItem));
	}

	public FrontendTabItem()
	{
		Loaded += FrontendTabItem_Loaded;
	}

	private void FrontendTabItem_Loaded(object sender, RoutedEventArgs e)
	{
		if (Header == null && this.IsInDesignMode())
		{
			DesignItemA.Properties.GetProperty(HeaderedContentControl.HeaderProperty).SetValue((object)AppLocalizationService.GetLang("图像"));
		}
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == DesignerProperties.IsInDesignModeProperty && (bool)e.NewValue)
		{
			SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, string.Format("{0};{1}", "ResizeThumbExtension", "TopLeftContainerDragHandle"));
		}
		if (this.IsInDesignMode() && e.Property == TabItem.IsSelectedProperty && (bool)e.NewValue)
		{
			DesignItem designItemA = DesignItemA;
			if (designItemA != null)
			{
				designItemA.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { DesignItemA });
			}
		}
	}
}
