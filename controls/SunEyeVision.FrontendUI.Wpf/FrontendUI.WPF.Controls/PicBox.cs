using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.Wpf.Convert;
using SunEyeVision.FrontendUI.Wpf.Editors;
using SunEyeVision.FrontendUI.Wpf.Extension;
using SunEyeVision.FrontendUI.Wpf.Helper;
using ICSharpCode.WpfDesign.Designer.PropertyGrid;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Wpf.Controls;

public class PicBox : ContentControl, ICustomTypeDescriptor, IXamlObjectOwner, IFitSize
{
	private Size _size = Size.Empty;

	private static readonly string[] _propertyFilters;

	private PropertyDescriptorCollection _properties;

	public static readonly DependencyProperty FitSizeProperty;

	public static readonly DependencyProperty UserCostomerProperty;

	public static readonly DependencyProperty StretchProperty;

	public static readonly DependencyProperty ImageDataProperty;

	public static readonly DependencyProperty ImageDataBindingPathProperty;

	public static readonly DependencyProperty TextSourceProperty;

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

	public string UserCostomer
	{
		get
		{
			return (string)GetValue(UserCostomerProperty);
		}
		set
		{
			SetValue(UserCostomerProperty, value);
		}
	}

	public XamlObject XamlObject { get; set; }

	public Size Size
	{
		get
		{
			if (_size == Size.Empty)
			{
				_size = new Size((int)Width, (int)Height);
			}
			return _size;
		}
		set
		{
			Size size = BaseControl.GenrateRenderSize(value);
			Size size2 = _size;
			if (size2 == Size.Empty)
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
			_size = new Size((int)Width, (int)Height);
			SetValueToXaml("Width", Width);
			SetValueToXaml("Height", Height);
		}
	}

	public Stretch Stretch
	{
		get
		{
			return (Stretch)GetValue(StretchProperty);
		}
		set
		{
			SetValue(StretchProperty, value);
		}
	}

	[Editor(typeof(ImageDataBindingPathEditor), typeof(string))]
	[TypeConverter(typeof(BinaryConvert))]
	public string ImageData
	{
		get
		{
			return (string)GetValue(ImageDataProperty);
		}
		set
		{
			SetValue(ImageDataProperty, value);
		}
	}

	public string ImageDataBindingPath
	{
		get
		{
			return (string)GetValue(ImageDataBindingPathProperty);
		}
		set
		{
			SetValue(ImageDataBindingPathProperty, value);
		}
	}

	public object DataSource
	{
		get
		{
			return GetValue(TextSourceProperty);
		}
		set
		{
			SetValue(TextSourceProperty, value);
		}
	}

	static PicBox()
	{
		_propertyFilters = new string[8] { "Size", "Background", "Margin", "BorderBrush", "BorderThickness", "ImageData", "Stretch", "FitSize" };
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(PicBox), new PropertyMetadata(true));
		UserCostomerProperty = DependencyProperty.Register("UserCostomer", typeof(string), typeof(PicBox), new PropertyMetadata(""));
		StretchProperty = DependencyProperty.Register("Stretch", typeof(Stretch), typeof(PicBox), new PropertyMetadata(Stretch.Uniform));
		ImageDataProperty = DependencyProperty.Register("ImageData", typeof(string), typeof(PicBox), new PropertyMetadata((object)null));
		ImageDataBindingPathProperty = DependencyProperty.Register("ImageDataBindingPathProperty", typeof(string), typeof(PicBox), new PropertyMetadata((object)null));
		TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(PicBox), new PropertyMetadata(null, OnDataSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(PicBox));
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		_size = BaseControl.GenrateRenderSize(sizeInfo);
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

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PicBox picBox = (PicBox)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			picBox.ImageData = newValue.ToString();
		}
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
