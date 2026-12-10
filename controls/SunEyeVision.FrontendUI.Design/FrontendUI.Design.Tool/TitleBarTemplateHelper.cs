using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using SunEyeVision.Controls;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class TitleBarTemplateHelper : TemplateHelperBase
{
	public static DataTemplate DefaultDataTemplate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static IList TemplateList__BackingField;

	public static IList TemplateList
	{
		[CompilerGenerated]
		get
		{
			return TemplateList__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			TemplateList__BackingField = value;
		}
	}

	static TitleBarTemplateHelper()
	{
		TemplateList__BackingField = new List<SubRootTemplateItemData>();
		TemplateHelperBase.GetTemplate(typeof(TitleBarTemplateHelper), ref DefaultDataTemplate, TemplateList);
	}

	public static DataTemplate GetTemplate(int index)
	{
		return (TemplateList[index] as SubRootTemplateItemData).Template;
	}

	internal static void ApplayDefault(ContentPresenter forTitle, DesignItem customTitleBarItem)
	{
		if ((customTitleBarItem.View as CustomTitleBar).Children.OfType<SubRoot>().Count((SubRoot p) => p.Children.OfType<object>().Count((object pt) => !(pt is SubBorder) && !(pt is TitleBarHandle)) > 0) > 0 && SevMessageBox.Show(AppLocalizationService.GetLang("ClearOnLayout"), MessageButtons.OkOrCancel, MessageIcons.Warning) != DialogResult.Ok)
		{
			return;
		}
		((ICollection<DesignItem>)customTitleBarItem.ContentProperty.CollectionElements).Clear();
		IComponentService component = customTitleBarItem.Context.Services.Component;
		Grid child = SunEyeVision.UIHelper.Extern.UIHelper.GetChild<Grid>(forTitle);
		DesignItem val = TemplateHelperBase.AddItem(component, new SubRoot());
		TemplateHelperBase.UpdateColsAndRows(child.ColumnDefinitions.Count, child.RowDefinitions.Count, val);
		((ICollection<DesignItem>)customTitleBarItem.ContentProperty.CollectionElements).Add(val);
		val.Properties["Background"].SetValue((object)new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1e1e1e")));
		foreach (object child2 in child.Children)
		{
			if (child2 is Border border)
			{
				DesignItem val2 = null;
				if (border.Tag != null)
				{
					val2 = TemplateHelperBase.AddItem(component, new TitleBarHandleForRoot());
					val2.Properties["TitleBackground"].SetValue((object)Brushes.Transparent);
				}
				else
				{
					val2 = TemplateHelperBase.AddItem(component, new SubBorder());
				}
				SetPropertyBehavior setPropertyBehavior = new SetPropertyBehavior(val2);
				((ICollection<DesignItem>)val.ContentProperty.CollectionElements).Add(val2);
				int row = Grid.GetRow(border);
				int column = Grid.GetColumn(border);
				int rowSpan = Grid.GetRowSpan(border);
				int columnSpan = Grid.GetColumnSpan(border);
				if (border.Tag != null)
				{
					((IList<DesignItem>)val.Properties["RowDefinitions"].CollectionElements)[row].Properties["Height"].SetValue((object)GridLength.Auto);
					((IList<DesignItem>)val.Properties["ColumnDefinitions"].CollectionElements)[column].Properties["Width"].SetValue((object)GridLength.Auto);
				}
				setPropertyBehavior.MoveToGridPos(column, row, columnSpan, rowSpan);
				setPropertyBehavior.SetMargin(border.Margin);
			}
		}
	}

	internal static void ApplayTemplate(CustomTitleBar titleBar, ContentPresenter content)
	{
		DesignItem designItemA;
		if ((designItemA = titleBar.DesignItemA) != null)
		{
			ChangeGroup val = designItemA.OpenGroup("ApplayTemplate");
			if (val != null)
			{
				ApplayDefault(content, designItemA);
				val.Commit();
			}
		}
	}
}
