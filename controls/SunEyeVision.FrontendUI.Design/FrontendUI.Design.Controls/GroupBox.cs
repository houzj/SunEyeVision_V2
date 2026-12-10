using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("组合框", "Layout")]
[ShowInGroupGrid("Layout", 1)]
[ShowInGroupGrid("Lang_Appearance", 2)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Margin", DisplayNameA = "Margin", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "CellAlign", DisplayNameA = "Lang_Align", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Title", DisplayNameA = "Title", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "HeaderBackground", DisplayNameA = "Lang_HeaderBackground", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderBrush", DisplayNameA = "BorderBrush", SortNumberA = 5)]
public class GroupBox : System.Windows.Controls.GroupBox, IXamlObjectOwner, IControlContainer, IDesignerBaseControl, IShowPropertyFilter, IFitSize, IAutoStretchBehavior, ISetPropertyBehaviorObj, INotifyPropertyChanged
{
	private Font _font;

	public static readonly DependencyProperty HeaderBackgroundProperty;

	public static readonly DependencyProperty FitSizeProperty;

	public static readonly DependencyProperty TitleProperty;

	private System.Windows.Size _size;

	private SetPropertyBehavior _bhObjA;

	private DesignItem _designItem;

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	[ShowInPropertyGrid("Lang_Type", "Lang_Identity", true, true, null, 99, 99, true, CategorySortNumberA = 0)]
	public string Type => this.GetContorlType();

	public System.Windows.Media.Brush HeaderBackground
	{
		get
		{
			return (System.Windows.Media.Brush)GetValue(HeaderBackgroundProperty);
		}
		set
		{
			SetValue(HeaderBackgroundProperty, value);
		}
	}

	[MaxLengthStringValidationRuleAttributes(0.0, 28.0, false, true, "")]
	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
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

	public XamlObject XamlObject { get; set; }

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

	static GroupBox()
	{
		HeaderBackgroundProperty = DependencyProperty.Register("HeaderBackground", typeof(System.Windows.Media.Brush), typeof(GroupBox), new PropertyMetadata(new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte.MaxValue, 96, 96, 102))));
		FitSizeProperty = DependencyProperty.Register("FitSize", typeof(bool), typeof(GroupBox), new PropertyMetadata(true));
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(GroupBox), new PropertyMetadata("GroupBox", OnTitleChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(GroupBox));
	}

	public GroupBox()
	{
		BhObjA = new SetPropertyBehavior((IXamlObjectOwner)(object)this);
		SetAutoStrechADefaultValue();
	}

	private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		(d as GroupBox).Header = e.NewValue.ToString();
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

	protected void OnPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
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
}
