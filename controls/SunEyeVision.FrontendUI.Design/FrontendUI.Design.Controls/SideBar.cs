using System.Windows;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;
using ICSharpCode.WpfDesign;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class SideBar : SubRoot
{
	private bool? isInDesignMode;

	public SideBar()
	{
		Loaded += (object s, RoutedEventArgs e) =>
		{
			isInDesignMode = this.IsInDesignMode();
		};
	}

	protected override void CustomInitPropertyFilters()
	{
		ShowPropertyLstA.Add(new FilterProperty("Width", "MergeBoxWidth", "Lang_Appearance", new MinMaxValidationRule(0.0, double.MaxValue)));
		SizeChanged += SideBar_SizeChanged;
		NormalInitPropertyFilters();
	}

	private void SideBar_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.WidthChanged)
		{
			double width = e.PreviousSize.Width;
			FrontendWindowClone parent = this.GetParent<FrontendWindowClone>();
			if (parent != null)
			{
				DesignItem designItem = DesignItemA.Services.Component.GetDesignItem((object)parent);
				designItem.Properties["Width"].SetValue((object)(((FrameworkElement)(object)parent).Width + (Width - width)));
			}
		}
	}
}
