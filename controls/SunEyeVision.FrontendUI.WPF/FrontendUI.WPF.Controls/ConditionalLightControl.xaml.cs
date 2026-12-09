using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.Frontend.Base;
using SunEyeVision.Frontend.Base.Utility;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class ConditionalLightControl : BaseControl, IComponentConnector
{
	public static readonly string CValueType = "ModuleStatus";

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	private const int _globalVariableModulenNode = 13000;

	private const string _globalSciptKey = "GlobalScipt-";

	private const int MaxLen = 255;

	private Brush _okBorderColor = new SolidColorBrush(Color.FromRgb(6, 143, 44));

	private Brush _okBackColor = new SolidColorBrush(Color.FromRgb(10, 191, 61));

	private uint _okBorderThickness = 2u;

	private Brush _ngBorderColor = new SolidColorBrush(Color.FromRgb(166, 31, 31));

	private Brush _ngBackColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private uint _ngBorderThickness = 2u;

	private double _greaterThanTheValueThreshold = 0.0;

	private double _lessThanTheValueThreshold = 0.0;

	private Brush _greaterThanTheValueColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _lessThanTheValueColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _defaultValueColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _greaterThanTheValueBorderColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _lessThanTheValueBorderColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Brush _defaultValueBorderColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private Pattern _paramType;

	private string _signalLightContent;

	private string _globalVariableModuleKey = string.Empty;

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(ConditionalLightControl), new PropertyMetadata(null, OnDataSourceChanged));

	public static readonly DependencyProperty ConditionalLightContentSourceProperty = DependencyProperty.Register("ConditionalLightContentDataSource", typeof(object), typeof(ConditionalLightControl), new PropertyMetadata(null, OnConditionalLightContentSourceChanged));

	public static readonly DependencyProperty ParamTypeSourceProperty = DependencyProperty.Register("ParamTypeSource", typeof(object), typeof(ConditionalLightControl), new PropertyMetadata(null, OnParamTypeSourceChanged));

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
			}
		}
	}

	[Browsable(false)]
	public string SignalLightContent
	{
		get
		{
			return _signalLightContent;
		}
		set
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Expected Obj, but got Unknown
			if (_signalLightContent == value)
			{
				return;
			}
			if (!string.IsNullOrEmpty(value) && value.Length >= 255)
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("SignalLightContent"));
				SevMessageBox.Show("Lang_ParamErr", "Lang_ContentLong", MessageIcons.Warning, isTranslate: true);
				return;
			}
			_signalLightContent = value;
			Dispatcher.BeginInvoke((Action)(() =>
			{
				ConditionalLightContentDataSource = value;
			}));
			OnPropertyChanged("SignalLightContent");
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

	public string GlobalVariableModuleKey
	{
		get
		{
			if (string.IsNullOrWhiteSpace(_globalVariableModuleKey))
			{
				List<ISevModule> allModule = ((ISevSolution)SevSolution.Instance).GetAllModule();
				ISevModule vmModule = allModule.FirstOrDefault((ISevModule f) => f.ID == 13000);
				if (vmModule != null)
				{
					_globalVariableModuleKey = vmModule.Name;
				}
			}
			return _globalVariableModuleKey;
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

	public Pattern ParamType
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return _paramType;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (_paramType != value)
			{
				_paramType = value;
				ValueType = (((int)ParamType == 0) ? "int" : "float");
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

	public ConditionalLightControl()
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		ValueType = (((int)ParamType == 0) ? "int" : "float");
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			RemoveSource();
			WorkStatusChanged -= SignalStatusLightControl_WorkStatusChanged;
		};
		Loaded += (object s, RoutedEventArgs e) =>
		{
			UpdateSource();
			WorkStatusChanged -= SignalStatusLightControl_WorkStatusChanged;
			WorkStatusChanged += SignalStatusLightControl_WorkStatusChanged;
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
			conditionalLightControl._bingdingPath = newValue.ToString();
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
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ConditionalLightControl conditionalLightControl = (ConditionalLightControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			conditionalLightControl._paramType = Resource.StringToPatternTypeConverts(newValue.ToString());
			conditionalLightControl.ValueType = (((int)conditionalLightControl._paramType == 0) ? "int" : "float");
		}
		else
		{
			conditionalLightControl._paramType = (Pattern)0;
			conditionalLightControl.ValueType = "int";
		}
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[15]
		{
			"Margin", "Size", "CornerRadius", "FitSize", "BindingPath", "SignalLightContent", "ParamType", "GreaterThanTheValueColor", "GreaterThanTheValueThreshold", "GreaterThanTheValueBorderColor",
			"LessThanTheValueColor", "LessThanTheValueThreshold", "LessThanTheValueBorderColor", "DefaultValueColor", "DefaultValueBorderColor"
		};
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
	}

	private void UpdateSource()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath))
			{
				return;
			}
			if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				GetGlobalVarParamUnit();
			}
			else if (!(SevSolution.Instance?[BindingPath] is ISevIO vmIO))
			{
				if (string.IsNullOrWhiteSpace(BindingPath))
				{
					return;
				}
				string[] strs = BindingPath.Split('.');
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
					catch (SevCoreException ex2)
					{
						LogHelper.frontedLog.Error((object)ex2);
					}
					iTaskCount--;
				});
			}
			else if (vmIO.Owner != null)
			{
				vmIO.Owner.SubscribeCount++;
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
				WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void SignalStatusLightControl_WorkStatusChanged(object sender, ProcessStatusArgs e)
	{
		switch (e.Workstatus)
		{
		case WORKSTATUS.FREE:
		case WORKSTATUS.STOP:
			GetGlobalVarParamUnit();
			break;
		case WORKSTATUS.BUSY:
			break;
		}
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
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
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
				ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(13000u, "GlobalScipt-" + strs[1], ref value);
				UpDateInfo(value);
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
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
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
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
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
		return result;
	}

	private void RemoveSource()
	{
		if (!string.IsNullOrWhiteSpace(BindingPath) && SevSolution.Instance?[BindingPath] is ISevIO { Owner: not null } vmIO)
		{
			if (vmIO.Owner.SubscribeCount > 0)
			{
				vmIO.Owner.SubscribeCount--;
			}
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
		}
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
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}
}
