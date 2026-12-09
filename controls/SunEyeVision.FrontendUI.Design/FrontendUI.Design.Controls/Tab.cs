using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using SunEyeVision.Log;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.FrontendUI.Design.Utility;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.User;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("Tab页", "Layout")]
[TemplatePart(Name = "PART_ItemsHolder", Type = typeof(Panel))]
[ShowInGroupGrid("Lang_Identity", 0)]
[ShowInGroupGrid("DataSourceInfo", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Margin", DisplayNameA = "Margin", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "CellAlign", DisplayNameA = "Lang_Align", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TabItemSelectedBackground", DisplayNameA = "Lang_SelectBackground", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderBrush", DisplayNameA = "BorderBrush", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "TabStripPlacement", DisplayNameA = "Lang_Align", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "IsShowTabHeader", DisplayNameA = "Lang_DisplayTileBar", SortNumberA = 5)]
public class Tab : TabControl, INotifyPropertyChanged, IXamlObjectOwner, IControlContainer, ISetPropertyBehaviorObj, IAutoStretchBehavior, IDesignerBaseControl, IControlMethodEnable, IShowPropertyFilter, IFitSize
{
	private ExpandableCollection<TabColumnItem> _TabColumns = new ExpandableCollection<TabColumnItem>();

	private const uint _maxTabItemCount = 10u;

	private Panel _itemsHolder = null;

	private object _deletedObject = null;

	private SetPropertyBehavior _bhObjA;

	private DesignItem _designItem;

	private bool _bInit = true;

	public static readonly DependencyProperty FitSizeProperty;

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	private Font _font;

	private System.Windows.Media.FontFamily _tabItemFontFamily;

	public static readonly DependencyProperty IsShowTabHeaderProperty;

	public static readonly DependencyProperty TabMarginProperty;

	private System.Windows.Size _size;

	public static readonly DependencyProperty TabItemBackgroundProperty;

	public static readonly DependencyProperty TabItemSelectedBackgroundProperty;

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	public SetPropertyBehavior BhObjA
	{
		get
		{
			return _bhObjA;
		}
		set
		{
			_bhObjA = value;
		}
	}

	public DesignItem DesignItemA
	{
		get
		{
			if (_designItem == null && XamlObject != null)
			{
				XamlDocument ownerDocument = XamlObject.OwnerDocument;
				object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
				IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
				_designItem = val.GetDesignItem((object)this);
				return _designItem;
			}
			return _designItem;
		}
	}

	[ShowInPropertyGrid("RunParam_AutoFill", "Layout", false, true, null, 99, 99, true)]
	public bool AutoStrechA
	{
		get
		{
			return (bool)GetValue(BaseControl.AutoStrechAProperty);
		}
		set
		{
			SetValue(BaseControl.AutoStrechAProperty, value);
		}
	}

	public bool FitSize
	{
		get
		{
			return (bool)GetValue(FitSizeProperty);
		}
		set
		{
			SetValue(FitSizeProperty, value);
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Lang_Identity", PropertyNameA = "Type", DisplayNameA = "Lang_Type", SortNumberA = 0, IsReadOnlyA = true)]
	public string Type => this.GetContorlType();

	public int RowSpan
	{
		get
		{
			return _nRowSpan;
		}
		set
		{
			if (_nRowSpan == value)
			{
				return;
			}
			if (this.IsInDesignMode())
			{
				if (BhObjA.SetRowSpan(value))
				{
					_nRowSpan = value;
				}
				if (_nRowSpan >= 2 || _nColSpan >= 2)
				{
					Panel.SetZIndex(this, 2);
				}
				else
				{
					Panel.SetZIndex(this, 0);
				}
			}
			else
			{
				_nRowSpan = value;
			}
		}
	}

	public bool IsInDesignModeA => this.IsInDesignMode();

	public int ColumnSpan
	{
		get
		{
			return _nColSpan;
		}
		set
		{
			if (_nColSpan == value)
			{
				return;
			}
			if (this.IsInDesignMode())
			{
				if (BhObjA.SetColSpan(value))
				{
					_nColSpan = value;
				}
				if (_nRowSpan >= 2 || _nColSpan >= 2)
				{
					Panel.SetZIndex(this, 2);
				}
				else
				{
					Panel.SetZIndex(this, 0);
				}
			}
			else
			{
				_nColSpan = value;
			}
		}
	}

	public Font Font
	{
		get
		{
			return _font ?? (_font = new Font(FontFamily.ToString(), (float)FontSize, GetFontStyle(), GraphicsUnit.Pixel));
		}
		set
		{
			_font = value;
			FontSize = _font.Size;
			FontWeight = (_font.Bold ? FontWeights.Bold : FontWeights.Normal);
			FontStyle = (_font.Italic ? FontStyles.Italic : FontStyles.Normal);
			FontFamily = new System.Windows.Media.FontFamily(_font.FontFamily.Name);
		}
	}

	public System.Windows.Media.FontFamily TabItemFontFamily
	{
		get
		{
			return _tabItemFontFamily;
		}
		set
		{
			if (_tabItemFontFamily != value)
			{
				_tabItemFontFamily = value;
				FontFamily = _tabItemFontFamily;
				if (this.IsInDesignMode() && XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("FontFamily", string.Empty, _tabItemFontFamily.ToString());
				}
			}
		}
	}

	public bool IsShowTabHeader
	{
		get
		{
			return (bool)GetValue(IsShowTabHeaderProperty);
		}
		set
		{
			SetValue(IsShowTabHeaderProperty, value);
		}
	}

	public Thickness TabMargin
	{
		get
		{
			return (Thickness)GetValue(TabMarginProperty);
		}
		set
		{
			SetValue(TabMarginProperty, value);
		}
	}

	public XamlObject XamlObject { get; set; }

	[ShowInPropertyGrid("Size", "Layout", false, true, null, 99, 99, true)]
	[ReadOnlyCondition(typeof(SizeReadOnlyCondition))]
	public System.Windows.Size Size
	{
		get
		{
			if (_size.Width != ActualWidth || _size.Height != ActualHeight)
			{
				_size.Width = ActualWidth;
				_size.Height = ActualHeight;
			}
			return _size;
		}
		set
		{
			if (!(_size == value))
			{
				_size = value;
				Width = _size.Width;
				Height = _size.Height;
			}
		}
	}

	public System.Windows.Media.Brush TabItemBackground
	{
		get
		{
			return (System.Windows.Media.Brush)GetValue(TabItemBackgroundProperty);
		}
		set
		{
			SetValue(TabItemBackgroundProperty, value);
		}
	}

	public System.Windows.Media.Brush TabItemSelectedBackground
	{
		get
		{
			return (System.Windows.Media.Brush)GetValue(TabItemSelectedBackgroundProperty);
		}
		set
		{
			SetValue(TabItemSelectedBackgroundProperty, value);
		}
	}

	public ExpandableCollection<TabColumnItem> TabColumns
	{
		get
		{
			return _TabColumns;
		}
		set
		{
			_TabColumns = value;
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "DataSourceInfo", PropertyNameA = "ItemCount", DisplayNameA = "ItemCount", SortNumberA = 0)]
	[MinMaxValidationRule(1.0, 10.0)]
	[PropertyValueChangedIgnore]
	[ChangeGroupCommitIgnore]
	public int ItemCount
	{
		get
		{
			return Items.Count;
		}
		set
		{
			if (TabColumns.Count != value)
			{
				if (this.IsInDesignMode())
				{
					BuildTab(value, TabColumns.Count);
				}
				OnPropertyChanged("ItemCount");
			}
		}
	}

	[CustomEditor(typeof(CellAlignEditor))]
	[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "CellAlign", DisplayNameA = "Lang_Align", SortNumberA = 3)]
	public string CellAlign
	{
		get
		{
			return (string)GetValue(BaseControl.CellAlignProperty);
		}
		set
		{
			SetValue(BaseControl.CellAlignProperty, value);
		}
	}

	public bool IsOperatorEnabled => CodeManager.Instance.GetLoginUser() != AccessUser.Operator || !(ConfigurationHelper.GetConfig("IsOperatorEnabled") == "0");

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	static Tab()
	{
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(Tab), new PropertyMetadata(true));
		IsShowTabHeaderProperty = DependencyProperty.Register("IsShowTabHeader", typeof(bool), typeof(Tab), new PropertyMetadata(true));
		TabMarginProperty = DependencyProperty.Register("TabMargin", typeof(Thickness), typeof(Tab), new PropertyMetadata(new Thickness(0.0)));
		TabItemBackgroundProperty = DependencyProperty.Register("TabItemBackground", typeof(System.Windows.Media.Brush), typeof(Tab), new PropertyMetadata(new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte.MaxValue, 71, 72, 77))));
		TabItemSelectedBackgroundProperty = DependencyProperty.Register("TabItemSelectedBackground", typeof(System.Windows.Media.Brush), typeof(Tab), new PropertyMetadata(new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte.MaxValue, 96, 96, 102))));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(Tab));
	}

	public Tab()
	{
		Loaded += Tab_Loaded;
		ItemContainerGenerator.StatusChanged += ItemContainerGenerator_StatusChanged;
		BhObjA = new SetPropertyBehavior((IXamlObjectOwner)(object)this);
		SetAutoStrechADefaultValue();
	}

	public void InitTabItem()
	{
		if (TabColumns == null || TabColumns.Count == 0)
		{
			BuildTab(2, 0, isCommit: false);
			OnPropertyChanged("ItemCount");
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_itemsHolder = GetTemplateChild("PART_ItemsHolder") as Panel;
		UpdateSelectedItem();
	}

	private void ItemContainerGenerator_StatusChanged(object sender, EventArgs e)
	{
		if (ItemContainerGenerator.Status == GeneratorStatus.ContainersGenerated)
		{
			ItemContainerGenerator.StatusChanged -= ItemContainerGenerator_StatusChanged;
			UpdateSelectedItem();
		}
	}

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnItemsChanged(e);
		if (_itemsHolder == null)
		{
			return;
		}
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Reset:
			_itemsHolder.Children.Clear();
			if (Items.Count > 0)
			{
				SelectedItem = Items[0];
				UpdateSelectedItem();
			}
			break;
		case NotifyCollectionChangedAction.Add:
		case NotifyCollectionChangedAction.Remove:
			if (e.NewItems != null && _deletedObject != null)
			{
				foreach (object newItem in e.NewItems)
				{
					if (_deletedObject == newItem)
					{
						ContentPresenter contentPresenter = FindChildContentPresenter(_deletedObject);
						if (contentPresenter != null)
						{
							int index = _itemsHolder.Children.IndexOf(contentPresenter);
							(_itemsHolder.Children[index] as ContentPresenter).Tag = ((newItem is TabItem) ? newItem : ItemContainerGenerator.ContainerFromItem(newItem));
						}
						_deletedObject = null;
					}
				}
			}
			if (e.OldItems != null)
			{
				foreach (object oldItem in e.OldItems)
				{
					_deletedObject = oldItem;
					Dispatcher.BeginInvoke(DispatcherPriority.DataBind, (Action)(() =>
					{
						if (_deletedObject != null)
						{
							ContentPresenter contentPresenter2 = FindChildContentPresenter(_deletedObject);
							if (contentPresenter2 != null)
							{
								_itemsHolder.Children.Remove(contentPresenter2);
							}
						}
					}));
				}
			}
			UpdateSelectedItem();
			break;
		case NotifyCollectionChangedAction.Replace:
			throw new NotImplementedException("Replace not implemented yet");
		case NotifyCollectionChangedAction.Move:
			break;
		}
	}

	protected override void OnSelectionChanged(SelectionChangedEventArgs e)
	{
		base.OnSelectionChanged(e);
		UpdateSelectedItem();
	}

	private void UpdateSelectedItem()
	{
		if (_itemsHolder == null)
		{
			return;
		}
		TabItem selectedTabItem = GetSelectedTabItem();
		if (selectedTabItem != null)
		{
			CreateChildContentPresenter(selectedTabItem);
		}
		foreach (ContentPresenter child in _itemsHolder.Children)
		{
			child.Visibility = ((!(child.Tag as TabItem).IsSelected) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private ContentPresenter CreateChildContentPresenter(object item)
	{
		if (item == null)
		{
			return null;
		}
		ContentPresenter contentPresenter = FindChildContentPresenter(item);
		if (contentPresenter != null)
		{
			return contentPresenter;
		}
		if (_itemsHolder == null)
		{
			return null;
		}
		contentPresenter = new ContentPresenter();
		contentPresenter.Content = ((item is TabItem) ? (item as TabItem).Content : item);
		contentPresenter.ContentTemplate = SelectedContentTemplate;
		contentPresenter.ContentTemplateSelector = SelectedContentTemplateSelector;
		contentPresenter.ContentStringFormat = SelectedContentStringFormat;
		contentPresenter.Visibility = Visibility.Hidden;
		contentPresenter.Tag = ((item is TabItem) ? item : ItemContainerGenerator.ContainerFromItem(item));
		_itemsHolder.Children.Add(contentPresenter);
		return contentPresenter;
	}

	private ContentPresenter FindChildContentPresenter(object data)
	{
		if (data is TabItem)
		{
			data = (data as TabItem).Content;
		}
		if (data == null)
		{
			return null;
		}
		if (_itemsHolder == null)
		{
			return null;
		}
		foreach (ContentPresenter child in _itemsHolder.Children)
		{
			if (child.Content == data)
			{
				return child;
			}
		}
		return null;
	}

	protected TabItem GetSelectedTabItem()
	{
		object selectedItem = SelectedItem;
		if (selectedItem == null)
		{
			return null;
		}
		if (_deletedObject == selectedItem)
		{
		}
		TabItem tabItem = selectedItem as TabItem;
		if (tabItem == null)
		{
			tabItem = ItemContainerGenerator.ContainerFromIndex(SelectedIndex) as TabItem;
		}
		return tabItem;
	}

	private void Tab_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!_bInit)
			{
				return;
			}
			_bInit = false;
			if (this.IsInDesignMode())
			{
				XamlObject.CanBeContained = false;
				if (TabColumns != null && TabColumns.Count == 0 && XamlObject != null && XamlObject.Instance != null && XamlObject.Instance is Tab && (XamlObject.Instance as Tab).Items.Count > 0)
				{
					foreach (object item in (IEnumerable)Items)
					{
						if (item is TabColumnItem tabColumnItem)
						{
							tabColumnItem.Header = tabColumnItem.TabItemName;
							TabColumns.Add(tabColumnItem);
						}
					}
				}
				DesignItemA.PropertyChanged += DesignItemA_PropertyChanged;
			}
			foreach (object item2 in (IEnumerable)Items)
			{
				CreateChildContentPresenter(item2);
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void DesignItemA_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "Items") || DesignItemA == null)
		{
			return;
		}
		SetTabItemCount();
		foreach (object item in (IEnumerable)Items)
		{
			if (item is TabColumnItem tabColumnItem)
			{
				tabColumnItem.Header = tabColumnItem.TabItemName;
			}
		}
	}

	public void AutoStrech(int nColSpan, int nRowSpan)
	{
		CommonMethod.AutoStrech(nColSpan, nRowSpan, Parent, DesignItemA, BhObjA, RowSpan, ColumnSpan);
	}

	public void CancelAutoStrech()
	{
		BhObjA?.CancelAutoStrech();
	}

	bool IControlMethodEnable.IsMethodEnable()
	{
		return Items.Count > 0;
	}

	public void SelectTabItem(int nIndex)
	{
		if (nIndex >= 0 && nIndex < Items.Count)
		{
			SelectedIndex = nIndex;
		}
	}

	public void SelecteNextTabItem()
	{
		int selectedIndex = SelectedIndex;
		int num = ++selectedIndex;
		if (num < Items.Count)
		{
			SelectedIndex = num;
		}
	}

	public void SelectePreviewTabItem()
	{
		int selectedIndex = SelectedIndex;
		int num = --selectedIndex;
		if (num >= 0)
		{
			SelectedIndex = num;
		}
	}

	public void SetTabItemCount()
	{
		OnPropertyChanged("ItemCount");
	}

	private void BuildTab(int num, int oldNum, bool isCommit = true)
	{
		if ((long)num > 10L)
		{
			return;
		}
		XamlDocument ownerDocument = XamlObject.OwnerDocument;
		object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
		IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
		DesignItem designItem = val.GetDesignItem((object)this);
		if (designItem == null)
		{
			return;
		}
		if (oldNum < num)
		{
			ExpandableCollection<TabColumnItem> expandableCollection = TabColumns;
			if (expandableCollection == null)
			{
				expandableCollection = new ExpandableCollection<TabColumnItem>();
			}
			if (!this.IsInDesignMode() || XamlObject == null)
			{
				return;
			}
			ChangeGroup val2 = null;
			if (isCommit)
			{
				val2 = designItem.OpenGroup("Add Tab Items");
			}
			try
			{
				for (int i = oldNum; i < num; i++)
				{
					TabColumnItem tabColumnItem = new TabColumnItem();
					DesignItem val3 = val.RegisterComponentForDesigner((object)tabColumnItem);
					((ICollection<DesignItem>)designItem.ContentProperty.CollectionElements).Add(val3);
					designItem.Services.Component.SetDefaultPropertyValues(val3);
					designItem.Services.ExtensionManager.ApplyDefaultInitializers(val3);
					tabColumnItem.TabItemName = "TabItem" + i;
					expandableCollection.Add(tabColumnItem);
				}
				return;
			}
			catch (Exception)
			{
				if (isCommit && val2 != null)
				{
					val2.Abort();
				}
				return;
			}
			finally
			{
				if (isCommit && val2 != null)
				{
					val2.Commit();
				}
			}
		}
		if (oldNum <= num)
		{
			return;
		}
		ExpandableCollection<TabColumnItem> expandableCollection2 = TabColumns;
		if (expandableCollection2 == null)
		{
			expandableCollection2 = new ExpandableCollection<TabColumnItem>();
		}
		if (!this.IsInDesignMode() || XamlObject == null)
		{
			return;
		}
		ChangeGroup val4 = null;
		if (isCommit)
		{
			val4 = designItem.OpenGroup("Delete Tab Items");
		}
		try
		{
			for (int num2 = oldNum - 1; num2 >= num; num2--)
			{
				DesignItem designItem2 = val.GetDesignItem((object)expandableCollection2[num2]);
				ModelTools.DeleteComponents((ICollection<DesignItem>)new DesignItem[1] { designItem2 }, true);
			}
		}
		catch (Exception)
		{
			if (isCommit && val4 != null)
			{
				val4.Abort();
			}
		}
		finally
		{
			if (isCommit && val4 != null)
			{
				val4.Commit();
			}
		}
	}

	protected void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		OnPropertyChanged("Size");
	}

	private System.Drawing.FontStyle GetFontStyle()
	{
		System.Drawing.FontStyle fontStyle = System.Drawing.FontStyle.Regular;
		if (FontWeight == FontWeights.Bold)
		{
			fontStyle = System.Drawing.FontStyle.Bold;
		}
		if (FontStyle == FontStyles.Italic)
		{
			fontStyle |= System.Drawing.FontStyle.Italic;
		}
		return fontStyle;
	}

	protected void SetAutoStrechADefaultValue()
	{
		if (string.IsNullOrWhiteSpace(GetValueFromXaml("AutoStrechA")))
		{
			SetCurrentValue(BaseControl.AutoStrechAProperty, true);
		}
	}

	protected string GetValueFromXaml(string property)
	{
		if (!this.IsInDesignMode() || XamlObject == null)
		{
			return string.Empty;
		}
		return XamlObject.XmlElement.GetAttribute(property);
	}
}
