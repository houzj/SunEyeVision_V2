using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.FrontendUI.Wpf.Helper;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Utility;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

[TypeConverter(typeof(ExpandableObjectConverter))]
public class TabColumnItem : TabItem, INotifyPropertyChanged, IDisposable, INotifyPropertyChanging, ICustomTypeDescriptor, IXamlObjectOwner
{
	public class ColumnArg : EventArgs
	{
		public object Value { get; private set; }

		public ColumnArg(object value)
		{
			Value = value;
		}
	}

	private static readonly string[] _propertyFilters = new string[1] { "TabItemName" };

	private bool _mdispose;

	private const int MaxLen = 28;

	private string _tabItemname = Guid.NewGuid().ToString("N");

	private static readonly char[] InvalidChar = new char[9] { '^', '(', ')', '.', '/', '[', ']', '{', '}' };

	private const string NamePattern = "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$";

	private Brush _tabItemForeground;

	private Brush _tabItemBackground;

	private Brush _tabItemBorderBrush;

	private double _tabItemFontSize;

	private FontWeight _tabItemFontWeight;

	private FontStyle _tabItemFontStyle;

	private FontFamily _tabItemFontFamily;

	private static PropertyDescriptorCollection _properties;

	public XamlObject XamlObject { get; set; }

	[Browsable(false)]
	public new string Name => Header.ToString();

	[Browsable(false)]
	public string TabItemName
	{
		get
		{
			return _tabItemname;
		}
		set
		{
			if (_tabItemname == value || string.IsNullOrEmpty(value))
			{
				return;
			}
			if (value.Length > 28)
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
				return;
			}
			if (!Regex.IsMatch(value, "^[\\u4e00-\\u9fa5_a-zA-Z0-9]+$"))
			{
				SevMessageBox.Show("Lang_ParamErr", "Lang_IlgChar", MessageIcons.Error, isTranslate: true);
				return;
			}
			_tabItemname = value;
			Header = value;
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(""));
			}
			if (XamlObject != null)
			{
				XamlObject.XmlElement.SetAttribute("TabItemName", string.Empty, _tabItemname);
			}
		}
	}

	public Brush TabItemForeground
	{
		get
		{
			return _tabItemForeground;
		}
		set
		{
			if (_tabItemForeground != value)
			{
				_tabItemForeground = value;
				Foreground = _tabItemForeground;
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("TabItemForeground", string.Empty, _tabItemForeground.ToString());
				}
			}
		}
	}

	public Brush TabItemBackground
	{
		get
		{
			return _tabItemBackground;
		}
		set
		{
			if (_tabItemBackground != value)
			{
				_tabItemBackground = value;
				Background = _tabItemBackground;
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("Background", string.Empty, _tabItemBackground.ToString());
				}
			}
		}
	}

	public Brush TabItemBorderBrush
	{
		get
		{
			return _tabItemBorderBrush;
		}
		set
		{
			if (_tabItemBorderBrush != value)
			{
				_tabItemBorderBrush = value;
				BorderBrush = _tabItemBorderBrush;
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("BorderBrush", string.Empty, _tabItemBorderBrush.ToString());
				}
			}
		}
	}

	public double TabItemFontSize
	{
		get
		{
			return _tabItemFontSize;
		}
		set
		{
			if (_tabItemFontSize != value)
			{
				_tabItemFontSize = value;
				FontSize = _tabItemFontSize;
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("FontSize", string.Empty, _tabItemFontSize.ToString());
				}
			}
		}
	}

	public FontWeight TabItemFontWeight
	{
		get
		{
			return _tabItemFontWeight;
		}
		set
		{
			if (!(_tabItemFontWeight == value))
			{
				_tabItemFontWeight = value;
				FontWeight = _tabItemFontWeight;
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("FontWeight", string.Empty, _tabItemFontWeight.ToString());
				}
			}
		}
	}

	public FontStyle TabItemFontStyle
	{
		get
		{
			return _tabItemFontStyle;
		}
		set
		{
			if (!(_tabItemFontStyle == value))
			{
				_tabItemFontStyle = value;
				FontStyle = _tabItemFontStyle;
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("FontStyle", string.Empty, _tabItemFontStyle.ToString());
				}
			}
		}
	}

	public FontFamily TabItemFontFamily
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
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("FontFamily", string.Empty, _tabItemFontFamily.ToString());
				}
			}
		}
	}

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	[field: NonSerialized]
	public event PropertyChangingEventHandler PropertyChanging;

	[field: NonSerialized]
	public event EventHandler<ColumnArg> ValueChanged;

	public void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}

	~TabColumnItem()
	{
		Dispose(dispose: false);
	}

	private void Dispose(bool dispose)
	{
		if (!_mdispose)
		{
			_mdispose = true;
			this.RemoveEvents();
		}
	}

	public override string ToString()
	{
		return "";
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
