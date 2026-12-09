using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Data;
using SunEyeVision.Localization;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class TemplateHelperBase : NotifyPropertyChangedBase
{
	public static void UpdateColsAndRowsOfCell(int cellCol, int cellRow, int nCols, int nRows, DesignItem designItem)
	{
		if (designItem != null)
		{
			DesignItemProperty val = designItem.Properties["RowDefinitions"];
			DesignItemProperty val2 = designItem.Properties["ColumnDefinitions"];
			if (nCols == 1)
			{
				nCols = 0;
			}
			if (nRows == 1)
			{
				nRows = 0;
			}
			for (int i = 0; i < nCols; i++)
			{
				DesignItem val3 = designItem.Services.Component.RegisterComponentForDesigner((object)new ColumnDefinition());
				((IList<DesignItem>)val2.CollectionElements).Insert(cellCol, val3);
				designItem.Services.ExtensionManager.ApplyDefaultInitializers(val3);
			}
			for (int j = 0; j < nRows; j++)
			{
				DesignItem val4 = designItem.Services.Component.RegisterComponentForDesigner((object)new RowDefinition());
				((IList<DesignItem>)val.CollectionElements).Insert(cellRow, val4);
				designItem.Services.ExtensionManager.ApplyDefaultInitializers(val4);
			}
		}
	}

	public static void UpdateColsAndRows(int nCols, int nRows, DesignItem designItem)
	{
		if (designItem != null)
		{
			DesignItemProperty val = designItem.Properties["RowDefinitions"];
			DesignItemProperty val2 = designItem.Properties["ColumnDefinitions"];
			((ICollection<DesignItem>)val.CollectionElements).Clear();
			((ICollection<DesignItem>)val2.CollectionElements).Clear();
			if (nCols == 1)
			{
				nCols = 0;
			}
			if (nRows == 1)
			{
				nRows = 0;
			}
			for (int i = 0; i < nCols; i++)
			{
				DesignItem val3 = designItem.Services.Component.RegisterComponentForDesigner((object)new ColumnDefinition());
				((ICollection<DesignItem>)val2.CollectionElements).Add(val3);
				designItem.Services.ExtensionManager.ApplyDefaultInitializers(val3);
			}
			for (int j = 0; j < nRows; j++)
			{
				DesignItem val4 = designItem.Services.Component.RegisterComponentForDesigner((object)new RowDefinition());
				((ICollection<DesignItem>)val.CollectionElements).Add(val4);
				designItem.Services.ExtensionManager.ApplyDefaultInitializers(val4);
			}
		}
	}

	public static DesignItem AddItem(DesignSurface _mainDesignSurface, object control)
	{
		object service = _mainDesignSurface.GetService(typeof(IComponentService));
		IComponentService componentService = (IComponentService)((service is IComponentService) ? service : null);
		return AddItem(componentService, control);
	}

	public static DesignItem AddItem(IComponentService componentService, object control)
	{
		DesignerProperties.SetIsInDesignMode(control as UIElement, value: true);
		DesignItem val = componentService.RegisterComponentForDesigner(control);
		val.Services.Component.SetDefaultPropertyValues(val);
		val.Services.ExtensionManager.ApplyDefaultInitializers(val);
		return val;
	}

	protected static void GetTemplate(Type type, ref DataTemplate defaultDataTemplate, IList TemplateList = null)
	{
		string name = type.Name;
		ResourceDictionary resourceDictionary = new ResourceDictionary
		{
			Source = new Uri($"/SunEyeVision.FrontendUI.Design;component/Tool/HelperResource/{name}.xaml", UriKind.Relative)
		};
		if (resourceDictionary.Contains(name))
		{
			defaultDataTemplate = resourceDictionary[name] as DataTemplate;
		}
		if (TemplateList != null)
		{
			for (int i = 0; resourceDictionary.Contains($"{name}_{i}"); i++)
			{
				TemplateList.Add(new SubRootTemplateItemData
				{
					index = i,
					GetNameFunc = GetName,
					Template = (resourceDictionary[$"{name}_{i}"] as DataTemplate)
				});
			}
		}
	}

	private static string GetName(int i)
	{
		return string.Format("{0}{1}", AppLocalizationService.GetLang("Lang_Template"), i + 1);
	}
}
