using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Shell;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Extensions;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.UIVersionControlManager;

namespace SunEyeVision.FrontendUI.Design;

[ContentProperty("Children")]
public class CustomTitleBar : TitleBar, ITemplateSelectable, IXamlObjectOwner
{
	public static readonly DependencyProperty TitleBarTemplateTypeProperty;

	[CustomEditor(typeof(TitleBarTemplateEditor))]
	[ShowInPropertyGrid("分割模板", "Split_Temp", false, false, "Layout", 99, 99, true)]
	public string TitleBarTemplateType
	{
		get
		{
			return (string)GetValue(TitleBarTemplateTypeProperty);
		}
		set
		{
			SetValue(TitleBarTemplateTypeProperty, value);
		}
	}

	XamlObject IXamlObjectOwner.XamlObject { get; set; }

	public DesignItem DesignItemA
	{
		get
		{
			if (((IXamlObjectOwner)this).XamlObject != null)
			{
				XamlDocument ownerDocument = ((IXamlObjectOwner)this).XamlObject.OwnerDocument;
				object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
				IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
				return val.GetDesignItem((object)this);
			}
			return null;
		}
	}

	public Root InnerRoot { get; } = new Root();

	public RowDefinitionCollection RowDefinitions => InnerRoot.RowDefinitions;

	public ColumnDefinitionCollection ColumnDefinitions => InnerRoot.ColumnDefinitions;

	public UIElementCollection Children => InnerRoot.Children;

	static CustomTitleBar()
	{
		TitleBarTemplateTypeProperty = DependencyProperty.Register("TitleBarTemplateType", typeof(string), typeof(CustomTitleBar), new PropertyMetadata((object)null));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(CustomTitleBar));
	}

	public CustomTitleBar()
	{
		SetValue(WindowChrome.IsHitTestVisibleInChromeProperty, true);
		SetValue(ICSharpCode.WpfDesign.Extensions.Extension.DisabledExtensionsProperty, string.Format("{0};{1}", "ResizeThumbExtension", "TopLeftContainerDragHandle"));
	}

	private void CustomInitPropertyFilters()
	{
		if (UIVersionControlManagerCS.IsDongleLowerThanConfig(UIVersionControlManagerCS.ProLevel))
		{
			HidePropertyLstA.Add(new FilterProperty("TitleBarTemplateType", "", ""));
		}
		ShowPropertyLstA.Add(new FilterProperty("Height", "MergeBoxHeight", "Layout", new MinMaxValidationRule(0.0, double.MaxValue)));
		HidePropertyLstA.Add(new FilterProperty("TitleName", "", ""));
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == DesignerProperties.IsInDesignModeProperty && (bool)e.NewValue)
		{
			CustomInitPropertyFilters();
			HidePropertyLstA.Add(new FilterProperty("TitleBackground", "", ""));
		}
	}
}
