using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Tool;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class Root : RootControl, ISetPropertyBehaviorObj, IDesignerBaseControl
{
	public static readonly DependencyProperty TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(Root), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ShowTitleProperty = DependencyProperty.Register("ShowTitle", typeof(bool), typeof(Root), new PropertyMetadata(false));

	public static readonly DependencyProperty IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(Root), new PropertyMetadata(true));

	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
		}
	}

	public bool ShowTitle
	{
		get
		{
			return (bool)GetValue(ShowTitleProperty);
		}
		set
		{
			SetValue(ShowTitleProperty, value);
		}
	}

	public bool IsParamsEditState
	{
		get
		{
			return (bool)GetValue(IsParamsEditStateProperty);
		}
		set
		{
			SetValue(IsParamsEditStateProperty, value);
		}
	}

	public void CombinColsOrRows(int nIndex, bool bRow, int nNum)
	{
		if (nNum <= 1)
		{
			return;
		}
		int num = Math.Max(RowDefinitions.Count, 1);
		int num2 = Math.Max(ColumnDefinitions.Count, 1);
		bool num3;
		if (!bRow)
		{
			if (num2 <= 1)
			{
				return;
			}
			num3 = num == 1;
		}
		else
		{
			if (num <= 1)
			{
				return;
			}
			num3 = num2 == 1;
		}
		if (!num3)
		{
			return;
		}
		if (!bRow)
		{
			if (nIndex < 0 || nIndex > ColumnDefinitions.Count || nIndex + nNum > ColumnDefinitions.Count)
			{
				return;
			}
			DesignItemProperty val = DesignItemA.Properties["ColumnDefinitions"];
			int num4 = nNum - 1;
			for (int i = nIndex + num4; i < ColumnDefinitions.Count; i++)
			{
				ICollection<DesignItem> gridCellDesignItems = ModelTools.GetGridCellDesignItems(DesignItemA, i, 0);
				foreach (DesignItem item in gridCellDesignItems)
				{
					item.Properties.GetAttachedProperty(Grid.ColumnProperty).SetValue((object)(i - num4));
				}
			}
			double num5 = ColumnDefinitions[nIndex].Width.Value;
			for (int j = 0; j < nNum - 1; j++)
			{
				num5 += ColumnDefinitions[nIndex + 1].Width.Value;
				((IList<DesignItem>)val.CollectionElements).RemoveAt(nIndex + 1);
			}
			DesignItem val2 = ((IList<DesignItem>)val.CollectionElements)[nIndex];
			GridLength gridLength = new GridLength(num5, GridUnitType.Star);
			val2.Properties[ColumnDefinition.WidthProperty].SetValue((object)gridLength);
		}
		else
		{
			if (nIndex < 0 || nIndex > RowDefinitions.Count || nIndex + nNum > RowDefinitions.Count)
			{
				return;
			}
			DesignItemProperty val3 = DesignItemA.Properties["RowDefinitions"];
			int num6 = nNum - 1;
			for (int k = nIndex + num6; k < RowDefinitions.Count; k++)
			{
				ICollection<DesignItem> gridCellDesignItems2 = ModelTools.GetGridCellDesignItems(DesignItemA, 0, k);
				foreach (DesignItem item2 in gridCellDesignItems2)
				{
					item2.Properties.GetAttachedProperty(Grid.RowProperty).SetValue((object)(k - num6));
				}
			}
			double num7 = RowDefinitions[nIndex].Height.Value;
			for (int l = 0; l < nNum - 1; l++)
			{
				num7 += RowDefinitions[nIndex + 1].Height.Value;
				((IList<DesignItem>)val3.CollectionElements).RemoveAt(nIndex + 1);
			}
			DesignItem val4 = ((IList<DesignItem>)val3.CollectionElements)[nIndex];
			GridLength gridLength2 = new GridLength(num7, GridUnitType.Star);
			val4.Properties[RowDefinition.HeightProperty].SetValue((object)gridLength2);
		}
	}

	public bool IsExitGridCellControl(int nIndex, bool bRow, int nNum)
	{
		if (!bRow)
		{
			ICollection<DesignItem> columnGridCellDesignItems = ModelTools.GetColumnGridCellDesignItems(DesignItemA, nIndex, nNum, false);
			if (Enumerable.Count(columnGridCellDesignItems, (DesignItem p) => !(p.View is SubBorder)) > 0)
			{
				return true;
			}
		}
		else
		{
			ICollection<DesignItem> rowGridCellDesignItems = ModelTools.GetRowGridCellDesignItems(DesignItemA, nIndex, nNum, false);
			if (Enumerable.Count(rowGridCellDesignItems, (DesignItem p) => !(p.View is SubBorder)) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanDeleteColsOrRows(int nIndex, bool bRow, int nNum)
	{
		if (nNum <= 0)
		{
			return false;
		}
		int num = Math.Max(RowDefinitions.Count, 1);
		int num2 = Math.Max(ColumnDefinitions.Count, 1);
		if (!bRow)
		{
			if (nIndex < 0 || nIndex > num2)
			{
				return false;
			}
			if (nIndex + nNum > num2)
			{
				return false;
			}
			if (num2 == 1 && nNum == 1)
			{
				return false;
			}
		}
		else
		{
			if (nIndex < 0 || nIndex > num)
			{
				return false;
			}
			if (nIndex + nNum > num)
			{
				return false;
			}
			if (num == 1 && nNum == 1)
			{
				return false;
			}
		}
		return true;
	}

	public void DeleteColsOrRows(int nIndex, bool bRow, int nNum, bool isDeleteElement = true)
	{
		if (CanDeleteColsOrRows(nIndex, bRow, nNum))
		{
			DoDeleteColsOrRows(nIndex, bRow, nNum, isDeleteElement);
		}
	}

	protected virtual void DoDeleteColsOrRows(int nIndex, bool bRow, int nNum, bool isDeleteElement)
	{
		DesignItemProperty val = DesignItemA.Properties[bRow ? "RowDefinitions" : "ColumnDefinitions"];
		DependencyProperty dependencyProperty = (bRow ? Grid.RowProperty : Grid.ColumnProperty);
		DependencyProperty dependencyProperty2 = (bRow ? Grid.RowSpanProperty : Grid.ColumnSpanProperty);
		DependencyProperty dependencyProperty3 = ((!bRow) ? Grid.RowSpanProperty : Grid.ColumnSpanProperty);
		ICollection<DesignItem> rowOrColumnGridCellDesignItems = ModelTools.GetRowOrColumnGridCellDesignItems(bRow, DesignItemA, nIndex, nNum, true);
		List<DesignItem> list = new List<DesignItem>();
		foreach (DesignItem item in rowOrColumnGridCellDesignItems)
		{
			if (item.View is SubBorder || !isDeleteElement)
			{
				continue;
			}
			int num = (int)item.Properties.GetAttachedProperty(dependencyProperty).ValueOnInstance;
			for (int i = 0; i < nNum; i++)
			{
				if (num == nIndex + i)
				{
					list.Add(item);
				}
			}
		}
		IEnumerable<DesignItem> enumerable = (rowOrColumnGridCellDesignItems as List<DesignItem>).Except(list);
		foreach (DesignItem item2 in enumerable)
		{
			int num2 = (int)item2.Properties.GetAttachedProperty(dependencyProperty).ValueOnInstance;
			int num3 = (int)item2.Properties.GetAttachedProperty(dependencyProperty2).ValueOnInstance;
			int num4 = (int)item2.Properties.GetAttachedProperty(dependencyProperty3).ValueOnInstance;
			int num5 = 0;
			int num6 = 0;
			while (true)
			{
				if (num6 < nNum)
				{
					if (nIndex + num6 >= num2 && nIndex + num6 <= num2 + num3)
					{
						num5++;
						if (item2.View is SubBorder && (num4 <= 1 || num3 - num5 != 1) && num3 - num5 < 2)
						{
							list.Add(item2);
							break;
						}
					}
					num6++;
					continue;
				}
				item2.Properties.GetAttachedProperty(dependencyProperty2).SetValue((object)Math.Max(1, num3 - num5));
				break;
			}
		}
		if (isDeleteElement)
		{
			ModelTools.DeleteComponents((ICollection<DesignItem>)list, true);
		}
		else
		{
			ModelTools.DeleteComponents((ICollection<DesignItem>)list.Where((DesignItem p) => p.View is SubBorder).ToList(), true);
		}
		ICollection<DesignItem> rowOrColumnGridCellDesignItems2 = ModelTools.GetRowOrColumnGridCellDesignItems(bRow, DesignItemA, nIndex + nNum, ((ICollection<DesignItem>)val.CollectionElements).Count - (nIndex + nNum), false);
		foreach (DesignItem item3 in rowOrColumnGridCellDesignItems2)
		{
			int num7 = (int)item3.Properties.GetAttachedProperty(bRow ? Grid.RowProperty : Grid.ColumnProperty).ValueOnInstance;
			item3.Properties.GetAttachedProperty(bRow ? Grid.RowProperty : Grid.ColumnProperty).SetValue((object)(num7 - nNum));
		}
		double num8 = 0.0;
		int num9 = 0;
		DependencyProperty dependencyProperty4 = (bRow ? RowDefinition.HeightProperty : ColumnDefinition.WidthProperty);
		for (; num9 < nNum; num9++)
		{
			num8 += ((GridLength)((IList<DesignItem>)val.CollectionElements)[nIndex].Properties[dependencyProperty4].ValueOnInstance).Value;
			((IList<DesignItem>)val.CollectionElements).RemoveAt(nIndex);
		}
		if (nIndex < ((ICollection<DesignItem>)val.CollectionElements).Count)
		{
			DesignItem val2 = ((IList<DesignItem>)val.CollectionElements)[nIndex];
			GridLength gridLength = new GridLength(num8 + ((GridLength)((IList<DesignItem>)val.CollectionElements)[nIndex].Properties[dependencyProperty4].ValueOnInstance).Value, GridUnitType.Star);
			val2.Properties[dependencyProperty4].SetValue((object)gridLength);
		}
		else if (nIndex - 1 < ((ICollection<DesignItem>)val.CollectionElements).Count)
		{
			DesignItem val3 = ((IList<DesignItem>)val.CollectionElements)[nIndex - 1];
			GridLength gridLength2 = new GridLength(num8 + ((GridLength)((IList<DesignItem>)val.CollectionElements)[nIndex - 1].Properties[dependencyProperty4].ValueOnInstance).Value, GridUnitType.Star);
			val3.Properties[dependencyProperty4].SetValue((object)gridLength2);
		}
		if (((ICollection<DesignItem>)val.CollectionElements).Count == 1)
		{
			((ICollection<DesignItem>)val.CollectionElements).Clear();
		}
	}

	public void InsertColsOrRows(int nIndex, bool bRow, int nNum, bool isRight)
	{
		if (DesignItemA == null || nNum <= 0)
		{
			return;
		}
		DesignItemProperty val = DesignItemA.Properties[bRow ? "RowDefinitions" : "ColumnDefinitions"];
		if (nIndex < 0 || (nIndex != 0 && nIndex >= ((ICollection<DesignItem>)val.CollectionElements).Count))
		{
			return;
		}
		DependencyProperty dependencyProperty = (bRow ? RowDefinition.HeightProperty : ColumnDefinition.WidthProperty);
		DependencyProperty dependencyProperty2 = (bRow ? Grid.RowProperty : Grid.ColumnProperty);
		DependencyProperty dependencyProperty3 = (bRow ? Grid.RowSpanProperty : Grid.ColumnSpanProperty);
		double value = 1.0;
		if (((ICollection<DesignItem>)val.CollectionElements).Count > 0)
		{
			DesignItem val2 = ((IList<DesignItem>)val.CollectionElements)[nIndex];
			value = ((GridLength)val2.Properties[dependencyProperty].ValueOnInstance).Value / ((double)nNum + 1.0);
		}
		else
		{
			DesignItem val3 = DesignItemA.Services.Component.RegisterComponentForDesigner((object)(bRow ? ((DefinitionBase)new RowDefinition()) : ((DefinitionBase)new ColumnDefinition())));
			((ICollection<DesignItem>)val.CollectionElements).Add(val3);
			DesignItemA.Services.ExtensionManager.ApplyDefaultInitializers(val3);
		}
		GridLength gridLength = new GridLength(value, GridUnitType.Star);
		ICollection<DesignItem> rowOrColumnGridCellDesignItems = ModelTools.GetRowOrColumnGridCellDesignItems(bRow, DesignItemA, nIndex, 1, true);
		foreach (DesignItem item in rowOrColumnGridCellDesignItems)
		{
			int num = (int)item.Properties.GetAttachedProperty(dependencyProperty2).ValueOnInstance;
			int num2 = (int)item.Properties.GetAttachedProperty(dependencyProperty3).ValueOnInstance;
			if (!isRight)
			{
				if (num == nIndex)
				{
					continue;
				}
			}
			else if (num + num2 - 1 == nIndex)
			{
				continue;
			}
			BeforAddChildSpan(item);
			item.Properties.GetAttachedProperty(dependencyProperty3).SetValue((object)(num2 + nNum));
			AfterAddChildSpan(item);
		}
		ICollection<DesignItem> rowOrColumnGridCellDesignItems2 = ModelTools.GetRowOrColumnGridCellDesignItems(bRow, DesignItemA, nIndex + 1 + ((!isRight) ? (-1) : 0), ((ICollection<DesignItem>)val.CollectionElements).Count - (nIndex + 1 + ((!isRight) ? (-1) : 0)), false);
		foreach (DesignItem item2 in rowOrColumnGridCellDesignItems2)
		{
			int num3 = (int)item2.Properties.GetAttachedProperty(dependencyProperty2).ValueOnInstance;
			item2.Properties.GetAttachedProperty(dependencyProperty2).SetValue((object)(num3 + nNum));
		}
		if (((ICollection<DesignItem>)val.CollectionElements).Count > 0)
		{
			DesignItem val4 = ((IList<DesignItem>)val.CollectionElements)[nIndex];
			val4.Properties[dependencyProperty].SetValue((object)gridLength);
		}
		for (int i = 0; i < nNum; i++)
		{
			DesignItem val5 = DesignItemA.Services.Component.RegisterComponentForDesigner((object)(bRow ? ((DefinitionBase)new RowDefinition
			{
				Height = gridLength
			}) : ((DefinitionBase)new ColumnDefinition
			{
				Width = gridLength
			})));
			((IList<DesignItem>)val.CollectionElements).Insert(nIndex + (isRight ? 1 : 0), val5);
			DesignItemA.Services.ExtensionManager.ApplyDefaultInitializers(val5);
			val5.Properties[dependencyProperty].SetValue((object)gridLength);
		}
	}

	protected virtual void AfterAddChildSpan(DesignItem child)
	{
	}

	protected virtual void BeforAddChildSpan(DesignItem child)
	{
	}

	public virtual void InsertOneColOrRow(int nIndex, bool bRow, bool isRight, int num = 1)
	{
		InsertColsOrRows(nIndex, bRow, num, isRight);
	}

	public virtual void UpdateColsAndRows(int nCols, int nRows)
	{
		TemplateHelperBase.UpdateColsAndRows(nCols, nRows, DesignItemA);
	}
}
