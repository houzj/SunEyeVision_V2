using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using SunEyeVision.Localization;
using SunEyeVision.PcUi.App.Common;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Convert;
using SunEyeVision.FrontendUI.Design.Model;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.FrontendUI.Design.View;
using SunEyeVision.PropertyGrid.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.Design.Editors;

public class GridSplitEditor : PropertyEditorBase
{
	private SubRoot subRoot = null;

	private static FrameTypeTextConverter frameTypeTextConverter = new FrameTypeTextConverter();

	public override void CreateBinding(PropertyItem propertyItem, DependencyObject element)
	{
	}

	public override FrameworkElement CreateElement(PropertyItem propertyItem)
	{
		FramePannel framePannel = new FramePannel();
		FrameTypeHelper source = new FrameTypeHelper();
		framePannel.SetBinding(FrameworkElement.DataContextProperty, new Binding("FrameTypeListA")
		{
			Source = source
		});
		framePannel.SetBinding(FramePannel.CurFrameTypeAProperty, new Binding("CurFrameTypeA")
		{
			Source = source,
			Mode = BindingMode.TwoWay
		});
		framePannel.ItemTemplate = FrameTypeHelper.DefaultDataTemplate;
		framePannel.TextBinding = new Binding(".")
		{
			Converter = frameTypeTextConverter
		};
		framePannel.FrameTypeChanged += FramePannel_FrameTypeChanged;
		subRoot = propertyItem.DataSourceObj as SubRoot;
		return framePannel;
	}

	public override DependencyProperty GetDependencyProperty()
	{
		return FrameworkElement.ActualHeightProperty;
	}

	private GridLayoutInfo GetGridLaytoutInfo()
	{
		GridLayoutInfo gridLayoutInfo = new GridLayoutInfo(1, 1);
		gridLayoutInfo.ColumnCount = 2;
		gridLayoutInfo.RowCount = 2;
		return gridLayoutInfo;
	}

	private FrameType convertGridLayoutInfoToType(GridLayoutInfo spliterInfo)
	{
		FrameType result = FrameType.Custom;
		string text = "F" + spliterInfo.RowCount + "x" + spliterInfo.ColumnCount;
		Array values = Enum.GetValues(typeof(FrameType));
		foreach (object item in values)
		{
			if (item.ToString() == text)
			{
				result = (FrameType)item;
			}
		}
		return result;
	}

	private void SpliterGrid(GridLayoutInfo spliterInfo)
	{
		FrameType ft = convertGridLayoutInfoToType(spliterInfo);
		spliterGrid(spliterInfo.RowCount, spliterInfo.ColumnCount, ft);
	}

	private void FramePannel_FrameTypeChanged(object sender, MouseButtonEventArgs e)
	{
		FrameType frameType = (FrameType)(sender as FrameworkElement).DataContext;
		if (frameType == FrameType.Custom)
		{
			ConfirmBaseWindow confirmBaseWindow = new ConfirmBaseWindow
			{
				Title = AppLocalizationService.GetLang("Lang_CusLayout")
			};
			CustomFrameType mainControl = new CustomFrameType();
			confirmBaseWindow.MainControl = mainControl;
			confirmBaseWindow.Width = 350.0;
			confirmBaseWindow.Height = 200.0;
			GridLayoutInfo spliterInfo = (GridLayoutInfo)(confirmBaseWindow.DataContext = GetGridLaytoutInfo());
			if (confirmBaseWindow.ShowDialog() == true)
			{
				SpliterGrid(spliterInfo);
			}
		}
		else
		{
			SpliterGrid(frameType);
		}
	}

	public void SpliterGrid(FrameType ft)
	{
		GridLayoutInfo gridLayoutInfo = convertTypeToGridLayoutInfo(ft);
		if (gridLayoutInfo != null)
		{
			spliterGrid(gridLayoutInfo.RowCount, gridLayoutInfo.ColumnCount, ft);
		}
	}

	private GridLayoutInfo convertTypeToGridLayoutInfo(FrameType frameType)
	{
		if (frameType == FrameType.Custom)
		{
			return null;
		}
		string text = frameType.ToString().Substring(1);
		string[] array = text.Split('x');
		if (array.Length == 2)
		{
			int nRowCount = System.Convert.ToInt32(array[0]);
			int nColumnCount = System.Convert.ToInt32(array[1]);
			return new GridLayoutInfo(nRowCount, nColumnCount);
		}
		return null;
	}

	private bool isHaveExtraComponent(Root rt, int nNewRows, int nNewCols, int nOldRows, int nOldCols)
	{
		if (nOldRows > nNewRows)
		{
			for (int i = nNewRows; i < nOldRows; i++)
			{
				for (int j = 0; j < nOldCols; j++)
				{
					ICollection<DesignItem> gridCellDesignItems = ModelTools.GetGridCellDesignItems(rt.DesignItemA, j, i);
					if (gridCellDesignItems.Count > 0)
					{
						return true;
					}
				}
			}
		}
		if (nOldCols > nNewCols)
		{
			for (int k = nNewCols; k < nOldCols; k++)
			{
				for (int l = 0; l < nOldRows; l++)
				{
					ICollection<DesignItem> gridCellDesignItems2 = ModelTools.GetGridCellDesignItems(rt.DesignItemA, k, l);
					if (gridCellDesignItems2.Count > 0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void deleteExtraComponent(Root rt, int nNewRows, int nNewCols, int nOldRows, int nOldCols)
	{
		ICollection<DesignItem> collection = new List<DesignItem>();
		if (nOldRows > nNewRows)
		{
			for (int i = nNewRows; i < nOldRows; i++)
			{
				for (int j = 0; j < nOldCols; j++)
				{
					ICollection<DesignItem> gridCellDesignItems = ModelTools.GetGridCellDesignItems(rt.DesignItemA, j, i);
					if (gridCellDesignItems.Count <= 0)
					{
						continue;
					}
					foreach (DesignItem item in gridCellDesignItems)
					{
						if (!collection.Contains(item))
						{
							collection.Add(item);
						}
					}
				}
			}
		}
		if (nOldCols > nNewCols)
		{
			for (int k = nNewCols; k < nOldCols; k++)
			{
				for (int l = 0; l < nOldRows; l++)
				{
					ICollection<DesignItem> gridCellDesignItems2 = ModelTools.GetGridCellDesignItems(rt.DesignItemA, k, l);
					if (gridCellDesignItems2.Count <= 0)
					{
						continue;
					}
					foreach (DesignItem item2 in gridCellDesignItems2)
					{
						if (!collection.Contains(item2))
						{
							collection.Add(item2);
						}
					}
				}
			}
		}
		ModelTools.DeleteComponents(collection, true);
	}

	private void spliterGrid(int nRowCount, int nColumCount, FrameType ft)
	{
		SubRoot root = subRoot;
		SubRootTemplateHelper.ApplayTemplate(root, nRowCount, nColumCount);
	}
}
