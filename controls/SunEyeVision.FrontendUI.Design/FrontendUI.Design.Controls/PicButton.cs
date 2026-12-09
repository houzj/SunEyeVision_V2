using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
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

public class PicButton : Button, IXamlObjectOwner, IDesignerBaseControl, IShowPropertyFilter
{
	private bool _bInit = true;

	private static readonly string[] _propertyFilters;

	private string _strDataPath;

	private string _funcParameter;

	public static readonly DependencyProperty ImageDataProperty;

	private List<FuncInfo> _funcInfoLst;

	public static readonly DependencyProperty SizeProperty;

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

	public string FuncParameterA
	{
		get
		{
			return _funcParameter;
		}
		set
		{
			_funcParameter = value;
			XamlObject xamlObject = XamlObject;
			if (xamlObject != null)
			{
				xamlObject.XmlElement?.SetAttribute("FuncParameterA", string.Empty, _funcParameter);
			}
		}
	}

	[CustomEditor(typeof(ImageSourceEditor))]
	[ShowInPropertyGrid("图像", "Lang_Appearance", false, true, null, 99, 99, true)]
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

	[CustomEditor(typeof(MethodDataSouceEditor))]
	[XMALIgnore]
	[ShowInPropertyGrid("数据源", "数据源", false, true, null, 99, 99, true)]
	public List<FuncInfo> MBindingPath
	{
		get
		{
			return _funcInfoLst;
		}
		set
		{
			if (_funcInfoLst == value)
			{
				return;
			}
			_funcInfoLst = value;
			if (this.IsInDesignMode())
			{
				if (value != null)
				{
					DataPathA = SingletonBase<MethodParseHelper>.Instance.GetDataPath(_funcInfoLst);
					FuncParameterA = SingletonBase<MethodParseHelper>.Instance.GetParameter(_funcInfoLst);
				}
				else
				{
					DataPathA = "";
					FuncParameterA = "";
				}
				if (XamlObject != null)
				{
					XamlObject.XmlElement.SetAttribute("DataPathA", string.Empty, DataPathA);
				}
			}
		}
	}

	[ShowInPropertyGrid("类型", "标识", true, true, null, 99, 99, true)]
	public string Type => this.GetContorlType();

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

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

	static PicButton()
	{
		_propertyFilters = new string[5] { "Size", "Margin", "Background", "MBindingPath", "ImageData" };
		ImageDataProperty = DependencyProperty.Register("ImageData", typeof(string), typeof(PicButton), new PropertyMetadata((object)null));
		SizeProperty = DependencyProperty.Register("Size", typeof(Size), typeof(PicButton), new PropertyMetadata(new Size(0.0, 0.0), SizePropertyChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(PicButton));
	}

	public PicButton()
	{
		Loaded += OnLoaded;
		ShowPropertyLstA.Add(new FilterProperty("Margin", "Margin", "Layout"));
		ShowPropertyLstA.Add(new FilterProperty("Background", "Background", "Lang_Appearance"));
	}

	protected void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (_bInit)
		{
			MBindingPath = SingletonBase<MethodParseHelper>.Instance.GetFuncInfoList(DataPathA, FuncParameterA);
			_bInit = false;
		}
	}

	private static void SizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SizeChangeHelper.SizeChanged(d, (Size)e.NewValue);
	}
}
