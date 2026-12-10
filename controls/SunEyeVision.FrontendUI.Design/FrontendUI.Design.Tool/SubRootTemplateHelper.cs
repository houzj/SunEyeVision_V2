using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.Extensions;

namespace SunEyeVision.FrontendUI.Design.Tool;

public class SubRootTemplateHelper : TemplateHelperBase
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

	static SubRootTemplateHelper()
	{
		TemplateList__BackingField = new List<SubRootTemplateItemData>();
		TemplateHelperBase.GetTemplate(typeof(SubRootTemplateHelper), ref DefaultDataTemplate, TemplateList);
	}

	internal static void ApplayTemplate(SubRoot root, DependencyObject content)
	{
		Grid child = SunEyeVision.UIHelper.Extern.UIHelper.GetChild<Grid>(content);
		if (child != null)
		{
			BeforeApplayTemplate(root, child);
		}
	}

	public static void BeforeApplayTemplate(Root root, Grid grid)
	{
		ChangeGroup val = root.DesignItemA.OpenGroup("Split Grid");
		try
		{
			RootGridSelectedExtension rootGridSelectedExtension = root.DesignItemA.Extensions.OfType<RootGridSelectedExtension>().FirstOrDefault();
			if (rootGridSelectedExtension != null)
			{
				if (!rootGridSelectedExtension.ApplyTemplate(grid.RowDefinitions.Count, grid.ColumnDefinitions.Count))
				{
					val.Abort();
					return;
				}
				foreach (UIElement item in grid.Children.OfType<UIElement>())
				{
					int rowSpan = Grid.GetRowSpan(item);
					int columnSpan = Grid.GetColumnSpan(item);
					if (rowSpan > 1 || columnSpan > 1)
					{
						int row = Grid.GetRow(item);
						int column = Grid.GetColumn(item);
						Rect rect = new Rect(column, row, columnSpan, rowSpan);
						rootGridSelectedExtension.CombinationCells(rect, grid.ColumnDefinitions.Count, grid.RowDefinitions.Count);
					}
				}
				rootGridSelectedExtension.ClearSurplusLine();
			}
			val.Commit();
		}
		catch
		{
			val.Abort();
		}
	}

	internal static void ApplayTemplate(SubRoot root, int nRowCount, int nColumCount)
	{
		root.DesignItemA.Extensions.OfType<RootGridSelectedExtension>().FirstOrDefault()?.ApplyTemplate(nRowCount, nColumCount);
	}
}
