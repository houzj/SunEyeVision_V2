using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.PropertyGrid.Data;
using SunEyeVision.PropertyGrid.EventArgs;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;

namespace SunEyeVision.PropertyGrid.Controls;

[TemplatePart(Name = "PART_ItemsControl", Type = typeof(ItemsControl))]
public class PropertyGrid : Control, IPropertyValueChanged
{
	private const string ElementItemsControl = "PART_ItemsControl";

	private const string ElementSearchBar = "PART_SearchBar";

	private ItemsControl _itemsControl;

	private ICollectionView _dataView;

	public static readonly DependencyProperty SplitLineBorderBrushProperty;

	public static readonly DependencyProperty EditorBackgroundProperty;

	public static readonly DependencyProperty EditorButtonBackgroundProperty;

	public static readonly DependencyProperty EditorBorderBrushProperty;

	public static readonly DependencyProperty EditorForegroundProperty;

	public static readonly DependencyProperty EditorHoverBorderBrushProperty;

	public static readonly RoutedEvent SelectedObjectChangedEvent;

	public static readonly DependencyProperty SelectedObjectProperty;

	public static readonly DependencyProperty DescriptionProperty;

	public static readonly DependencyProperty MaxTitleWidthProperty;

	public static readonly DependencyProperty MinTitleWidthProperty;

	public static readonly DependencyProperty ItemsSourceProperty;

	public virtual PropertyResolver PropertyResolver { get; } = new PropertyResolver();

	public Brush SplitLineBorderBrush
	{
		get
		{
			return (Brush)GetValue(SplitLineBorderBrushProperty);
		}
		set
		{
			SetValue(SplitLineBorderBrushProperty, value);
		}
	}

	public Brush EditorBackground
	{
		get
		{
			return (Brush)GetValue(EditorBackgroundProperty);
		}
		set
		{
			SetValue(EditorBackgroundProperty, value);
		}
	}

	public Brush EditorButtonBackground
	{
		get
		{
			return (Brush)GetValue(EditorButtonBackgroundProperty);
		}
		set
		{
			SetValue(EditorButtonBackgroundProperty, value);
		}
	}

	public Brush EditorBorderBrush
	{
		get
		{
			return (Brush)GetValue(EditorBorderBrushProperty);
		}
		set
		{
			SetValue(EditorBorderBrushProperty, value);
		}
	}

	public Brush EditorForeground
	{
		get
		{
			return (Brush)GetValue(EditorForegroundProperty);
		}
		set
		{
			SetValue(EditorForegroundProperty, value);
		}
	}

	public Brush EditorHoverBorderBrush
	{
		get
		{
			return (Brush)GetValue(EditorHoverBorderBrushProperty);
		}
		set
		{
			SetValue(EditorHoverBorderBrushProperty, value);
		}
	}

	public object SelectedObject
	{
		get
		{
			return GetValue(SelectedObjectProperty);
		}
		set
		{
			SetValue(SelectedObjectProperty, value);
		}
	}

	public string Description
	{
		get
		{
			return (string)GetValue(DescriptionProperty);
		}
		set
		{
			SetValue(DescriptionProperty, value);
		}
	}

	public double MaxTitleWidth
	{
		get
		{
			return (double)GetValue(MaxTitleWidthProperty);
		}
		set
		{
			SetValue(MaxTitleWidthProperty, value);
		}
	}

	public double MinTitleWidth
	{
		get
		{
			return (double)GetValue(MinTitleWidthProperty);
		}
		set
		{
			SetValue(MinTitleWidthProperty, value);
		}
	}

	public string Group { get; set; }

	public IEnumerable ItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public event PropertyValueChangedEventHandler PropertyValueChanged;

	public event RoutedPropertyChangedEventHandler<object> SelectedObjectChanged
	{
		add
		{
			AddHandler(SelectedObjectChangedEvent, value);
		}
		remove
		{
			RemoveHandler(SelectedObjectChangedEvent, value);
		}
	}

	public void NotifyPropertyChanged(PropertyValueChangedEventArgs e)
	{
		if (PropertyValueChanged != null)
		{
			PropertyValueChanged(this, e);
		}
	}

	static PropertyGrid()
	{
		SplitLineBorderBrushProperty = DependencyProperty.Register("SplitLineBorderBrush", typeof(Brush), typeof(PropertyGrid), new PropertyMetadata(Brushes.Black));
		EditorBackgroundProperty = DependencyProperty.Register("EditorBackground", typeof(Brush), typeof(PropertyGrid), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFCFCFC"))));
		EditorButtonBackgroundProperty = DependencyProperty.Register("EditorButtonBackground", typeof(Brush), typeof(PropertyGrid), new PropertyMetadata(Brushes.Black));
		EditorBorderBrushProperty = DependencyProperty.Register("EditorBorderBrush", typeof(Brush), typeof(PropertyGrid), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFCCCCCD"))));
		EditorForegroundProperty = DependencyProperty.Register("EditorForeground", typeof(Brush), typeof(PropertyGrid), new PropertyMetadata(new SolidColorBrush((Color)ColorConverter.ConvertFromString("#808080"))));
		EditorHoverBorderBrushProperty = DependencyProperty.Register("EditorHoverBorderBrush", typeof(Brush), typeof(PropertyGrid), new PropertyMetadata(Brushes.Black));
		SelectedObjectChangedEvent = EventManager.RegisterRoutedEvent("SelectedObjectChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(PropertyGrid));
		SelectedObjectProperty = DependencyProperty.Register("SelectedObject", typeof(object), typeof(PropertyGrid), new PropertyMetadata(null, OnSelectedObjectChanged));
		DescriptionProperty = DependencyProperty.Register("Description", typeof(string), typeof(PropertyGrid), new PropertyMetadata((object)null));
		MaxTitleWidthProperty = DependencyProperty.Register("MaxTitleWidth", typeof(double), typeof(PropertyGrid), new PropertyMetadata(ValueBoxes.Double0Box));
		MinTitleWidthProperty = DependencyProperty.Register("MinTitleWidth", typeof(double), typeof(PropertyGrid), new PropertyMetadata(ValueBoxes.Double0Box));
		ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(IEnumerable), typeof(PropertyGrid), new PropertyMetadata(null));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyGrid), new FrameworkPropertyMetadata(typeof(PropertyGrid)));
	}

	private static void OnSelectedObjectChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PropertyGrid propertyGrid = (PropertyGrid)d;
		propertyGrid.OnSelectedObjectChangedWhenVisible(e.OldValue, e.NewValue);
	}

	protected virtual void OnSelectedObjectChangedWhenVisible(object oldValue, object newValue)
	{
		updteItemsWhenVisible(newValue);
		RaiseEvent(new RoutedPropertyChangedEventArgs<object>(oldValue, newValue, SelectedObjectChangedEvent));
	}

	private void PropertyGrid_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if ((bool)e.NewValue)
		{
			IsVisibleChanged -= PropertyGrid_IsVisibleChanged;
			UpdateItems(SelectedObject);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_itemsControl = GetTemplateChild("PART_ItemsControl") as ItemsControl;
		SetBinding(ItemsSourceProperty, new Binding("ItemsSource")
		{
			Mode = BindingMode.OneWay,
			Source = _itemsControl
		});
		updteItemsWhenVisible(SelectedObject);
	}

	public void Dispose()
	{
		if (_dataView == null || _dataView.SourceCollection == null)
		{
			return;
		}
		foreach (object item in _dataView.SourceCollection)
		{
			if (item is PropertyItem { Editor: { } editor })
			{
				editor.Dispose();
			}
		}
		_dataView = null;
		_itemsControl.ItemsSource = null;
	}

	public void HideProperty(string strProperty)
	{
		if (_dataView == null || _dataView.SourceCollection == null)
		{
			return;
		}
		foreach (object item in _dataView.SourceCollection)
		{
			if (item is PropertyItem propertyItem && propertyItem.PropertyName == strProperty)
			{
				propertyItem.Visibility = Visibility.Collapsed;
			}
		}
	}

	public void SetPropertyEnable(string strProperty, bool bIsEnable)
	{
		if (_dataView == null || _dataView.SourceCollection == null)
		{
			return;
		}
		foreach (object item in _dataView.SourceCollection)
		{
			if (item is PropertyItem propertyItem && propertyItem.PropertyName == strProperty)
			{
				propertyItem.IsReadOnly = !bIsEnable;
			}
		}
	}

	public void ShowProperty(string strProperty)
	{
		if (_dataView == null || _dataView.SourceCollection == null)
		{
			return;
		}
		foreach (object item in _dataView.SourceCollection)
		{
			if (item is PropertyItem propertyItem && propertyItem.PropertyName == strProperty)
			{
				propertyItem.Visibility = Visibility.Visible;
			}
		}
	}

	public void UpateUIByHidePropertyLst()
	{
	}

	public void Refresh()
	{
		updteItemsWhenVisible(SelectedObject);
	}

	private void updteItemsWhenVisible(object obj)
	{
		if (IsVisible)
		{
			AsynUpdateItem(obj);
			return;
		}
		IsVisibleChanged -= PropertyGrid_IsVisibleChanged;
		IsVisibleChanged += PropertyGrid_IsVisibleChanged;
		if (Visibility == Visibility.Visible)
		{
			AsynUpdateItem(obj);
		}
	}

	private void AsynUpdateItem(object obj)
	{
		Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
		{
			UpdateItems(obj);
		}));
	}

	private void UpdateItems(object obj)
	{
		Dispose();
		if (_itemsControl == null)
		{
			return;
		}
		if (obj == null)
		{
			_itemsControl.ItemsSource = null;
			return;
		}
		List<PropertyItem> list = new List<PropertyItem>();
		object[] customAttributes = obj.GetType().GetCustomAttributes(inherit: true);
		IEnumerable<ShowInGroupGridAttribute> grounps = customAttributes.OfType<ShowInGroupGridAttribute>();
		List<PropertyDescriptor> propertyDescriptors = TypeDescriptor.GetProperties(obj.GetType()).OfType<PropertyDescriptor>().ToList();
		PropertyResolver.AddFrameAttributeOfPropertyDescriptors(obj, customAttributes, ref propertyDescriptors);
		List<PropertyDescriptor> list2 = propertyDescriptors.Where((PropertyDescriptor item) => PropertyResolver.ResolveIsBrowsable(item, obj as IShowPropertyFilter))?.ToList();
		foreach (PropertyDescriptor item in list2)
		{
			ShowInGroupGridAttribute showInGrounpGridAttribute = PropertyResolver.GetShowInGrounpGridAttribute(obj, item, grounps);
			PropertyItem propertyItem = new PropertyItem();
			propertyItem.Category = PropertyResolver.ResolveCategory(item, SelectedObject as IShowPropertyFilter);
			propertyItem.Group = PropertyResolver.ResolveGroup(item, SelectedObject as IShowPropertyFilter);
			propertyItem.CategorySortNumber = showInGrounpGridAttribute?.GroupIndex ?? PropertyResolver.ResolveCategorySortNumber(item, SelectedObject as IShowPropertyFilter, list2);
			propertyItem.SortNumber = PropertyResolver.ResolveSortNumber(item, SelectedObject as IShowPropertyFilter);
			propertyItem.DisplayName = PropertyResolver.ResolveDisplayName(item, SelectedObject as IShowPropertyFilter);
			propertyItem.Description = PropertyResolver.ResolveDescription(item);
			propertyItem.Editor = PropertyResolver.ResolveEditor(item);
			propertyItem.DataSourceObj = SelectedObject;
			propertyItem.IsShowPropertyName = PropertyResolver.ResolveShowPropertyName(item);
			propertyItem.PropertyName = item.Name;
			propertyItem.PropertyType = item.PropertyType;
			propertyItem.PropertyTypeName = $"{item.PropertyType?.Namespace}.{item.PropertyType?.Name}";
			propertyItem.PropertyDescriptorA = item;
			PropertyItem propertyItem2 = propertyItem;
			propertyItem2.IsReadOnly = PropertyResolver.ResolveIsReadOnly(item, propertyItem2);
			propertyItem2.CustomValidationRuleA = PropertyResolver.ResolveValidationRule(item, propertyItem2);
			list.Add(propertyItem2);
		}
		list = list.Where((PropertyItem p) => p.Group == Group).ToList();
		foreach (PropertyItem item2 in list)
		{
			item2.InitElement(this);
		}
		_dataView = CollectionViewSource.GetDefaultView(list);
		using (_dataView.DeferRefresh())
		{
			_dataView.GroupDescriptions.Clear();
			_dataView.SortDescriptions.Clear();
			_dataView.GroupDescriptions.Add(new PropertyGroupDescription(PropertyItem.CategoryProperty.Name));
			_dataView.SortDescriptions.Add(new SortDescription(PropertyItem.CategorySortNumberProperty.Name, ListSortDirection.Ascending));
			_dataView.SortDescriptions.Add(new SortDescription(PropertyItem.SortNumberProperty.Name, ListSortDirection.Ascending));
		}
		_itemsControl.ItemsSource = _dataView;
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
	}
}
