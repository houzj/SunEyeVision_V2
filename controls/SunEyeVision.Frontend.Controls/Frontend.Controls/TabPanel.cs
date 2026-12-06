using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CustomTabControl;

namespace SunEyeVision.Frontend.Controls;

public class TabPanel : Panel
{
	private int _itemCount;

	internal bool CanUpdate = true;

	internal Dictionary<int, DragedListBoxItem> ItemDic = new Dictionary<int, DragedListBoxItem>();

	public static readonly DependencyProperty IsItemFillEnabledProperty = DependencyProperty.Register("IsItemFillEnabled", typeof(bool), typeof(TabPanel), new PropertyMetadata(false));

	public static readonly DependencyProperty ItemWidthProperty = DependencyProperty.Register("ItemWidth", typeof(double), typeof(TabPanel), new PropertyMetadata(200.0));

	public static readonly DependencyProperty ItemHeightProperty = DependencyProperty.Register("ItemHeight", typeof(double), typeof(TabPanel), new PropertyMetadata(30.0));

	internal bool ForceUpdate;

	private Size _oldSize;

	private bool _isLoaded;

	public bool IsItemFillEnabled
	{
		get
		{
			return (bool)GetValue(IsItemFillEnabledProperty);
		}
		set
		{
			SetValue(IsItemFillEnabledProperty, value);
		}
	}

	public double ItemWidth
	{
		get
		{
			return (double)GetValue(ItemWidthProperty);
		}
		set
		{
			SetValue(ItemWidthProperty, value);
		}
	}

	public double ItemHeight
	{
		get
		{
			return (double)GetValue(ItemHeightProperty);
		}
		set
		{
			SetValue(ItemHeightProperty, value);
		}
	}

	protected override Size MeasureOverride(Size constraint)
	{
		if (!CanUpdate && !ForceUpdate && !IsItemFillEnabled)
		{
			return _oldSize;
		}
		if (!(TemplatedParent is DragedListBox dragedListBox))
		{
			return _oldSize;
		}
		if (dragedListBox.Orientation == Orientation.Horizontal)
		{
			constraint.Height = ItemHeight;
		}
		else
		{
			constraint.Width = ItemWidth;
		}
		_itemCount = InternalChildren.Count;
		Size oldSize = default;
		ItemDic.Clear();
		int count = InternalChildren.Count;
		if (count == 0)
		{
			_oldSize = default;
			return _oldSize;
		}
		constraint.Width += InternalChildren.Count;
		double num = 0.0;
		int[] array = new int[count];
		if (!IsItemFillEnabled)
		{
			num = ((dragedListBox.Orientation == Orientation.Horizontal) ? ItemWidth : ItemHeight);
		}
		else
		{
			int num2 = ((dragedListBox.Orientation == Orientation.Horizontal) ? ((int)dragedListBox.ActualWidth) : ((int)dragedListBox.ActualHeight));
			array = ArithmeticHelper.DivideInt2Arr(num2 + InternalChildren.Count, count);
		}
		for (int i = 0; i < count; i++)
		{
			if (IsItemFillEnabled)
			{
				num = array[i];
			}
			if (InternalChildren[i] is DragedListBoxItem dragedListBoxItem)
			{
				dragedListBoxItem.RenderTransform = new TranslateTransform();
				if (dragedListBox.Orientation == Orientation.Horizontal)
				{
					dragedListBoxItem.MaxWidth = num;
				}
				else
				{
					dragedListBoxItem.MaxHeight = num;
				}
				Rect rect = default;
				rect = ((dragedListBox.ActualHeight == 0.0 || dragedListBox.ActualWidth == 0.0) ? new Rect
				{
					X = ((dragedListBox.Orientation == Orientation.Horizontal) ? (oldSize.Width - dragedListBoxItem.BorderThickness.Left) : 0.0),
					Y = ((dragedListBox.Orientation == Orientation.Horizontal) ? 0.0 : (oldSize.Height - dragedListBoxItem.BorderThickness.Top)),
					Width = ((dragedListBox.Orientation == Orientation.Horizontal) ? num : ((double)(int)ItemWidth)),
					Height = ((dragedListBox.Orientation == Orientation.Horizontal) ? ((double)(int)ItemHeight) : num)
				} : new Rect
				{
					X = ((dragedListBox.Orientation == Orientation.Horizontal) ? (oldSize.Width - dragedListBoxItem.BorderThickness.Left) : 0.0),
					Y = ((dragedListBox.Orientation == Orientation.Horizontal) ? 0.0 : (oldSize.Height - dragedListBoxItem.BorderThickness.Top)),
					Width = ((dragedListBox.Orientation == Orientation.Horizontal) ? num : ((double)(int)dragedListBox.ActualWidth)),
					Height = ((dragedListBox.Orientation == Orientation.Horizontal) ? ((double)(int)dragedListBox.ActualHeight) : num)
				});
				dragedListBoxItem.Arrange(rect);
				dragedListBoxItem.ItemSize = ((dragedListBox.Orientation == Orientation.Horizontal) ? (num - dragedListBoxItem.BorderThickness.Left) : (num - dragedListBoxItem.BorderThickness.Top));
				dragedListBoxItem.CurrentIndex = i;
				dragedListBoxItem.TargetOffset = 0.0;
				ItemDic[i] = dragedListBoxItem;
				if (dragedListBox.Orientation == Orientation.Horizontal)
				{
					oldSize.Width += dragedListBoxItem.ItemSize;
				}
				else
				{
					oldSize.Height += dragedListBoxItem.ItemSize;
				}
			}
		}
		if (dragedListBox.Orientation == Orientation.Horizontal)
		{
			oldSize.Height = constraint.Height;
		}
		else
		{
			oldSize.Width = constraint.Width;
		}
		_oldSize = oldSize;
		return _oldSize;
	}

	public TabPanel()
	{
		Loaded += (object s, RoutedEventArgs e) =>
		{
			if (!_isLoaded)
			{
				ForceUpdate = true;
				Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				ForceUpdate = false;
				foreach (DragedListBoxItem value in ItemDic.Values)
				{
					value.TabPanel = this;
				}
				_isLoaded = true;
			}
		};
	}
}
