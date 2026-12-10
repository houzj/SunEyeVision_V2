using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("条件信号灯", "基础", IndexGroup = 13)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "SignalLightContent", DisplayNameA = "SignalLightContent", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "CornerRadius", DisplayNameA = "CornerRadius", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "DefaultValueColor", DisplayNameA = "DefaultValueColor", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "DefaultValueBorderColor", DisplayNameA = "DefaultValueBorderColor", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GreaterThanTheValueThreshold", DisplayNameA = "GreaterThanTheValueThreshold", SortNumberA = 6)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GreaterThanTheValueColor", DisplayNameA = "GreaterThanTheValueColor", SortNumberA = 7)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "GreaterThanTheValueBorderColor", DisplayNameA = "GreaterThanTheValueBorderColor", SortNumberA = 8)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "LessThanTheValueThreshold", DisplayNameA = "LessThanTheValueThreshold", SortNumberA = 9)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "LessThanTheValueColor", DisplayNameA = "LessThanTheValueColor", SortNumberA = 10)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "LessThanTheValueBorderColor", DisplayNameA = "LessThanTheValueBorderColor", SortNumberA = 11)]
public class ConditionalLightControl : BaseControl
{
	public static readonly string CValueType;

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	private const int _globalVariableModulenNode = 13000;

	private const string _globalSciptKey = "GlobalScipt-";

	private const int MaxLen = 255;

	private Brush _okBorderColor = new SolidColorBrush(Color.FromRgb(6, 143, 44));

	private Brush _okBackColor = new SolidColorBrush(Color.FromRgb(10, 191, 61));

	private uint _okBorderThickness = 2u;

	private Brush _ngBorderColor = (Brush)new BrushConverter().ConvertFromString("#00A001");

	private Brush _ngBackColor = (Brush)new BrushConverter().ConvertFromString("#12D513");

	private uint _ngBorderThickness = 2u;

	private double _greaterThanTheValueThreshold = 0.0;

	private double _lessThanTheValueThreshold = 0.0;

	private Brush _greaterThanTheValueColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _lessThanTheValueColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _defaultValueColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _greaterThanTheValueBorderColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _lessThanTheValueBorderColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _defaultValueBorderColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private CommonResource.Pattern _paramType;

	private string _signalLightContent = "0";

	public static readonly DependencyProperty TextSourceProperty;

	public static readonly DependencyProperty ConditionalLightContentSourceProperty;

	public static readonly DependencyProperty ParamTypeSourceProperty;

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "BindingPath", DisplayNameA = "BindingPath", SortNumberA = 1)]
	[CustomEditor(typeof(BindingPathEditor))]
	public override string BindingPath
	{
		get
		{
			return base.BindingPath;
		}
		set
		{
			if (base.BindingPath != value)
			{
				base.BindingPath = value;
				if (!string.IsNullOrEmpty(value))
				{
					DataSource = value;
				}
				else
				{
					DataSource = null;
				}
				if (IsDesignMode)
				{
					SetValueToXaml("BindingPath", value);
					OnPropertyChanged("BindingPath");
				}
			}
		}
	}

	[Browsable(false)]
	[MaxLengthStringValidationRuleAttributes(0.0, 256.0, false, false, "", IsAllowedEmpty = true)]
	public string SignalLightContent
	{
		get
		{
			return _signalLightContent;
		}
		set
		{
			if (!(_signalLightContent == value))
			{
				_signalLightContent = value;
				Dispatcher.BeginInvoke((Action)(() =>
				{
					ConditionalLightContentDataSource = value;
				}));
				OnPropertyChanged("SignalLightContent");
			}
		}
	}

	public uint OKBorderThickness
	{
		get
		{
			return _okBorderThickness;
		}
		set
		{
			_okBorderThickness = value;
			OnPropertyChanged("OKBorderThickness");
		}
	}

	public Brush OKBackColor
	{
		get
		{
			return _okBackColor;
		}
		set
		{
			_okBackColor = value;
			OnPropertyChanged("OKBackColor");
		}
	}

	public Brush OKBorderColor
	{
		get
		{
			return _okBorderColor;
		}
		set
		{
			_okBorderColor = value;
			OnPropertyChanged("OKBorderColor");
		}
	}

	public uint NGBorderThickness
	{
		get
		{
			return _ngBorderThickness;
		}
		set
		{
			_ngBorderThickness = value;
			OnPropertyChanged("NGBorderThickness");
		}
	}

	public Brush NGBackColor
	{
		get
		{
			return _ngBackColor;
		}
		set
		{
			_ngBackColor = value;
			OnPropertyChanged("NGBackColor");
		}
	}

	public Brush NGBorderColor
	{
		get
		{
			return _ngBorderColor;
		}
		set
		{
			_ngBorderColor = value;
			OnPropertyChanged("NGBorderColor");
		}
	}

	public double GreaterThanTheValueThreshold
	{
		get
		{
			return _greaterThanTheValueThreshold;
		}
		set
		{
			_greaterThanTheValueThreshold = value;
			OnPropertyChanged("GreaterThanTheValueThreshold");
		}
	}

	public double LessThanTheValueThreshold
	{
		get
		{
			return _lessThanTheValueThreshold;
		}
		set
		{
			_lessThanTheValueThreshold = value;
			OnPropertyChanged("LessThanTheValueThreshold");
		}
	}

	public Brush GreaterThanTheValueColor
	{
		get
		{
			return _greaterThanTheValueColor;
		}
		set
		{
			_greaterThanTheValueColor = value;
			OnPropertyChanged("GreaterThanTheValueColor");
		}
	}

	public Brush LessThanTheValueColor
	{
		get
		{
			return _lessThanTheValueColor;
		}
		set
		{
			_lessThanTheValueColor = value;
			OnPropertyChanged("LessThanTheValueColor");
		}
	}

	public Brush DefaultValueColor
	{
		get
		{
			return _defaultValueColor;
		}
		set
		{
			_defaultValueColor = value;
			OnPropertyChanged("DefaultValueColor");
		}
	}

	public Brush GreaterThanTheValueBorderColor
	{
		get
		{
			return _greaterThanTheValueBorderColor;
		}
		set
		{
			_greaterThanTheValueBorderColor = value;
			OnPropertyChanged("GreaterThanTheValueBorderColor");
		}
	}

	public Brush LessThanTheValueBorderColor
	{
		get
		{
			return _lessThanTheValueBorderColor;
		}
		set
		{
			_lessThanTheValueBorderColor = value;
			OnPropertyChanged("LessThanTheValueBorderColor");
		}
	}

	public Brush DefaultValueBorderColor
	{
		get
		{
			return _defaultValueBorderColor;
		}
		set
		{
			_defaultValueBorderColor = value;
			OnPropertyChanged("DefaultValueBorderColor");
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "ParamType", DisplayNameA = "ParamType", SortNumberA = 0)]
	public CommonResource.Pattern ParamType
	{
		get
		{
			return _paramType;
		}
		set
		{
			if (_paramType != value)
			{
				_paramType = value;
				ValueType = ((ParamType == CommonResource.Pattern.intType) ? "int" : "float");
				if (IsDesignMode)
				{
					BindingPath = null;
				}
				SignalLightContent = "0";
				OnPropertyChanged("ParamType");
			}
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

	public object ConditionalLightContentDataSource
	{
		get
		{
			return GetValue(ConditionalLightContentSourceProperty);
		}
		set
		{
			SetValue(ConditionalLightContentSourceProperty, value);
		}
	}

	public object ParamTypeSource
	{
		get
		{
			return GetValue(ParamTypeSourceProperty);
		}
		set
		{
			SetValue(ParamTypeSourceProperty, value);
		}
	}

	static ConditionalLightControl()
	{
		CValueType = "ModuleStatus";
		TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(ConditionalLightControl), new PropertyMetadata(null, OnDataSourceChanged));
		ConditionalLightContentSourceProperty = DependencyProperty.Register("ConditionalLightContentDataSource", typeof(object), typeof(ConditionalLightControl), new PropertyMetadata(null, OnConditionalLightContentSourceChanged));
		ParamTypeSourceProperty = DependencyProperty.Register("ParamTypeSource", typeof(object), typeof(ConditionalLightControl), new PropertyMetadata(null, OnParamTypeSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(ConditionalLightControl));
	}

	public ConditionalLightControl()
	{
		ValueType = ((ParamType == CommonResource.Pattern.intType) ? "int" : "float");
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			RemoveSource();
		};
		Loaded += (object s, RoutedEventArgs e) =>
		{
			UpdateSource();
		};
	}

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ConditionalLightControl conditionalLightControl = (ConditionalLightControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			conditionalLightControl.RemoveSource();
		}
		if (newValue != null)
		{
			if (newValue is ISevFullPath vmFullPath)
			{
				conditionalLightControl._bingdingPath = vmFullPath.FullPath;
			}
			else
			{
				conditionalLightControl._bingdingPath = newValue.ToString();
			}
			conditionalLightControl.UpdateSource();
		}
		else
		{
			conditionalLightControl._bingdingPath = null;
		}
	}

	private static void OnConditionalLightContentSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ConditionalLightControl conditionalLightControl = (ConditionalLightControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			conditionalLightControl._signalLightContent = newValue.ToString();
			conditionalLightControl.OnPropertyChanged("SignalLightContent");
		}
		else
		{
			conditionalLightControl._signalLightContent = null;
		}
	}

	private static void OnParamTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ConditionalLightControl conditionalLightControl = (ConditionalLightControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			conditionalLightControl._paramType = CommonResource.StringToPatternTypeConverts(newValue.ToString());
			conditionalLightControl.ValueType = ((conditionalLightControl._paramType == CommonResource.Pattern.intType) ? "int" : "float");
		}
		else
		{
			conditionalLightControl._paramType = CommonResource.Pattern.intType;
			conditionalLightControl.ValueType = "int";
		}
	}

	private void UpdateSource()
	{
		if (IsDesignMode)
		{
			return;
		}
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath))
			{
				return;
			}
			if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				if (SevSolution.Instance?[BindingPath] is ISevIO source)
				{
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					WeakEventManager<ISevIO, EventArgs>.AddHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					FrontendWindowData.Instance.OpenGlobaleVarReport();
				}
				GetGlobalVarParamUnit();
			}
			else
			{
				if (string.IsNullOrWhiteSpace(BindingPath))
				{
					return;
				}
				string bindingPath = BindingPath;
				string[] strs = bindingPath.Split('.');
				if (strs == null || strs.Length < 2)
				{
					return;
				}
				string text = strs[strs.Length - 1];
				string localVariableModuleFullName = bindingPath.Replace($".{text}", "");
				ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
				if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
				{
					if (SevSolution.Instance?[BindingPath] is ISevIO source2)
					{
						WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
						WeakEventManager<ISevIO, EventArgs>.AddHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
						FrontendWindowData.Instance.OpenLocalVarReport(loaclVariableFromFullNamePath);
						GetLoackVarParamUnit(loaclVariableFromFullNamePath.ID, text);
					}
					return;
				}
				ISevIO obj = SevSolution.Instance?[BindingPath] as ISevIO;
				if (obj == null)
				{
					if (strs == null || strs.Length < 4)
					{
						return;
					}
					ISevModule ivmmodule = GetSevModule();
					if (ivmmodule == null)
					{
						return;
					}
					WeakEventManager<ISevModule, EventArgs>.RemoveHandler(ivmmodule, "ModuleParamChanged", ModuleParamCallBack);
					WeakEventManager<ISevModule, EventArgs>.AddHandler(ivmmodule, "ModuleParamChanged", ModuleParamCallBack);
					if (iTaskCount >= 5)
					{
						return;
					}
					iTaskCount++;
					Task.Run(() =>
					{
						try
						{
							string stempValue = ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]];
							UpDateInfo(stempValue);
						}
						catch (SevCoreException message2)
						{
							LogHelper.frontedLog.Error(message2);
						}
						iTaskCount--;
					});
					return;
				}
				Task.Run(() =>
				{
					if (obj.Owner != null)
					{
						obj.Owner.SubscribeCount++;
						WeakEventManager<ISevIO, EventArgs>.RemoveHandler(obj, "ValueChanged", SevIO_OnGetAllData);
						WeakEventManager<ISevIO, EventArgs>.AddHandler(obj, "ValueChanged", SevIO_OnGetAllData);
					}
				});
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void GlobaleVarDynamicSevIO_ValueChanged(object sender, EventArgs args)
	{
		if (!(args is ValueEventArgs e))
		{
			return;
		}
		if (e.Value == null)
		{
			return;
		}
		VarItem varItem = e.Value as VarItem;
		if (varItem == null || string.IsNullOrWhiteSpace(varItem.Type) || varItem.Type != ValueType || iTaskCount >= 5)
		{
			return;
		}
		iTaskCount++;
		Task.Run(() =>
		{
			try
			{
				if (varItem.ValueArray is string[] array && array.Length != 0)
				{
					if (array[0] == null)
					{
						return;
					}
					string stempValue = array[0];
					UpDateInfo(stempValue);
				}
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}

	private void SevIO_OnGetAllData(object sender, EventArgs args)
	{
		if (args is ValueEventArgs e)
		{
			try
			{
				string vmIOValue = GetSevIOValue(e.Value, e.ValueType);
				UpDateInfo(vmIOValue);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		}
	}

	private void GetGlobalVarParamUnit()
	{
		if (string.IsNullOrWhiteSpace(BindingPath) || !BindingPath.Contains(GlobalVariableModuleKey))
		{
			return;
		}
		string[] strs = BindingPath.Split('.');
		if (strs == null || strs.Length != 2)
		{
			return;
		}
		string value = string.Empty;
		if (iTaskCount >= 5)
		{
			return;
		}
		iTaskCount++;
		Task.Run(() =>
		{
			try
			{
				value = GrobalVariableHelper.GetGlobalVar(13000u, DataSourceHelper.RemoveExternParentheses(strs[1]));
				UpDateInfo(value);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}

	private void GetLoackVarParamUnit(uint moduleID, string varName)
	{
		if (string.IsNullOrWhiteSpace(varName))
		{
			return;
		}
		string value = string.Empty;
		if (iTaskCount >= 5)
		{
			return;
		}
		iTaskCount++;
		Task.Run(() =>
		{
			try
			{
				value = GrobalVariableHelper.GetGlobalVar(moduleID, varName);
				UpDateInfo(value);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}

	private void ModuleParamCallBack(object sender, EventArgs e)
	{
		if (!(e is ValueEventArgs e2))
		{
			return;
		}
		string text = e2.Value as string;
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		string[] strs = BindingPath.Split('.');
		if (strs == null || strs.Length < 4 || text != strs[strs.Length - 1])
		{
			return;
		}
		ISevModule ivmmodule = GetSevModule();
		if (ivmmodule == null || iTaskCount >= 5)
		{
			return;
		}
		Task.Run(() =>
		{
			iTaskCount++;
			try
			{
				string stempValue = ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]];
				UpDateInfo(stempValue);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}

	private ISevModule GetSevModule()
	{
		ISevModule result = null;
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return result;
		}
		string bindingPath = BindingPath;
		string[] array = BindingPath.Split('.');
		if (array == null || array.Length < 4)
		{
			return result;
		}
		int num = array.Length - 2;
		string text = "";
		for (int i = 0; i < num; i++)
		{
			text = text + array[i] + ".";
		}
		text = text.TrimEnd('.');
		if (string.IsNullOrWhiteSpace(text))
		{
			return result;
		}
		try
		{
			result = SevSolution.Instance?[text] as ISevModule;
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		return result;
	}

	private void RemoveSource()
	{
		if (IsDesignMode || string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey) && SevSolution.Instance?[BindingPath] is ISevIO source)
		{
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
			FrontendWindowData.Instance.CloseGlobaleVarReport();
		}
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		string bindingPath = BindingPath;
		string[] array = bindingPath.Split('.');
		if (array == null || array.Length < 2)
		{
			return;
		}
		string arg = array[array.Length - 1];
		string localVariableModuleFullName = bindingPath.Replace($".{arg}", "");
		ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
		if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
		{
			if (SevSolution.Instance?[BindingPath] is ISevIO source2)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.CloseLocalVarReport(loaclVariableFromFullNamePath);
			}
			return;
		}
		Task.Run(() =>
		{
			if (SevSolution.Instance?[BindingPath] is ISevIO { Owner: not null } vmIO)
			{
				if (vmIO.Owner.SubscribeCount > 0)
				{
					vmIO.Owner.SubscribeCount--;
				}
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			}
		});
	}

	private void UpDateInfo(string stempValue)
	{
		try
		{
			SignalLightContent = stempValue;
			double num = System.Convert.ToDouble(stempValue);
			if (num > GreaterThanTheValueThreshold)
			{
				NGBackColor = GreaterThanTheValueColor;
				NGBorderColor = GreaterThanTheValueBorderColor;
			}
			else if (num < LessThanTheValueThreshold)
			{
				NGBackColor = LessThanTheValueColor;
				NGBorderColor = LessThanTheValueBorderColor;
			}
			else
			{
				NGBackColor = DefaultValueColor;
				NGBorderColor = DefaultValueBorderColor;
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}
}
