using System.Collections;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;

namespace SunEyeVision.Frontend.Controls;

[TemplatePart(Name = "PART_HeaderPanel", Type = typeof(TabPanel))]
public class DragedListBox : ListBox
{
	public delegate void DragEndEvent(int nOldIndex, int nNewIndex);

	public delegate void ItemsChangedEvent(NotifyCollectionChangedEventArgs e);

	private const string HeaderPanelKey = "PART_HeaderPanel";

	internal bool IsInternalAction;

	public static readonly DependencyProperty IsAnimationEnabledProperty;

	public static readonly DependencyProperty OrientationProperty;

	public static readonly DependencyProperty IsItemFillEnabledProperty;

	public static readonly DependencyProperty ItemWidthProperty;

	public static readonly DependencyProperty ItemHeightProperty;

	internal TabPanel HeaderPanel { get; private set; }

	public bool IsAnimationEnabled
	{
		get
		{
			return (bool)GetValue(IsAnimationEnabledProperty);
		}
		set
		{
			SetValue(IsAnimationEnabledProperty, value);
		}
	}

	public Orientation Orientation
	{
		get
		{
			return (Orientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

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

	public event DragEndEvent DragEnd;

	public event ItemsChangedEvent ItemsChanged;

	public void OnDragEnd(int nOldIndex, int nNewIndex)
	{
		if (DragEnd != null)
		{
			DragEnd(nOldIndex, nNewIndex);
		}
	}

	public void OnItemsChangedEvent(NotifyCollectionChangedEventArgs e)
	{
		if (ItemsChanged != null)
		{
			ItemsChanged(e);
		}
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		if (HeaderPanel == null)
		{
			IsInternalAction = false;
			return;
		}
		if (IsInternalAction)
		{
			IsInternalAction = false;
			return;
		}
		if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Move)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				if (!(ItemContainerGenerator.ContainerFromIndex(i) is DragedListBoxItem dragedListBoxItem))
				{
					return;
				}
				dragedListBoxItem.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				dragedListBoxItem.TabPanel = HeaderPanel;
			}
			Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		}
		OnItemsChangedEvent(e);
		IsInternalAction = false;
	}

	protected override Size MeasureOverride(Size constraint)
	{
		base.MeasureOverride(constraint);
		HeaderPanel.Measure(constraint);
		return HeaderPanel.DesiredSize;
	}

	static DragedListBox()
	{
		IsAnimationEnabledProperty = DependencyProperty.Register("IsAnimationEnabled", typeof(bool), typeof(DragedListBox), new PropertyMetadata(false));
		OrientationProperty = DependencyProperty.Register("Orientation", typeof(Orientation), typeof(DragedListBox), new PropertyMetadata(Orientation.Horizontal));
		IsItemFillEnabledProperty = DependencyProperty.Register("IsItemFillEnabled", typeof(bool), typeof(DragedListBox), new PropertyMetadata(false));
		ItemWidthProperty = DependencyProperty.Register("ItemWidth", typeof(double), typeof(DragedListBox), new PropertyMetadata(100.0));
		ItemHeightProperty = DependencyProperty.Register("ItemHeight", typeof(double), typeof(DragedListBox), new PropertyMetadata(30.0));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DragedListBox), new FrameworkPropertyMetadata(typeof(DragedListBox)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		HeaderPanel = GetTemplateChild("PART_HeaderPanel") as TabPanel;
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
	}

	internal IList GetActualList()
	{
		if (ItemsSource != null)
		{
			return ItemsSource as IList;
		}
		return Items;
	}

	protected override bool IsItemItsOwnContainerOverride(object item)
	{
		return item is DragedListBoxItem;
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return new DragedListBoxItem();
	}
}
