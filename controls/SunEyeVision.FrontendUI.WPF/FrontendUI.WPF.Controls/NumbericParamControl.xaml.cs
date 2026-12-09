using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.Data;
using SunEyeVision.AppInterface;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Frontend.Base;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Helper;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Controls;

[TemplatePart(Name = "NumbericTextBox", Type = typeof(NumbericTextBox))]
public partial class NumbericParamControl : BaseControl, IComponentConnector
{
	private NumbericTextBox NumbericTextBox;

	private Pattern _paramType;

	private IParamItem _paramItem;

	private IParamItem[] _paramItems;

	private int _paramItemIndex = 0;

	private const int _globalVariableModulenNode = 13000;

	private const string _globalSciptKey = "GlobalScipt-";

	private string myVar = "0";

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(NumbericParamControl), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ParamTypeSourceProperty = DependencyProperty.Register("ParamTypeSource", typeof(object), typeof(NumbericParamControl), new PropertyMetadata(null, OnParamTypeSourceChanged));

	public static readonly DependencyProperty NumbericParamSourceProperty = DependencyProperty.Register("NumbericParamSource", typeof(object), typeof(NumbericParamControl), new PropertyMetadata(null, OnTextSourceChanged));

	private string _globalVariableModuleKey = string.Empty;

	public string NumProperty
	{
		get
		{
			return myVar;
		}
		set
		{
			if (value != myVar)
			{
				myVar = value;
				OnPropertyChanged("NumProperty");
			}
		}
	}

	public double OverRideWidth
	{
		get
		{
			return Width;
		}
		set
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			if (value < 1.0)
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("OverRideWidth"));
				SevMessageBox.Show("Lang_ParamErr", "Lang_OutOfRang", MessageIcons.Warning, isTranslate: true);
			}
			else
			{
				Width = value;
			}
		}
	}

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
				Text = "0";
				OnPropertyChanged("ParamType");
			}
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

	public object NumbericParamSource
	{
		get
		{
			return GetValue(NumbericParamSourceProperty);
		}
		set
		{
			SetValue(NumbericParamSourceProperty, value);
		}
	}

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
				SetValueToXaml("BindingPath", value);
				if (!string.IsNullOrEmpty(value))
				{
					NumbericParamSource = SevSolution.Instance?[value] as ISevIO;
				}
				else
				{
					NumbericParamSource = null;
				}
			}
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

	public NumbericParamControl()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		InitializeComponent();
		Text = "0";
		ValueType = (((int)ParamType == 0) ? "int" : "float");
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			RemoveSource();
		};
		Loaded += (object s, RoutedEventArgs e) =>
		{
			UpdateSource();
		};
		SetBinding(TextProperty, new Binding("NumProperty")
		{
			Source = this,
			Mode = BindingMode.TwoWay
		});
	}

	private static void OnParamTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		NumbericParamControl numbericParamControl = (NumbericParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			numbericParamControl._paramType = Resource.StringToPatternTypeConverts(newValue.ToString());
			numbericParamControl.ValueType = (((int)numbericParamControl._paramType == 0) ? "int" : "float");
			if (numbericParamControl.NumbericTextBox != null)
			{
				numbericParamControl.NumbericTextBox.CurrentPattern = numbericParamControl._paramType;
			}
		}
		else
		{
			numbericParamControl._paramType = (Pattern)0;
			numbericParamControl.ValueType = "int";
		}
	}

	private static void OnTextSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumbericParamControl numbericParamControl = (NumbericParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			numbericParamControl.RemoveSource();
		}
		if (newValue != null)
		{
			numbericParamControl._bingdingPath = newValue.ToString();
			numbericParamControl.UpdateSource();
		}
		else
		{
			numbericParamControl._bingdingPath = null;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		NumbericTextBox = (NumbericTextBox)template.FindName("NumbericTextBox", this);
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[8] { "Foreground", "Margin", "Font", "Background", "ParamType", "BindingPath", "OverRideWidth", "FitSize" };
	}

	protected override void OnDataContextChanged()
	{
		base.OnDataContextChanged();
		if (_paramItem != null)
		{
			_paramItem.SetValueCompleted -= SetValue_Completed;
		}
		if (BindingDataContext == null)
		{
			_paramItem = null;
			Text = string.Empty;
			return;
		}
		IDataSource bindingDataContext = BindingDataContext;
		if (bindingDataContext != null && bindingDataContext.NodeId == 13000)
		{
			GetGlobalVarParamUnit();
			return;
		}
		_paramItems = BindingDataContext.Value as IParamItem[];
		if (_paramItems != null)
		{
			_paramItem = _paramItems[_paramItems.Length - 1];
			_paramItemIndex = _paramItems.ToList().IndexOf(_paramItem);
		}
		else
		{
			_paramItem = BindingDataContext.Value as IParamItem;
		}
		if (_paramItem == null)
		{
			Text = string.Empty;
			return;
		}
		_paramItem.GetParamUnit();
		Text = _paramItem.Value;
		_paramItem.SetValueCompleted += SetValue_Completed;
	}

	private void GetGlobalVarParamUnit()
	{
		if (string.IsNullOrWhiteSpace(BindingPath) || !BindingPath.Contains(GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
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
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				ServerSDKManager.serverSDKManager.mModuleManager.GetParamValue(13000u, "GlobalScipt-" + strs[1], ref value);
				NumProperty = SwitchValue(ParamType, value);
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
				NumProperty = "0";
			}
			iTaskCount--;
		});
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Height = double.NaN;
		if (Width < 1.0 && _size.Width == 1.0)
		{
			Width = _size.Width;
		}
	}

	private void SetValue_Completed(object sender, EventArgs e)
	{
		if (_paramItem != null)
		{
			_paramItem.GetParamUnit();
			Text = _paramItem.Value;
		}
	}

	private void text_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			Focus();
		}
	}

	private void Text_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath) || NumbericTextBox == null)
			{
				return;
			}
			bool valid = NumbericTextBox.Valid;
			Exception ex = null;
			if (!valid)
			{
				SevMessageBox.Show("值错误", (ex == null) ? "设置数值错误" : string.Format(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_ErrorInfo"), ex.Message), MessageIcons.Error, isTranslate: true);
				return;
			}
			NumbericTextBox.Text = NumbericTextBox.Value;
			if (NumbericTextBox.Value == Text)
			{
				return;
			}
			if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				string[] array = BindingPath.Split('.');
				if (array != null && array.Length == 2)
				{
					object obj = SevSolution.Instance?[array[0]];
					if (obj != null && !(NumbericTextBox.Value == Text))
					{
						ServerSDKManager.serverSDKManager.mModuleManager.SetParamValue(13000u, "GlobalScipt-" + array[1], NumbericTextBox.Value, bThrowException: true);
					}
				}
				return;
			}
			string bindingPath = BindingPath;
			string[] array2 = BindingPath.Split('.');
			if (array2 == null || array2.Length < 4)
			{
				return;
			}
			int num = array2.Length - 2;
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text = text + array2[i] + ".";
			}
			text = text.TrimEnd('.');
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			object obj2 = SevSolution.Instance?[text];
			if (obj2 == null)
			{
				return;
			}
			ISevIO vmIO = (obj2 as SevModule).GetParamsDataEditSources().FirstOrDefault((ISevIO f) => f.FullName.Equals(BindingPath));
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			if (vmIO != null)
			{
				if (vmIO != null && vmIO.Tag != null && vmIO.Tag is Integer { MaxValueA: var maxValueA } integer)
				{
					num2 = float.Parse(maxValueA.ToString());
					num3 = float.Parse(integer.MinValueA.ToString());
					num4 = float.Parse(NumbericTextBox.Value);
					if (num4 > num2)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
					if (num4 < num3)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
				else if (vmIO != null && vmIO.Tag != null && vmIO.Tag is Float { MaxValueA: var maxValueA2 } obj3)
				{
					num2 = float.Parse(maxValueA2.ToString());
					num3 = float.Parse(obj3.MinValueA.ToString());
					num4 = float.Parse(NumbericTextBox.Value);
					if (num4 > num2)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
					if (num4 < num3)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
				else if (vmIO != null && vmIO.Tag != null && vmIO.Tag is IntegerBettween { MaxValueA: var maxValueA3 } integerBettween)
				{
					num2 = float.Parse(maxValueA3.ToString());
					num3 = float.Parse(integerBettween.MinValueA.ToString());
					num4 = float.Parse(NumbericTextBox.Value);
					int num5 = -1;
					string text2 = array2[array2.Length - 1];
					int num6 = Enumerable.Count(integerBettween.IntegersA);
					for (int num7 = 0; num7 < num6; num7++)
					{
						if ((integerBettween.IntegersA[num7] as Integer).NameA == text2)
						{
							num5 = num7;
							break;
						}
					}
					switch (num5)
					{
					case 0:
					{
						float num9 = float.Parse(((IUserStringData)(obj2 as ISevModule).Params)[(integerBettween.IntegersA[1] as Integer).NameA]);
						if (num4 > (double)num9)
						{
							throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
						}
						break;
					}
					case 1:
					{
						float num8 = float.Parse(((IUserStringData)(obj2 as ISevModule).Params)[(integerBettween.IntegersA[0] as Integer).NameA]);
						if (num4 < (double)num8)
						{
							throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
						}
						break;
					}
					}
					if (num4 > num2)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
					if (num4 < num3)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
				else if (vmIO != null && vmIO.Tag != null && vmIO.Tag is FloatBettween { MaxValueA: var maxValueA4 } floatBettween)
				{
					num2 = float.Parse(maxValueA4.ToString());
					num3 = float.Parse(floatBettween.MinValueA.ToString());
					num4 = float.Parse(NumbericTextBox.Value);
					int num10 = -1;
					string text3 = array2[array2.Length - 1];
					int num11 = Enumerable.Count(floatBettween.FloatsA);
					for (int num12 = 0; num12 < num11; num12++)
					{
						if ((floatBettween.FloatsA[num12] as Float).NameA == text3)
						{
							num10 = num12;
							break;
						}
					}
					switch (num10)
					{
					case 0:
					{
						float num14 = float.Parse(((IUserStringData)(obj2 as ISevModule).Params)[(floatBettween.FloatsA[1] as Float).NameA]);
						if (num4 > (double)num14)
						{
							throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
						}
						break;
					}
					case 1:
					{
						float num13 = float.Parse(((IUserStringData)(obj2 as ISevModule).Params)[(floatBettween.FloatsA[0] as Float).NameA]);
						if (num4 < (double)num13)
						{
							throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
						}
						break;
					}
					}
					if (num4 > num2)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
					if (num4 < num3)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
			}
			else if ((obj2 as SevModule).IsDynamicModu)
			{
				num4 = float.Parse(NumbericTextBox.Value);
				if (array2[array2.Length - 1].EndsWith("_Min"))
				{
					string key = array2[array2.Length - 1].Replace("Min", "Max");
					float num15 = float.Parse(((IUserStringData)(obj2 as ISevModule).Params)[key]);
					if (num4 > (double)num15)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
				else if (array2[array2.Length - 1].EndsWith("_Max"))
				{
					string key2 = array2[array2.Length - 1].Replace("Max", "Min");
					float num16 = float.Parse(((IUserStringData)(obj2 as ISevModule).Params)[key2]);
					if (num4 < (double)num16)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
				if (ValueType.Equals("int"))
				{
					if (num4 > 999999999.0)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
					if (num4 < -999999999.0)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
				else if (ValueType.Equals("float"))
				{
					if (num4 > 100000.0)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
					if (num4 < -100000.0)
					{
						throw new Exception(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_OutOfRang"));
					}
				}
			}
			((IUserStringData)(obj2 as ISevModule).Params)[array2[array2.Length - 1]] = NumbericTextBox.Value;
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error((object)ex2);
			SevMessageBox.Show("值错误", (ex2 == null) ? "设置数值错误" : string.Format(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_ErrorInfo"), ex2.Message), MessageIcons.Error, isTranslate: true);
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		if (NumbericTextBox != null)
		{
			NumbericTextBox.KeyUp += text_KeyUp;
			NumbericTextBox.LostKeyboardFocus += Text_LostFocus;
			NumbericTextBox.SetBinding(TextBox.TextProperty, new Binding("Text")
			{
				Source = this
			});
			WorkStatusChanged -= NumbericParamControl_WorkStatusChanged;
			WorkStatusChanged += NumbericParamControl_WorkStatusChanged;
		}
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
		if (NumbericTextBox != null)
		{
			NumbericTextBox.KeyUp -= text_KeyUp;
			NumbericTextBox.LostKeyboardFocus -= Text_LostFocus;
			BindingOperations.ClearBinding(NumbericTextBox, TextBox.TextProperty);
			WorkStatusChanged -= NumbericParamControl_WorkStatusChanged;
		}
	}

	private void NumbericParamControl_WorkStatusChanged(object sender, ProcessStatusArgs e)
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

	public void RemoveSource()
	{
		if (!string.IsNullOrWhiteSpace(BindingPath))
		{
			if (!(SevSolution.Instance?[BindingPath] is ISevIO source))
			{
				return;
			}
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", SevIO_OnGetAllData);
		}
		ISevModule vmModule = GetSevModule();
		if (vmModule != null)
		{
			WeakEventManager<ISevModule, EventArgs>.RemoveHandler(vmModule, "ModuleParamChanged", ModuleParamCallBack);
		}
	}

	public void UpdateSource()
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
			else if (!(SevSolution.Instance?[BindingPath] is ISevIO source))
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
					//IL_0014: Unknown result type (might be due to invalid IL or missing references)
					try
					{
						NumProperty = SwitchValue(ParamType, ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]]);
					}
					catch (SevCoreException ex2)
					{
						LogHelper.frontedLog.Error((object)(ex2.errorCode + ":" + ex2.errorMessage));
						LogHelper.frontedLog.Error((object)ex2.Message);
						LogHelper.frontedLog.Error((object)ex2.StackTrace);
					}
					catch (Exception ex3)
					{
						LogHelper.frontedLog.Error((object)ex3);
					}
					iTaskCount--;
				});
			}
			else
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", SevIO_OnGetAllData);
				WeakEventManager<ISevIO, EventArgs>.AddHandler(source, "ValueChanged", SevIO_OnGetAllData);
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		if (e is ValueEventArgs e2)
		{
			string result = GetSevIOValue(e2.Value, e2.ValueType);
			Dispatcher.Invoke(() =>
			{
				Text = result;
			});
		}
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
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			iTaskCount++;
			try
			{
				NumProperty = SwitchValue(ParamType, ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]]);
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

	private string SwitchValue(Pattern paramType, string inputValue)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		string result = "0";
		if ((int)paramType != 0)
		{
			if ((int)paramType == 1)
			{
				double result2 = 0.0;
				if (double.TryParse(inputValue, out result2))
				{
					result = result2.ToString();
				}
			}
		}
		else
		{
			int result3 = 0;
			if (int.TryParse(inputValue, out result3))
			{
				result = result3.ToString();
			}
		}
		return result;
	}
}
