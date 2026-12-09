using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.FrontendUI.Design.ValidationRules;
using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class CustomControl : Border, IXamlObjectOwner, ISetPropertyBehaviorObj, IAutoStretchBehavior, IDesignerCustomControl, IAutoName, IShowPropertyFilter
{
	protected bool _bInit = true;

	protected bool _bLoaded = false;

	private DesignItem _designItem;

	private int _nRowSpan = 1;

	private int _nColSpan = 1;

	private string _strParameter;

	private SetPropertyBehavior _bhObjA;

	private bool _bAutoStrech = true;

	public static readonly DependencyProperty SizeProperty;

	protected ClassReflection _cr;

	private string _strDataPath;

	public List<FilterProperty> ShowPropertyLstA { get; set; } = new List<FilterProperty>();

	public List<FilterProperty> HidePropertyLstA { get; set; } = new List<FilterProperty>();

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

	[ShowInPropertyGrid("占用行数", "Layout", false, true, null, 99, 99, true)]
	[MinMaxValidationRule(1.0, 50.0)]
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

	[ShowInPropertyGrid("占用列数", "Layout", false, true, null, 99, 99, true)]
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

	[ShowInPropertyGrid("参数", "数据源", false, true, null, 99, 99, true)]
	public string ParameterA
	{
		get
		{
			return _strParameter;
		}
		set
		{
			if (_strParameter != value)
			{
				_strParameter = value;
				if (!_bInit && this.IsInDesignMode() && isHasOneParameterConstructor(MBindingPath.TypeA))
				{
					if (Child is IDesignerCustomControl designerCustomControl)
					{
						designerCustomControl?.Dispose();
					}
					UserControl userControl = Activator.CreateInstance(MBindingPath.TypeA, convertValue(ParameterA, getCtorParamTypeName(MBindingPath.TypeA))) as UserControl;
					userControl.Loaded += Us_Loaded;
					userControl.Margin = new Thickness(1.0);
					Child = userControl;
				}
			}
			if (this.IsInDesignMode())
			{
				XamlObject xamlObject = XamlObject;
				if (xamlObject != null)
				{
					xamlObject.XmlElement?.SetAttribute("ParameterA", string.Empty, _strParameter);
				}
			}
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

	[ShowInPropertyGrid("RunParam_AutoFill", "Layout", false, true, null, 99, 99, true)]
	public bool AutoStrechA
	{
		get
		{
			return _bAutoStrech;
		}
		set
		{
			if (_bAutoStrech == value)
			{
				return;
			}
			_bAutoStrech = value;
			if (_bAutoStrech)
			{
				if (this.IsInDesignMode())
				{
					this.DisablePropertyGridProperty("Size");
					AutoStrech(-1, -1);
				}
				BorderThickness = new Thickness(0.0);
			}
			else
			{
				if (this.IsInDesignMode())
				{
					this.EnalbePropertyGridProperty("Size");
					CancelAutoStrech();
				}
				BorderThickness = new Thickness(1.0);
			}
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
	public string Type => MBindingPath?.DisplayNameA;

	public virtual ClassReflection MBindingPath
	{
		get
		{
			return _cr;
		}
		set
		{
			if (_cr == value)
			{
				return;
			}
			_cr = value;
			UserControl userControl = null;
			if (value != null)
			{
				userControl = ((!isHasOneParameterConstructor(value.TypeA) || string.IsNullOrEmpty(ParameterA)) ? (Activator.CreateInstance(value.TypeA) as UserControl) : (Activator.CreateInstance(value.TypeA, convertValue(ParameterA, getCtorParamTypeName(value.TypeA))) as UserControl));
			}
			if (userControl != null)
			{
				userControl.Margin = new Thickness(1.0);
			}
			Child = userControl;
			if (this.IsInDesignMode())
			{
				if (userControl != null)
				{
					userControl.Loaded += Us_Loaded;
				}
				if (value != null)
				{
					DataPathA = value.TypeA.FullName;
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

	static CustomControl()
	{
		SizeProperty = DependencyProperty.Register("Size", typeof(Size), typeof(CustomControl), new PropertyMetadata(new Size(0.0, 0.0), SizePropertyChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(CustomControl));
	}

	public CustomControl()
	{
		Loaded += OnLoaded;
		BhObjA = new SetPropertyBehavior((IXamlObjectOwner)(object)this);
		ShowPropertyLstA.Add(new FilterProperty("Name", "名称", "标识", new NameValidationRule()));
		ShowPropertyLstA.Add(new FilterProperty("Margin", "位置", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("BorderThickness", "边框宽度", "Lang_Appearance"));
		ShowPropertyLstA.Add(new FilterProperty("BorderBrush", "边框颜色", "Lang_Appearance"));
	}

	public CustomControl(string strDataPath)
		: this()
	{
		DataPathA = strDataPath;
	}

	public virtual void ControlLoaded()
	{
		MBindingPath = SingletonBase<DesignerDataSourceHelper>.Instance.GetCustomControlCRByDataPath(DataPathA);
		if (this.IsInDesignMode() && XamlObject != null)
		{
			XamlObject.CanBeContained = false;
			DesignItem designItemA = DesignItemA;
			object obj;
			if (designItemA == null)
			{
				obj = null;
			}
			else
			{
				ServiceContainer services = designItemA.Services;
				obj = ((services != null) ? services.GetService(typeof(SunEyeVision.PropertyGrid.Controls.PropertyGrid)) : null);
			}
			if (obj is SunEyeVision.PropertyGrid.Controls.PropertyGrid propertyGrid && propertyGrid.SelectedObject == this)
			{
				propertyGrid.Refresh();
			}
		}
	}

	protected void OnLoaded(object sender, RoutedEventArgs e)
	{
		_bInit = true;
		if (!_bLoaded)
		{
			ControlLoaded();
			_bLoaded = true;
			if (this.IsInDesignMode() && string.IsNullOrEmpty(Name))
			{
				BhObjA?.AutoName();
			}
		}
		_bInit = false;
	}

	public void AutoStrech(int nColSpan, int nRowSpan)
	{
		CommonMethod.AutoStrech(nColSpan, nRowSpan, Parent, DesignItemA, BhObjA, RowSpan, ColumnSpan);
	}

	public void CancelAutoStrech()
	{
		BhObjA?.CancelAutoStrech();
	}

	private static void SizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SizeChangeHelper.SizeChanged(d, (Size)e.NewValue);
	}

	private void Us_Loaded(object sender, RoutedEventArgs e)
	{
		FrameworkElement frameworkElement = sender as FrameworkElement;
		frameworkElement.Loaded -= Us_Loaded;
		ShowInDesingerMode();
	}

	public void Dispose()
	{
		if (Child is IDesignerCustomControl designerCustomControl)
		{
			designerCustomControl?.Dispose();
		}
	}

	void IDesignerCustomControl.IsVisibleChanged(bool bIsVisible)
	{
		if (Child is IDesignerCustomControl designerCustomControl)
		{
			designerCustomControl?.IsVisibleChanged(bIsVisible);
		}
	}

	public void ShowInDesingerMode()
	{
		if (Child is IDesignerCustomControl designerCustomControl)
		{
			designerCustomControl?.ShowInDesingerMode();
		}
	}

	private bool isParamsValid(ParameterInfo[] p)
	{
		if (p.Length > 1)
		{
			return false;
		}
		if (p.Length == 1)
		{
			string name = p[0].ParameterType.Name;
			return p[0].ParameterType.IsValueType || name == "String";
		}
		return false;
	}

	private string getCtorParamTypeName(Type t)
	{
		ConstructorInfo[] constructors = t.GetConstructors();
		ConstructorInfo[] array = constructors;
		foreach (ConstructorInfo constructorInfo in array)
		{
			ParameterInfo[] parameters = constructorInfo.GetParameters();
			if (isParamsValid(parameters))
			{
				return parameters[0].ParameterType.Name;
			}
		}
		return "";
	}

	private bool isHasOneParameterConstructor(Type t)
	{
		ConstructorInfo[] constructors = t.GetConstructors();
		ConstructorInfo[] array = constructors;
		foreach (ConstructorInfo constructorInfo in array)
		{
			if (isParamsValid(constructorInfo.GetParameters()))
			{
				return true;
			}
		}
		return false;
	}

	private bool isNum(string strValue)
	{
		if (strValue == "True" || strValue == "False")
		{
			return true;
		}
		string pattern = "^-?\\d+$";
		string pattern2 = "^-?\\d+(\\.\\d+)?$";
		return Regex.IsMatch(strValue, pattern) || Regex.IsMatch(strValue, pattern2);
	}

	private object convertValue(object objValue, string ValueType)
	{
		if (objValue == null)
		{
			return objValue;
		}
		if (objValue.GetType().Name == ValueType)
		{
			return objValue;
		}
		string text = objValue.ToString();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (!isNum(text))
		{
			return null;
		}
		object result = null;
		switch (ValueType)
		{
		case "Int32":
			result = System.Convert.ToInt32(text);
			break;
		case "Int16":
			result = System.Convert.ToInt16(text);
			break;
		case "Int64":
			result = System.Convert.ToInt64(text);
			break;
		case "UInt64":
			result = System.Convert.ToUInt64(text);
			break;
		case "UInt32":
			result = System.Convert.ToUInt32(text);
			break;
		case "UInt16":
			result = System.Convert.ToUInt16(text);
			break;
		case "Byte":
			result = System.Convert.ToByte(text);
			break;
		case "SByte":
			result = System.Convert.ToSByte(text);
			break;
		case "Boolean":
			result = ((!(text == "0") && !(text == "False")) ? ((object)true) : ((object)false));
			break;
		case "Double":
			result = System.Convert.ToDouble(text);
			break;
		case "Single":
			result = System.Convert.ToSingle(text);
			break;
		}
		return result;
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

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (!e.Property.Name.ToLower().Contains("row"))
		{
		}
	}
}
