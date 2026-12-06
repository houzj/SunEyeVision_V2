using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Serialization;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Wpf.Editors;
using SunEyeVision.FrontendUI.Wpf.Extension;
using SunEyeVision.FrontendUI.Wpf.Helper;
using SunEyeVision.FrontendUI.Wpf.Utility;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.PropertyGrid;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.User;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public class Tab : TabControl, INotifyPropertyChanged, ICustomTypeDescriptor, IXamlObjectOwner, IFitSize
{
	private bool _IsNeedLoadOrUnLoad = true;

	private DesignItem selectedItem;

	private System.Windows.Size _size = System.Windows.Size.Empty;

	private uint _itemCount = 0u;

	private static readonly string[] _propertyFilters;

	private PropertyDescriptorCollection _properties;

	private Font _font;

	private ExpandableCollection<TabColumnItem> _TabColumns = new ExpandableCollection<TabColumnItem>();

	private readonly uint _maxTabItemCount = 10u;

	public ulong _iTab_SelectionChangedTimes = 0uL;

	public static readonly DependencyProperty FitSizeProperty;

	private string _BindingPathTabControlSources;

	private ObservableCollection<EditTabItem> _EditTabItems = new ObservableCollection<EditTabItem>();

	public bool IsNeedLoadOrUnLoad
	{
		get
		{
			return _IsNeedLoadOrUnLoad;
		}
		set
		{
			_IsNeedLoadOrUnLoad = value;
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

	public string TabItemData { get; set; }

	public XamlObject XamlObject { get; set; }

	public System.Windows.Size Size
	{
		get
		{
			if (_size == System.Windows.Size.Empty && !double.IsNaN(Width) && !double.IsNaN(Height))
			{
				_size = new System.Windows.Size((int)Width, (int)Height);
			}
			return _size;
		}
		set
		{
			System.Windows.Size size = BaseControl.GenrateRenderSize(value);
			System.Windows.Size size2 = _size;
			if (size2 == System.Windows.Size.Empty)
			{
				Width = size.Width;
				Height = size.Height;
				return;
			}
			double num = Math.Abs(size.Width - size2.Width) / size2.Width;
			double num2 = Math.Abs(size.Height - size2.Height) / size2.Height;
			if (num == 0.0 && num2 > 0.0)
			{
				Height = size.Height;
			}
			else if (num > 0.0 && num2 == 0.0)
			{
				Width = size.Width;
			}
			else if (num > 0.0 && num2 > 0.0)
			{
				if (num > num2)
				{
					Width = size.Width;
					Height = size.Height;
				}
				else
				{
					Height = size.Height;
					Width = size.Width;
				}
			}
			_size = new System.Windows.Size((int)Width, (int)Height);
			SetValueToXaml("Width", Width);
			SetValueToXaml("Height", Height);
		}
	}

	[XmlIgnore]
	[Editor(typeof(TabControlSourcesEditor), typeof(string))]
	public string BindingPathTabControlSources
	{
		get
		{
			return _BindingPathTabControlSources;
		}
		set
		{
			_BindingPathTabControlSources = value;
		}
	}

	[XmlIgnore]
	public ObservableCollection<EditTabItem> EditTabItems
	{
		get
		{
			return _EditTabItems;
		}
		set
		{
			if (_EditTabItems != value)
			{
				_EditTabItems = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("EditTabItems"));
				}
			}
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
			if (_TabColumns != value)
			{
				_TabColumns = value;
			}
		}
	}

	public uint ItemCount
	{
		get
		{
			return _itemCount;
		}
		set
		{
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			if (_itemCount != value)
			{
				if (value > _maxTabItemCount || value <= 1)
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("ItemCount"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
				}
				else
				{
					ChangeTab(value);
					_itemCount = value;
					OnPropertyChanged("ItemCount");
				}
			}
		}
	}

	[Editor(typeof(FontStyleEditor), typeof(Font))]
	public Font Font
	{
		get
		{
			return _font ?? (_font = new Font(FontFamily.ToString(), (float)FontSize, GetFontStyle(), GraphicsUnit.Pixel));
		}
		set
		{
			if (_font != null)
			{
				_font.Dispose();
			}
			_font = value;
			foreach (TabColumnItem tabColumn in TabColumns)
			{
				tabColumn.TabItemFontSize = _font.Size;
				tabColumn.TabItemFontWeight = (_font.Bold ? FontWeights.Bold : FontWeights.Normal);
				tabColumn.TabItemFontStyle = (_font.Italic ? FontStyles.Italic : FontStyles.Normal);
				tabColumn.TabItemFontFamily = new System.Windows.Media.FontFamily(_font.FontFamily.Name);
			}
		}
	}

	public bool IsOperatorEnabled => CodeManager.Instance.GetLoginUser() != AccessUser.Operator || !(ConfigurationHelper.GetConfig("IsOperatorEnabled") == "0");

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	static Tab()
	{
		_propertyFilters = new string[6] { "Size", "Margin", "Font", "FitSize", "ItemCount", "BindingPathTabControlSources" };
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(Tab), new PropertyMetadata(true));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(Tab));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(TabColumnItem));
	}

	public Tab()
	{
		Initialized += Tab_Initialized;
		SelectionChanged += Tab_SelectionChanged;
		Loaded += Tab_Loaded;
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			if (IsNeedLoadOrUnLoad)
			{
				SetTabControlProperty(this, value: true);
				_iTab_SelectionChangedTimes = 0uL;
			}
		};
	}

	private void Tab_Initialized(object sender, EventArgs e)
	{
		try
		{
			_iTab_SelectionChangedTimes = 0uL;
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void Tab_Loaded(object sender, RoutedEventArgs e)
	{
		try
		{
			if (TabColumns != null && TabColumns.Count == 0 && XamlObject != null && XamlObject.Instance != null && XamlObject.Instance is Tab && (XamlObject.Instance as Tab).Items.Count > 0)
			{
				foreach (object item in (IEnumerable)(XamlObject.Instance as Tab).Items)
				{
					TabColumns.Add(item as TabColumnItem);
				}
				_itemCount = (uint)TabColumns.Count;
			}
			else if (ItemCount == 0)
			{
				_itemCount = 2u;
				BuildTab(_itemCount);
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void Tab_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender == null || e == null)
		{
			return;
		}
		if (e.Source == null || !(e.Source is Tab))
		{
			e.Handled = true;
			return;
		}
		_iTab_SelectionChangedTimes++;
		if (_iTab_SelectionChangedTimes != 2)
		{
			e.Handled = true;
			return;
		}
		SetTabControlProperty(e.Source as Tab, value: false);
		e.Handled = true;
	}

	private static void SetTabControlProperty(Tab tab, bool value)
	{
		if (tab == null)
		{
			return;
		}
		foreach (object item in (IEnumerable)tab.Items)
		{
			if (item != null && item is TabColumnItem)
			{
				TabColumnItem tabColumnItem = item as TabColumnItem;
				if (tabColumnItem.Content is Grid)
				{
					SetChildrenControlProperty((tabColumnItem.Content as Grid).Children, value);
				}
			}
		}
	}

	private static void SetGroupBoxProperty(GroupBox groupBox, bool value)
	{
		if (groupBox != null && groupBox.Content is Grid)
		{
			SetChildrenControlProperty((groupBox.Content as Grid).Children, value);
		}
	}

	private static void SetChildrenControlProperty(UIElementCollection Children, bool value)
	{
		if (Children == null)
		{
			return;
		}
		foreach (object Child in Children)
		{
			if (Child is BaseControl)
			{
				(Child as BaseControl).IsNeedLoadOrUnLoad = value;
			}
			else if (Child is Tab tab)
			{
				tab.IsNeedLoadOrUnLoad = value;
				SetTabControlProperty(tab, value);
			}
			else if (Child is GroupBox groupBox)
			{
				groupBox.IsNeedLoadOrUnLoad = value;
				SetGroupBoxProperty(groupBox, value);
			}
		}
	}

	private void BaseWorkStatusChanged(object sender, ImvsSdkDefine.IMVS_MODULE_WORK_STAUS workstatu)
	{
		Dispatcher.Invoke(() =>
		{
			if (selectedItem == null && XamlObject != null)
			{
				XamlDocument ownerDocument = XamlObject.OwnerDocument;
				object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
				IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
				DesignItem designItem = val.GetDesignItem((object)this);
				selectedItem = designItem;
			}
			if (selectedItem != null)
			{
				ItemCollection items = (selectedItem.View as Tab).Items;
				foreach (object item in (IEnumerable)items)
				{
					foreach (object child in ((item as TabColumnItem).Content as Grid).Children)
					{
					}
				}
			}
		});
	}

	private void ChangeTab(uint num)
	{
		if (num > _maxTabItemCount || num <= 1 || XamlObject == null)
		{
			return;
		}
		XamlDocument ownerDocument = XamlObject.OwnerDocument;
		object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
		IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
		DesignItem designItem = val.GetDesignItem((object)this);
		try
		{
			DesignItem val2 = designItem;
			if (val2 == null)
			{
				return;
			}
			if (num < _itemCount)
			{
				for (int i = 0; i < _itemCount - num; i++)
				{
					((IList<DesignItem>)val2.ContentProperty.CollectionElements).RemoveAt(((ICollection<DesignItem>)val2.ContentProperty.CollectionElements).Count - 1);
					TabColumns.RemoveAt(TabColumns.Count - 1);
				}
				return;
			}
			for (int j = 0; j < num - _itemCount; j++)
			{
				TabColumnItem tabColumnItem = new TabColumnItem();
				DesignItem val3 = val.RegisterComponentForDesigner((object)tabColumnItem);
				((ICollection<DesignItem>)val2.ContentProperty.CollectionElements).Add(val3);
				val2.Services.Component.SetDefaultPropertyValues(val3);
				val2.Services.ExtensionManager.ApplyDefaultInitializers(val3);
				tabColumnItem.TabItemName = "Tab" + (_itemCount + j);
				TabColumns.Add(tabColumnItem);
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void BuildTab(uint num)
	{
		if (num > _maxTabItemCount || num <= 1)
		{
			return;
		}
		ExpandableCollection<TabColumnItem> list = new ExpandableCollection<TabColumnItem>();
		if (XamlObject != null)
		{
			XamlDocument ownerDocument = XamlObject.OwnerDocument;
			object service = ownerDocument.ServiceProvider.GetService(typeof(IComponentService));
			IComponentService val = (IComponentService)((service is IComponentService) ? service : null);
			DesignItem designItem = val.GetDesignItem((object)this);
			try
			{
				DesignItem val2 = designItem;
				if (val2 != null)
				{
					((ICollection<DesignItem>)val2.ContentProperty.CollectionElements).Clear();
					for (int i = 0; i < num; i++)
					{
						TabColumnItem tabColumnItem = new TabColumnItem();
						DesignItem val3 = val.RegisterComponentForDesigner((object)tabColumnItem);
						((ICollection<DesignItem>)val2.ContentProperty.CollectionElements).Add(val3);
						val2.Services.Component.SetDefaultPropertyValues(val3);
						val2.Services.ExtensionManager.ApplyDefaultInitializers(val3);
						tabColumnItem.TabItemName = "Tab" + i;
						list.Add(tabColumnItem);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
		}
		Dispatcher.Invoke(() =>
		{
			TabColumns = list;
		});
	}

	public void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		_size = sizeInfo.NewSize;
		if (!this.IsInDesignMode() || XamlObject == null)
		{
			return;
		}
		XamlObject.XmlElement.SetAttribute("Size", string.Empty, _size.ToString());
		FrontendWindow frontendWindow = FrontendWindowInstanceHelper.GetFrontendWindow();
		if (frontendWindow == null)
		{
			return;
		}
		PropertyGridView propertyGrid = frontendWindow.GetPropertyGrid();
		if (propertyGrid != null)
		{
			IPropertyGrid propertyGrid2 = propertyGrid.PropertyGrid;
			if (propertyGrid2 != null)
			{
				propertyGrid2.Reload();
			}
		}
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

	protected void SetValueToXaml(string property, object value)
	{
		if (this.IsInDesignMode() && XamlObject != null)
		{
			if (value == null)
			{
				XamlObject.XmlElement.RemoveAttribute(property);
			}
			else
			{
				XamlObject.XmlElement.SetAttribute(property, string.Empty, value.ToString());
			}
		}
	}

	public AttributeCollection GetAttributes()
	{
		return TypeDescriptor.GetAttributes(GetType());
	}

	string ICustomTypeDescriptor.GetClassName()
	{
		return TypeDescriptor.GetClassName(GetType());
	}

	string ICustomTypeDescriptor.GetComponentName()
	{
		return TypeDescriptor.GetComponentName(GetType());
	}

	TypeConverter ICustomTypeDescriptor.GetConverter()
	{
		return TypeDescriptor.GetConverter(GetType());
	}

	EventDescriptor ICustomTypeDescriptor.GetDefaultEvent()
	{
		return TypeDescriptor.GetDefaultEvent(GetType());
	}

	PropertyDescriptor ICustomTypeDescriptor.GetDefaultProperty()
	{
		return TypeDescriptor.GetDefaultProperty(GetType());
	}

	object ICustomTypeDescriptor.GetEditor(Type editorBaseType)
	{
		return TypeDescriptor.GetEditor(GetType(), editorBaseType);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents(Attribute[] attributes)
	{
		return TypeDescriptor.GetEvents(GetType(), attributes);
	}

	EventDescriptorCollection ICustomTypeDescriptor.GetEvents()
	{
		return TypeDescriptor.GetEvents(GetType());
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties(Attribute[] attributes)
	{
		return OnGetProperties();
	}

	protected virtual PropertyDescriptorCollection OnGetProperties()
	{
		return _properties ?? (_properties = GetType().FilterProperties(_propertyFilters));
	}

	PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties()
	{
		return OnGetProperties();
	}

	object ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd)
	{
		return this;
	}
}
