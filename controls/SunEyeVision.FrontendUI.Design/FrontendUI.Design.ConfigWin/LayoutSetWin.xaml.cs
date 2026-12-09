using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Markup;
using SunEyeVision.Localization;
using SunEyeVision.PcUi.App.Common;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Tool;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.Design.ConfigWin;

public partial class LayoutSetWin : ConfirmBaseWindow, IComponentConnector
{
	private const double SideBarDefaultWidth = 99.0;

	private const double TitleBarDefaultHeight = 80.0;

	public LayoutSetWin(DesignSurface _mainDesignSurface)
	{
		InitializeComponent();
		InitData(_mainDesignSurface);
	}

	private void InitData(DesignSurface _mainDesignSurface)
	{
		top.Content = CreatData(string.Format("{0}{1}", AppLocalizationService.GetLang("Top_A"), AppLocalizationService.GetLang("FixBar")));
		bottom.Content = CreatData(string.Format("{0}{1}", AppLocalizationService.GetLang("Bottom_A"), AppLocalizationService.GetLang("FixBar")));
		left.Content = CreatData(string.Format("{0}{1}", AppLocalizationService.GetLang("Left_A"), AppLocalizationService.GetLang("FixBar")));
		right.Content = CreatData(string.Format("{0}{1}", AppLocalizationService.GetLang("Right_A"), AppLocalizationService.GetLang("FixBar")));
		FrontendWindowClone firstChild = FrontendWindowClone.GetFirstChild<FrontendWindowClone>(_mainDesignSurface.DesignContext.RootItem);
		(top.Content as LayoutSetData).IsChecked = firstChild.TitleBar is CustomTitleBar;
		DockControl firstChild2 = FrontendWindowClone.GetFirstChild<DockControl>(_mainDesignSurface.DesignContext.RootItem);
		(left.Content as LayoutSetData).IsChecked = firstChild2.LeftBar != null;
		(bottom.Content as LayoutSetData).IsChecked = firstChild2.BottomBar != null;
		(right.Content as LayoutSetData).IsChecked = firstChild2.RightBar != null;
		forTitle.ContentTemplate = TitleBarTemplateHelper.GetTemplate(0);
	}

	private LayoutSetData CreatData(string name)
	{
		return new LayoutSetData
		{
			Name = name
		};
	}

	internal bool GetDirectBarIsDisplay(Dock dock)
	{
		return dock switch
		{
			Dock.Top => (top.Content as LayoutSetData).IsChecked, 
			Dock.Left => (left.Content as LayoutSetData).IsChecked, 
			Dock.Bottom => (bottom.Content as LayoutSetData).IsChecked, 
			Dock.Right => (right.Content as LayoutSetData).IsChecked, 
			_ => throw new Exception(), 
		};
	}

	private void RemoveItem(DesignSurface _mainDesignSurface, object control)
	{
		object service = _mainDesignSurface.GetService(typeof(IComponentService));
		IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
		ModelTools.DeleteComponents((ICollection<DesignItem>)new List<DesignItem> { val.GetDesignItem(control) }, true);
	}

	internal void ChangView(DesignSurface _mainDesignSurface)
	{
		object service = _mainDesignSurface.GetService(typeof(IComponentService));
		IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
		ChangeGroup val2 = _mainDesignSurface.DesignContext.RootItem.OpenGroup("ChangView");
		FrontendWindowClone firstChild = FrontendWindowClone.GetFirstChild<FrontendWindowClone>(_mainDesignSurface.DesignContext.RootItem);
		if (GetDirectBarIsDisplay(Dock.Top))
		{
			if (!(firstChild.TitleBar is CustomTitleBar))
			{
				DesignItem designItem = val.GetDesignItem((object)firstChild);
				CustomTitleBar control = new CustomTitleBar();
				DesignItem val3 = TemplateHelperBase.AddItem(_mainDesignSurface, control);
				TitleBarTemplateHelper.ApplayDefault(forTitle, val3);
				val3.Properties["Height"].SetValue((object)80.0);
				designItem.Properties[FrontendWindowClone.TitleBarProperty].SetValue((object)val3);
				_mainDesignSurface.DesignContext.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { val3 });
			}
		}
		else if (firstChild.TitleBar is CustomTitleBar)
		{
			DesignItem designItem2 = val.GetDesignItem((object)firstChild);
			DesignItem val4 = TemplateHelperBase.AddItem(_mainDesignSurface, new TitleBar());
			designItem2.Properties[FrontendWindowClone.TitleBarProperty].SetValue((object)val4);
			_mainDesignSurface.DesignContext.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { val4 });
		}
		DockControl firstChild2 = FrontendWindowClone.GetFirstChild<DockControl>(_mainDesignSurface.DesignContext.RootItem);
		DesignItem designItem3 = val.GetDesignItem((object)firstChild2);
		if (GetDirectBarIsDisplay(Dock.Left))
		{
			if (firstChild2.LeftBar == null)
			{
				DesignItem val5 = TemplateHelperBase.AddItem(_mainDesignSurface, new SideBar());
				val5.Properties["Width"].SetValue((object)99.0);
				designItem3.Properties[DockControl.LeftBarProperty].SetValue((object)val5);
				_mainDesignSurface.DesignContext.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { val5 });
			}
		}
		else if (firstChild2.LeftBar != null)
		{
			RemoveItem(_mainDesignSurface, firstChild2.LeftBar);
		}
		if (GetDirectBarIsDisplay(Dock.Right))
		{
			if (firstChild2.RightBar == null)
			{
				DesignItem val6 = TemplateHelperBase.AddItem(_mainDesignSurface, new SideBar());
				val6.Properties["Width"].SetValue((object)99.0);
				designItem3.Properties[DockControl.RightBarProperty].SetValue((object)val6);
				_mainDesignSurface.DesignContext.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { val6 });
			}
		}
		else if (firstChild2.RightBar != null)
		{
			RemoveItem(_mainDesignSurface, firstChild2.RightBar);
		}
		if (GetDirectBarIsDisplay(Dock.Bottom))
		{
			if (firstChild2.BottomBar == null)
			{
				DesignItem val7 = TemplateHelperBase.AddItem(_mainDesignSurface, new StatusBar());
				val7.Properties["Width"].SetValue((object)double.NaN);
				designItem3.Properties[DockControl.BottomBarProperty].SetValue((object)val7);
				_mainDesignSurface.DesignContext.Services.Selection.SetSelectedComponents((ICollection<DesignItem>)new List<DesignItem> { val7 });
			}
		}
		else if (firstChild2.BottomBar != null)
		{
			RemoveItem(_mainDesignSurface, firstChild2.BottomBar);
		}
		val2.Commit();
	}
}
