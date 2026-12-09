using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SunEyeVision.Localization;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.FrontendUI.Design.Tool;
using SunEyeVision.PropertyGrid.CustomAttribute;
using Mvvm.Commands;
using SunEyeVision.Controls;
using SunEyeVision.PlatformSDKCS;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("按钮", "基础", IndexGroup = 7)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Text", DisplayNameA = "Show Text", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BorderBrush", DisplayNameA = "BorderBrush", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ClickColor", DisplayNameA = "Lang_ClickColor", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "ImageData", DisplayNameA = "ImageData", SortNumberA = 6)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Stretch", DisplayNameA = "Stretch", SortNumberA = 7)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "CornerRadius", DisplayNameA = "CornerRadius", SortNumberA = 8)]
public class MethodButton : BaseControl
{
	private bool _bInit = true;

	public static readonly DependencyProperty ClickColorProperty;

	private string _Text = AppLocalizationService.GetLang("按钮");

	public static readonly DependencyProperty ImageDataProperty;

	public static readonly DependencyProperty StretchProperty;

	private string _strDataPath;

	private string _funcParameter;

	private string _methodType;

	private string _moduleFullName;

	private string _ModuleCommand;

	private List<MothodButtonFuncInfo> _funcInfoLst;

	public static readonly DependencyProperty MethodButtonCommandProperty;

	public static readonly DependencyProperty IsParamsEditStateProperty;

	public static readonly DependencyProperty ImageDataSourceProperty;

	public Brush ClickColor
	{
		get
		{
			return (Brush)GetValue(ClickColorProperty);
		}
		set
		{
			SetValue(ClickColorProperty, value);
		}
	}

	[MaxLengthStringValidationRuleAttributes(0.0, 256.0, false, true, "")]
	public string Text
	{
		get
		{
			return _Text;
		}
		set
		{
			if (!(_Text == value))
			{
				_Text = value;
				OnPropertyChanged("Text");
			}
		}
	}

	[CustomEditor(typeof(MethodSourceEditor))]
	[XMALIgnore]
	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "MBindingPath", DisplayNameA = "BindingPath", SortNumberA = 0)]
	public List<MothodButtonFuncInfo> MBindingPath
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
			OnPropertyChanged("MBindingPath");
			if (this.IsInDesignMode())
			{
				if (value != null)
				{
					DataPathA = SingletonBase<MethodParseHelper>.Instance.GetDataPath(_funcInfoLst);
					FuncParameterA = SingletonBase<MethodParseHelper>.Instance.GetParameter(_funcInfoLst);
					MethodTypeA = SingletonBase<MethodParseHelper>.Instance.GetMethodType(_funcInfoLst);
					ModuleFullNameA = SingletonBase<MethodParseHelper>.Instance.GetModuleFullName(_funcInfoLst);
					ModuleCommandA = SingletonBase<MethodParseHelper>.Instance.GetModuleCommand(_funcInfoLst);
				}
				else
				{
					DataPathA = "";
					FuncParameterA = "";
					MethodTypeA = "";
					ModuleFullNameA = "";
					ModuleCommandA = "";
				}
			}
		}
	}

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

	public string DataPathA
	{
		get
		{
			return _strDataPath;
		}
		set
		{
			if (!(_strDataPath == value))
			{
				_strDataPath = value;
				SetValueToXaml("DataPathA", _strDataPath);
			}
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
			if (!(_funcParameter == value))
			{
				_funcParameter = value;
				SetValueToXaml("FuncParameterA", _funcParameter);
			}
		}
	}

	public string MethodTypeA
	{
		get
		{
			return _methodType;
		}
		set
		{
			if (!(_methodType == value))
			{
				_methodType = value;
				SetValueToXaml("MethodTypeA", _methodType);
			}
		}
	}

	public string ModuleFullNameA
	{
		get
		{
			return _moduleFullName;
		}
		set
		{
			if (!(_moduleFullName == value))
			{
				_moduleFullName = value;
				SetValueToXaml("ModuleFullNameA", _moduleFullName);
			}
		}
	}

	public string ModuleCommandA
	{
		get
		{
			return _ModuleCommand;
		}
		set
		{
			if (!(_ModuleCommand == value))
			{
				_ModuleCommand = value;
				SetValueToXaml("ModuleCommandA", _ModuleCommand);
			}
		}
	}

	public bool IsParamsEditState
	{
		get
		{
			return (bool)GetValue(IsParamsEditStateProperty);
		}
		set
		{
			SetValue(IsParamsEditStateProperty, value);
		}
	}

	public ICommand MethodButtonCommand
	{
		get
		{
			return (ICommand)GetValue(MethodButtonCommandProperty);
		}
		set
		{
			SetValue(MethodButtonCommandProperty, value);
		}
	}

	public object ImageDataSource
	{
		get
		{
			return GetValue(ImageDataSourceProperty);
		}
		set
		{
			SetValue(ImageDataSourceProperty, value);
		}
	}

	private static void OnImageDataChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MethodButton methodButton = (MethodButton)d;
		if (e.NewValue != null && methodButton.IsInDesignMode() && methodButton.XamlObject != null)
		{
			if (e.NewValue.ToString() == null)
			{
				methodButton.XamlObject.XmlElement.RemoveAttribute("ImageData");
			}
			else
			{
				methodButton.XamlObject.XmlElement.SetAttribute("ImageData", string.Empty, e.NewValue.ToString());
			}
		}
	}

	private void ExecuteMethodButtonCommand()
	{
		if (_funcInfoLst == null)
		{
			return;
		}
		try
		{
			foreach (MothodButtonFuncInfo item in _funcInfoLst)
			{
				if (SingletonBase<MethodParseHelper>.Instance.IsControlMethod(item.DataPathA))
				{
					item.OwnerObjA = SingletonBase<MethodParseHelper>.Instance.GetControlIfControlMethod(item.DataPathA, this);
				}
				if (item.DataPathA == string.Format("{0}.{1}", "ExecuteMethod", "ExecuteModuleCommand"))
				{
					item.InvokeMethodWithParams(item.CurSelectedModuleFullName, item.CurSelectedModuleCommand);
				}
				else if (item.DataPathA == "ParameterConfiguration.OpenParameterConfiguration")
				{
					item.InvokeMethodWithParams(item.CurSelectedModuleFullName, this);
				}
				else if (item.DataPathA == string.Format("{0}.{1}", "SolutionManagementMethod", "SaveAsSolution"))
				{
					item.InvokeMethodWithParams(this);
				}
				else if (item.DataPathA == string.Format("{0}.{1}", "ExecuteMethod", "ExecuteOnce") || item.DataPathA == string.Format("{0}.{1}", "ExecuteMethod", "TurnOnContinuousRun") || item.DataPathA == string.Format("{0}.{1}", "ExecuteMethod", "StopContinuousRun") || item.DataPathA == string.Format("{0}.{1}", "ResetMethod", "ResetCalculatorModules") || item.DataPathA == string.Format("{0}.{1}", "ResetMethod", "ResetQueueModules"))
				{
					item.InvokeMethod(item.CurSelectedModuleFullName);
				}
				else
				{
					item.InvokeMethod(item.ParameterA);
				}
			}
		}
		catch (Exception ex)
		{
			if (ex.InnerException != null)
			{
				SevMessageBox.Show(ex.InnerException.ToString());
			}
			else
			{
				SevMessageBox.Show(ex.ToString());
			}
		}
	}

	private static void OnImageDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		MethodButton methodButton = (MethodButton)d;
		object newValue = e.NewValue;
		if (newValue != null)
		{
			methodButton.ImageData = newValue.ToString();
		}
	}

	public override void CleanBindingInfo()
	{
		if (IsDesignMode)
		{
			DataPathA = null;
			FuncParameterA = null;
			MethodTypeA = null;
			ModuleFullNameA = null;
			ModuleCommandA = null;
		}
	}

	private T FindAncestorOfType<T>(DependencyObject dependencyObject) where T : DependencyObject
	{
		for (DependencyObject parent = LogicalTreeHelper.GetParent(dependencyObject); parent != null; parent = LogicalTreeHelper.GetParent(parent))
		{
			if (parent is T result)
			{
				return result;
			}
		}
		return null;
	}

	static MethodButton()
	{
		ClickColorProperty = DependencyProperty.Register("ClickColor", typeof(Brush), typeof(MethodButton), new PropertyMetadata(new SolidColorBrush(Color.FromArgb(byte.MaxValue, 247, 105, 0))));
		ImageDataProperty = DependencyProperty.Register("ImageData", typeof(string), typeof(MethodButton), new PropertyMetadata(null, OnImageDataChangedCallBack));
		StretchProperty = DependencyProperty.Register("Stretch", typeof(Stretch), typeof(MethodButton), new PropertyMetadata(Stretch.Uniform));
		MethodButtonCommandProperty = DependencyProperty.Register("MethodButtonCommand", typeof(ICommand), typeof(MethodButton), new PropertyMetadata(null));
		IsParamsEditStateProperty = DependencyProperty.Register("IsParamsEditState", typeof(bool), typeof(MethodButton), new PropertyMetadata(true));
		ImageDataSourceProperty = DependencyProperty.Register("ImageDataSource", typeof(object), typeof(MethodButton), new PropertyMetadata(null, OnImageDataSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(MethodButton));
	}

	public MethodButton()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		MethodButtonCommand = (ICommand)new DelegateCommand((Action)ExecuteMethodButtonCommand);
		if (!this.IsInDesignMode())
		{
			SingletonBase<PermissionControlHepler>.Instance.OnPermissionControl(this);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_bInit = true;
		MBindingPath = SingletonBase<MethodParseHelper>.Instance.GetMothodButtonFuncInfo(DataPathA, FuncParameterA, MethodTypeA, ModuleFullNameA, ModuleCommandA);
		_bInit = false;
		if (CSevObjectBase.GetIsSDKMode())
		{
			DockControl dockControl = CommonMethod.FindVisualParent<DockControl>(this);
			if (dockControl != null)
			{
				WeakEventManager<DockControl, PropertyChangedEventArgs>.AddHandler(dockControl, "PropertyChanged", DockControl_PropertyChanged);
			}
		}
	}

	private void DockControl_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsParamsEditState" && sender is DockControl dockControl && IsParamsEditState != dockControl.IsParamsEditState)
		{
			IsParamsEditState = dockControl.IsParamsEditState;
		}
	}
}
