using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.FrontendUI.Design.Common;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class SetPropertyBehavior : IDisposable
{
	private IXamlObjectOwner _xmalObjOwner = null;

	private DesignItem _designItem;

	private double oldWidth = double.NaN;

	private double oldHeight = double.NaN;

	internal Thickness oldMagin = new Thickness(0.0);

	public DesignItem DesignItemA
	{
		get
		{
			if (_designItem == null)
			{
				IXamlObjectOwner xmalObjOwner = _xmalObjOwner;
				object obj;
				if (xmalObjOwner == null)
				{
					obj = null;
				}
				else
				{
					XamlObject xamlObject = xmalObjOwner.XamlObject;
					obj = ((xamlObject != null) ? xamlObject.OwnerDocument : null);
				}
				XamlDocument val = (XamlDocument)obj;
				object obj2 = ((val != null) ? val.ServiceProvider.GetService(typeof(IComponentService)) : null);
				IComponentService val2 = (IComponentService)((obj2 is IComponentService) ? obj2 : null);
				_designItem = ((val2 != null) ? val2.GetDesignItem((object)_xmalObjOwner) : null);
			}
			return _designItem;
		}
		set
		{
			_designItem = value;
		}
	}

	public SetPropertyBehavior(IXamlObjectOwner xmalObjectOwner)
	{
		_xmalObjOwner = xmalObjectOwner;
	}

	public SetPropertyBehavior(DesignItem item)
	{
		_designItem = item;
	}

	public bool SetRowSpan(int nRowSpan)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetAttachedProperty(Grid.RowSpanProperty).SetValue((object)nRowSpan);
		}
		return true;
	}

	public bool SetColSpan(int nColSpan)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetAttachedProperty(Grid.ColumnSpanProperty).SetValue((object)nColSpan);
		}
		return true;
	}

	public bool SetRow(int nRow)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetAttachedProperty(Grid.RowProperty).SetValue((object)nRow);
		}
		return true;
	}

	public bool SetCol(int nCol)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetAttachedProperty(Grid.ColumnProperty).SetValue((object)nCol);
		}
		return true;
	}

	public void SetHorizontalAlignment(HorizontalAlignment ha)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetProperty(FrameworkElement.HorizontalAlignmentProperty).SetValue((object)ha);
		}
	}

	public void ResetProperty(DependencyProperty dp)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetProperty(dp).Reset();
		}
	}

	public void SetVerticalAlignment(VerticalAlignment va)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetProperty(FrameworkElement.VerticalAlignmentProperty).SetValue((object)va);
		}
	}

	public void SetSize(double dWidth, double dHeight)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetProperty(FrameworkElement.WidthProperty).SetValue((object)dWidth);
		}
		DesignItem designItemA2 = DesignItemA;
		if (designItemA2 != null)
		{
			designItemA2.Properties.GetProperty(FrameworkElement.HeightProperty).SetValue((object)dHeight);
		}
	}

	public void SetMargin(Thickness margin)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetProperty(FrameworkElement.MarginProperty).SetValue((object)margin);
		}
	}

	public void SetName(string strName)
	{
		DesignItem designItemA = DesignItemA;
		if (designItemA != null)
		{
			designItemA.Properties.GetProperty(FrameworkElement.NameProperty).SetValue((object)strName);
		}
	}

	public void AutoStrech(int nColSpan, int nRowSpan)
	{
		if (DesignItemA != null)
		{
			oldWidth = (double)DesignItemA.Properties.GetProperty(FrameworkElement.WidthProperty).ValueOnInstance;
			oldHeight = (double)DesignItemA.Properties.GetProperty(FrameworkElement.HeightProperty).ValueOnInstance;
			oldMagin = (Thickness)DesignItemA.Properties.GetProperty(FrameworkElement.MarginProperty).ValueOnInstance;
			SetHorizontalAlignment(HorizontalAlignment.Stretch);
			SetVerticalAlignment(VerticalAlignment.Stretch);
			SetSize(double.NaN, double.NaN);
			SetMargin(new Thickness(0.0));
			if (nColSpan != -1)
			{
				SetColSpan(nColSpan);
			}
			if (nRowSpan != -1)
			{
				SetRowSpan(nRowSpan);
			}
		}
	}

	public void CancelAutoStrech()
	{
		SetHorizontalAlignment(HorizontalAlignment.Left);
		SetVerticalAlignment(VerticalAlignment.Top);
		SetSize(oldWidth, oldHeight);
		SetMargin(oldMagin);
	}

	public void MoveToGridPos(int nCol, int nRow, int nColSpan, int nRowSpan)
	{
		SetRowSpan(nRowSpan);
		SetColSpan(nColSpan);
		SetCol(nCol);
		SetRow(nRow);
		AutoStrech(-1, -1);
	}

	public void AutoName(string strTypeName = "")
	{
		AutoName(DesignItemA, strTypeName);
	}

	public void DeleteName()
	{
		SetName("");
	}

	public static void AutoName(DesignItem di, string strTypeName = "")
	{
		if (di == null)
		{
			return;
		}
		IEnumerable<IGrouping<Type, object>> enumerable = ModelTools.GetAllDesignItems(di.Context)?.Select((DesignItem x) => x.Component).GroupBy((object x) => x.GetType());
		IGrouping<Type, object> grouping = ((enumerable != null) ? enumerable.FirstOrDefault((IGrouping<Type, object> t) => t.Key == di.View.GetType()) : null);
		if (grouping == null)
		{
			return;
		}
		IEnumerable<string> source = grouping.Select((object x) => (x as FrameworkElement)?.Name);
		string text = ((strTypeName == "") ? di.View.GetType().Name : strTypeName);
		int num = CommonMethod.GetListNameMaxIndex(source.ToList(), text);
		if (!(di.View is FrameworkElement frameworkElement))
		{
			return;
		}
		while (true)
		{
			string value = (frameworkElement.Name = text + (num + 1));
			try
			{
				di.Properties.GetProperty(FrameworkElement.NameProperty).SetValue((object)value);
				break;
			}
			catch
			{
				num++;
			}
		}
	}

	public static void DeleteName(DesignItem di)
	{
		if (di != null)
		{
			di.Properties.GetProperty(FrameworkElement.NameProperty).SetValue((object)"");
		}
	}

	internal void SizeAverage(int y, int height, bool bRow)
	{
		Grid grid = DesignItemA.View as Grid;
		DesignItemProperty val = DesignItemA.Properties[bRow ? "RowDefinitions" : "ColumnDefinitions"];
		DependencyProperty dependencyProperty = (bRow ? RowDefinition.HeightProperty : ColumnDefinition.WidthProperty);
		double num = 0.0;
		for (int i = 0; i < height; i++)
		{
			if (i + y < ((ICollection<DesignItem>)val.CollectionElements).Count)
			{
				num += ((GridLength)((IList<DesignItem>)val.CollectionElements)[i + y].Properties[dependencyProperty].ValueOnInstance).Value;
			}
		}
		GridLength gridLength = new GridLength(num / (double)height, GridUnitType.Star);
		for (int j = 0; j < height; j++)
		{
			if (j + y < ((ICollection<DesignItem>)val.CollectionElements).Count)
			{
				((IList<DesignItem>)val.CollectionElements)[j + y].Properties[dependencyProperty].SetValue((object)gridLength);
			}
		}
	}

	public void Dispose()
	{
		_xmalObjOwner = null;
		_designItem = null;
	}
}
