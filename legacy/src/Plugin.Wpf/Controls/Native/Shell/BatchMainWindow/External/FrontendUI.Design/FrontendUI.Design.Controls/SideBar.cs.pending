using System.Windows;
using Apps.UIHelper.Extern;
using HandyControl.Interface;
using HandyControl.Tools.ValidateRule;
using ICSharpCode.WpfDesign;

namespace FrontendUI.Design.Controls;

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
