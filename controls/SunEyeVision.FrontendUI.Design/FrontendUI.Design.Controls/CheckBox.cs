using System.Collections.Generic;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Convert;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class CheckBox : System.Windows.Controls.CheckBox, IDataSourceType, IXamlObjectOwner, IShowPropertyFilter, IDesignerBaseControl, IUIDegisnCheckDataSouce
{
	private Border _dattaSourceBorder = null;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty SelectedColorProperty;

	private PropInfo _propInfo;

	public static readonly DependencyProperty SizeProperty;

	private Font _font;

	private string _strDataPath;

	public string ValueType { get; } = "bool";

	[ShowInPropertyGrid("类型", "标识", true, true, null, 99, 99, true)]
	public string Type => this.GetContorlType();

	[ShowInPropertyGrid("文本", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	[ShowInPropertyGrid("选中颜色", "Lang_Appearance", false, true, null, 99, 99, true)]
	public System.Windows.Media.Brush SelectedColor
	{
		get
		{
			return (System.Windows.Media.Brush)GetValue(SelectedColorProperty);
		}
		set
		{
			SetValue(SelectedColorProperty, value);
		}
	}

	[CustomEditor(typeof(DataSourceEditor))]
	[ShowInPropertyGrid("数据源", "数据源", false, false, null, 99, 99, true)]
	public PropInfo MBindingPath
	{
		get
		{
			return _propInfo;
		}
		set
		{
			if (_propInfo != value)
			{
				if (_propInfo != null)
				{
					BindingOperations.ClearBinding(this, ToggleButton.IsCheckedProperty);
				}
				_propInfo = value;
				if (_propInfo != null)
				{
					SetBinding(ToggleButton.IsCheckedProperty, new Binding(_propInfo.TA.Name)
					{
						Source = _propInfo.OwnerObjA,
						Mode = BindingMode.TwoWay,
						Converter = new ValueConverter(),
						ConverterParameter = _propInfo.ValueDisplayNameA
					});
				}
				if (this.IsInDesignMode())
				{
					if (value != null)
					{
						DataPathA = value.DataPathA;
					}
					else
					{
						DataPathA = "";
					}
					if (XamlObject != null)
					{
						XamlObject.XmlElement.SetAttribute("DataPathA", string.Empty, DataPathA);
					}
				}
			}
			updateDataSourceBorder(value);
		}
	}

	[ShowInPropertyGrid("尺寸", "Layout", false, true, null, 99, 99, true)]
	[ReadOnlyCondition(typeof(SizeReadOnlyCondition))]
	public System.Windows.Size Size
	{
		get
		{
			return (System.Windows.Size)GetValue(SizeProperty);
		}
		set
		{
			SetValue(SizeProperty, value);
		}
	}

	[ShowInPropertyGrid("字体", "Lang_Appearance", false, true, null, 99, 99, true)]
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

	public XamlObject XamlObject { get; set; }

	public string DataPathA
	{
		get
		{
			return _strDataPath;
		}
		set
		{
			_strDataPath = value;
		}
	}

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	static CheckBox()
	{
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(CheckBox), new PropertyMetadata("text"));
		SelectedColorProperty = DependencyProperty.Register("SelectedColor", typeof(System.Windows.Media.Brush), typeof(CheckBox), new PropertyMetadata(new SolidColorBrush(System.Windows.Media.Color.FromArgb(byte.MaxValue, 247, 105, 0))));
		SizeProperty = DependencyProperty.Register("Size", typeof(System.Windows.Size), typeof(CheckBox), new PropertyMetadata(new System.Windows.Size(0.0, 0.0), SizePropertyChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(CheckBox));
	}

	public CheckBox()
	{
		ShowPropertyLstA.Clear();
		ShowPropertyLstA.Add(new FilterProperty("Margin", "位置", "Layout"));
		Loaded += OnLoaded;
		IsVisibleChanged += CheckBox_IsVisibleChanged;
		if (!this.IsInDesignMode())
		{
			SingletonBase<PermissionControlHepler>.Instance.OnPermissionControl(this);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		_dattaSourceBorder = (Border)template.FindName("DataSourceBorder", this);
	}

	public void CheckDataSouce()
	{
		MBindingPath = SingletonBase<DesignerDataSourceHelper>.Instance.GetPropInfoByDataPath(DataPathA);
	}

	private void CheckBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (_propInfo != null)
		{
			object value = _propInfo.GetValue();
			if (value != null && IsChecked != (bool)value)
			{
				IsChecked = (bool)value;
			}
		}
	}

	private static void SizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SizeChangeHelper.SizeChanged(d, (System.Windows.Size)e.NewValue);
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

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Size = sizeInfo.NewSize;
		if (this.IsInDesignMode() && XamlObject != null)
		{
			XamlObject.XmlElement.SetAttribute("Size", string.Empty, Size.ToString());
		}
	}

	protected void OnLoaded(object sender, RoutedEventArgs e)
	{
		MBindingPath = SingletonBase<DesignerDataSourceHelper>.Instance.GetPropInfoByDataPath(DataPathA);
		if (MBindingPath != null)
		{
			IsChecked = (bool?)MBindingPath.GetValue();
		}
	}

	private void updateDataSourceBorder(object dataSource)
	{
		Application.Current.Dispatcher.Invoke(() =>
		{
			if (dataSource == null)
			{
				if (_dattaSourceBorder != null)
				{
					_dattaSourceBorder.BorderBrush = System.Windows.Media.Brushes.Red;
					_dattaSourceBorder.BorderThickness = new Thickness(1.0);
				}
				if (!string.IsNullOrEmpty(DataPathA))
				{
					ToolTip = "数据源丢失";
				}
				else
				{
					ToolTip = "没有配置数据源";
				}
			}
			else
			{
				if (_dattaSourceBorder != null)
				{
					_dattaSourceBorder.BorderBrush = System.Windows.Media.Brushes.Red;
					_dattaSourceBorder.BorderThickness = new Thickness(0.0);
				}
				ToolTip = null;
			}
		});
	}
}
