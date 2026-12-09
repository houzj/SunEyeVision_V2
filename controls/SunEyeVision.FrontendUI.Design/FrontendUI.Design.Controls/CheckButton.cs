using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class CheckButton : System.Windows.Controls.CheckBox, IXamlObjectOwner, IDesignerBaseControl, IShowPropertyFilter
{
	public static readonly DependencyProperty CheckedImageDataProperty;

	public static readonly DependencyProperty UnCheckedImageDataProperty;

	public static readonly DependencyProperty StretchProperty;

	public static readonly DependencyProperty SizeProperty;

	private bool _bInit = true;

	private string _strCheckedFuncDataPath;

	private string _checkedFuncParameter;

	private List<FuncInfo> _checkedfuncInfoLst;

	private string _strUnCheckedFuncDataPath;

	private string _unCheckedFuncParameter;

	private List<FuncInfo> _unCheckedfuncInfoLst;

	[CustomEditor(typeof(ImageSourceEditor))]
	[ShowInPropertyGrid("选中时图片", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string CheckedImageData
	{
		get
		{
			return (string)GetValue(CheckedImageDataProperty);
		}
		set
		{
			SetValue(CheckedImageDataProperty, value);
		}
	}

	[CustomEditor(typeof(ImageSourceEditor))]
	[ShowInPropertyGrid("非选中时图片", "Lang_Appearance", false, true, null, 99, 99, true)]
	public string UnCheckedImageData
	{
		get
		{
			return (string)GetValue(UnCheckedImageDataProperty);
		}
		set
		{
			SetValue(UnCheckedImageDataProperty, value);
		}
	}

	[ShowInPropertyGrid("拉伸模式", "Lang_Appearance", false, true, null, 99, 99, true)]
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

	[ShowInPropertyGrid("尺寸", "Layout", false, true, null, 99, 99, true)]
	[ReadOnlyCondition(typeof(SizeReadOnlyCondition))]
	public Size Size
	{
		get
		{
			return (Size)GetValue(SizeProperty);
		}
		set
		{
			SetValue(SizeProperty, value);
		}
	}

	[ShowInPropertyGrid("类型", "标识", true, true, null, 99, 99, true)]
	public string Type => this.GetContorlType();

	public string CheckedFuncDataPathA
	{
		get
		{
			return _strCheckedFuncDataPath;
		}
		set
		{
			_strCheckedFuncDataPath = value;
		}
	}

	public string CheckedFuncParameterA
	{
		get
		{
			return _checkedFuncParameter;
		}
		set
		{
			_checkedFuncParameter = value;
			XamlObject xamlObject = XamlObject;
			if (xamlObject != null)
			{
				xamlObject.XmlElement?.SetAttribute("CheckedFuncParameterA", string.Empty, _checkedFuncParameter);
			}
		}
	}

	[CustomEditor(typeof(MethodDataSouceEditor))]
	[XMALIgnore]
	[ShowInPropertyGrid("选中方法", "数据源", false, true, null, 99, 99, true)]
	public List<FuncInfo> CheckedFuncInfoLst
	{
		get
		{
			return _checkedfuncInfoLst;
		}
		set
		{
			if (_checkedfuncInfoLst == value)
			{
				return;
			}
			_checkedfuncInfoLst = value;
			if (this.IsInDesignMode())
			{
				if (value != null)
				{
					CheckedFuncDataPathA = SingletonBase<MethodParseHelper>.Instance.GetDataPath(_checkedfuncInfoLst);
					CheckedFuncParameterA = SingletonBase<MethodParseHelper>.Instance.GetParameter(_checkedfuncInfoLst);
				}
				else
				{
					CheckedFuncDataPathA = "";
					CheckedFuncParameterA = "";
				}
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("CheckedFuncDataPathA", string.Empty, CheckedFuncDataPathA);
				}
			}
		}
	}

	public string UnCheckedFuncDataPathA
	{
		get
		{
			return _strUnCheckedFuncDataPath;
		}
		set
		{
			_strUnCheckedFuncDataPath = value;
		}
	}

	public string UnCheckedFuncParameterA
	{
		get
		{
			return _unCheckedFuncParameter;
		}
		set
		{
			_unCheckedFuncParameter = value;
			XamlObject xamlObject = XamlObject;
			if (xamlObject != null)
			{
				xamlObject.XmlElement?.SetAttribute("UnCheckedFuncParameterA", string.Empty, _unCheckedFuncParameter);
			}
		}
	}

	[CustomEditor(typeof(MethodDataSouceEditor))]
	[XMALIgnore]
	[ShowInPropertyGrid("非选中方法", "数据源", false, true, null, 99, 99, true)]
	public List<FuncInfo> UnCheckedFuncInfoLst
	{
		get
		{
			return _unCheckedfuncInfoLst;
		}
		set
		{
			if (_unCheckedfuncInfoLst == value)
			{
				return;
			}
			_unCheckedfuncInfoLst = value;
			if (this.IsInDesignMode())
			{
				if (value != null)
				{
					UnCheckedFuncDataPathA = SingletonBase<MethodParseHelper>.Instance.GetDataPath(_unCheckedfuncInfoLst);
					UnCheckedFuncParameterA = SingletonBase<MethodParseHelper>.Instance.GetParameter(_unCheckedfuncInfoLst);
				}
				else
				{
					UnCheckedFuncDataPathA = "";
					UnCheckedFuncParameterA = "";
				}
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("UnCheckedFuncDataPathA", string.Empty, UnCheckedFuncDataPathA);
				}
			}
		}
	}

	public XamlObject XamlObject { get; set; }

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	static CheckButton()
	{
		CheckedImageDataProperty = DependencyProperty.Register("CheckedImageData", typeof(string), typeof(CheckButton), new PropertyMetadata((object)null));
		UnCheckedImageDataProperty = DependencyProperty.Register("UnCheckedImageData", typeof(string), typeof(CheckButton), new PropertyMetadata((object)null));
		StretchProperty = DependencyProperty.Register("Stretch", typeof(Stretch), typeof(CheckButton), new PropertyMetadata(Stretch.Uniform));
		SizeProperty = DependencyProperty.Register("Size", typeof(Size), typeof(CheckButton), new PropertyMetadata(new Size(0.0, 0.0), SizePropertyChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(CheckButton));
	}

	public CheckButton()
	{
		Loaded += CheckButton_Loaded;
		ShowPropertyLstA.Clear();
		ShowPropertyLstA.Add(new FilterProperty("Margin", "位置", "Layout"));
		ShowPropertyLstA.Add(new FilterProperty("BorderThickness", "边框宽度", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("BorderBrush", "边框颜色", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("Background", "背景色", "Lang_Appearance"));
	}

	private static void SizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SizeChangeHelper.SizeChanged(d, (Size)e.NewValue);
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

	private void CheckButton_Loaded(object sender, RoutedEventArgs e)
	{
		_bInit = true;
		CheckedFuncInfoLst = SingletonBase<MethodParseHelper>.Instance.GetFuncInfoList(CheckedFuncDataPathA, CheckedFuncParameterA);
		UnCheckedFuncInfoLst = SingletonBase<MethodParseHelper>.Instance.GetFuncInfoList(UnCheckedFuncDataPathA, UnCheckedFuncParameterA);
		_bInit = false;
	}
}
