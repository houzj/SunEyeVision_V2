using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("图片", "其他", IndexGroup = 1)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Margin", DisplayNameA = "Margin", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "CellAlign", DisplayNameA = "Lang_Align", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderBrush", DisplayNameA = "BorderBrush", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderThickness", DisplayNameA = "BorderThickness", SortNumberA = 2)]
[MinMaxThicknessValidationRule(0.0, 10000.0, PropertyName = "BorderThickness")]
public class PicBox : ContentControl, IXamlObjectOwner, IDesignerBaseControl, IShowPropertyFilter, IAutoStretchBehavior, ISetPropertyBehaviorObj, INotifyPropertyChanged
{
	private Size _size;

	public static readonly DependencyProperty StretchProperty;

	public static readonly DependencyProperty ImageDataProperty;

	public static readonly DependencyProperty FitSizeProperty;

	public static readonly DependencyProperty TextSourceProperty;

	public static readonly DependencyProperty UserCostomerProperty;

	private SetPropertyBehavior _bhObjA;

	private DesignItem _designItem;

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	public XamlObject XamlObject { get; set; }

	[ReadOnlyCondition(typeof(SizeReadOnlyCondition))]
	public Size Size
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

	[ShowInPropertyGrid("Lang_Type", "Lang_Identity", true, true, null, 99, 99, true, CategorySortNumberA = 0)]
	public string Type => this.GetContorlType();

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "Stretch", DisplayNameA = "Stretch", SortNumberA = 1)]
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

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "ImageData", DisplayNameA = "ImageData", SortNumberA = 0)]
	[CustomEditor(typeof(ImageSourceEditor))]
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
			}
			return _designItem;
		}
		set
		{
			_designItem = value;
		}
	}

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
				else if (BhObjA.DesignItemA == null)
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
				else if (BhObjA.DesignItemA == null)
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

	[CustomEditor(typeof(CellAlignEditor))]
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

	public event PropertyChangedEventHandler PropertyChanged;

	static PicBox()
	{
		StretchProperty = DependencyProperty.Register("Stretch", typeof(Stretch), typeof(PicBox), new PropertyMetadata(Stretch.Uniform));
		ImageDataProperty = DependencyProperty.Register("ImageData", typeof(string), typeof(PicBox), new PropertyMetadata(null, OnImageDataChangedCallBack));
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(PicBox), new PropertyMetadata(true));
		TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(PicBox), new PropertyMetadata(null, OnDataSourceChanged));
		UserCostomerProperty = DependencyProperty.Register("UserCostomer", typeof(string), typeof(PicBox), new PropertyMetadata(""));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(PicBox), new FrameworkPropertyMetadata(typeof(PicBox)));
	}

	public PicBox()
	{
		BhObjA = new SetPropertyBehavior((IXamlObjectOwner)(object)this);
		SetAutoStrechADefaultValue();
	}

	private static void OnImageDataChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PicBox picBox = (PicBox)d;
		if (e.NewValue != null)
		{
			picBox.SetValueToXaml("ImageData", e.NewValue.ToString());
		}
	}

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PicBox picBox = (PicBox)d;
		object newValue = e.NewValue;
		if (newValue != null)
		{
			picBox.ImageData = newValue.ToString();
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
}
