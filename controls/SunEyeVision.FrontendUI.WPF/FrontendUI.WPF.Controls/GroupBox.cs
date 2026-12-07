using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.FrontendUI.WPF.Editors;
using SunEyeVision.FrontendUI.WPF.Extension;
using SunEyeVision.FrontendUI.WPF.Helper;
using ICSharpCode.WpfDesign.Designer.PropertyGrid;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public class GroupBox : System.Windows.Controls.GroupBox, ICustomTypeDescriptor, IXamlObjectOwner, IFitSize
{
	private System.Windows.Size _size = System.Windows.Size.Empty;

	private static readonly string[] _propertyFilters;

	private PropertyDescriptorCollection _properties;

	private Font _font;

	public static readonly DependencyProperty FitSizeProperty;

	private bool _IsNeedLoadOrUnLoad = true;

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

	public XamlObject XamlObject { get; set; }

	public System.Windows.Size Size
	{
		get
		{
			if (_size == System.Windows.Size.Empty)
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
			FontSize = _font.Size;
			FontWeight = (_font.Bold ? FontWeights.Bold : FontWeights.Normal);
			FontStyle = (_font.Italic ? FontStyles.Italic : FontStyles.Normal);
			FontFamily = new System.Windows.Media.FontFamily(_font.FontFamily.Name);
		}
	}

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

	static GroupBox()
	{
		_propertyFilters = new string[8] { "Size", "Background", "Foreground", "Margin", "Header", "Font", "BorderBrush", "FitSize" };
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(GroupBox), new PropertyMetadata(true));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(GroupBox));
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
