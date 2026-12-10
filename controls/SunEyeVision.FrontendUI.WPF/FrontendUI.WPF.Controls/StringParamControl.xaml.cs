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
using SunEyeVision.Frontend.Base;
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

[TemplatePart(Name = "StringTextBox", Type = typeof(StringTextBox))]
public partial class StringParamControl : BaseControl, IComponentConnector
{
	private StringTextBox StringTextBox;

	private Pattern _paramType;

	private IParamItem _paramItem;

	private IParamItem[] _paramItems;

	private int _paramItemIndex = 0;

	private const int _globalVariableModulenNode = 13000;

	private const string _globalSciptKey = "GlobalScipt-";

	public static string CValueType = "string";

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	private string myVar = "";

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(StringParamControl), new PropertyMetadata((object)null));

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("TextSource", typeof(object), typeof(StringParamControl), new PropertyMetadata(null, OnTextSourceChanged));

	private string _globalVariableModuleKey = string.Empty;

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

	public string StringParamProperty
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
				OnPropertyChanged("StringParamProperty");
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

	public object TextSource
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
					TextSource = SevSolution.Instance?[value];
				}
				else
				{
					TextSource = null;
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

	private static void OnTextSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StringParamControl stringParamControl = (StringParamControl)d;
		ISevIO vmIO = e.OldValue as ISevIO;
		ISevIO vmIO2 = e.NewValue as ISevIO;
		if (vmIO != null)
		{
			stringParamControl.RemoveTextSource();
		}
		if (e.NewValue != null)
		{
			stringParamControl._bingdingPath = ((vmIO2 != null) ? vmIO2.FullName : e.NewValue.ToString());
			stringParamControl.UpdateTextSource();
		}
		else
		{
			stringParamControl._bingdingPath = null;
		}
	}

	public StringParamControl()
	{
		InitializeComponent();
		Text = "";
		ValueType = "string";
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			RemoveTextSource();
		};
		Loaded += (object s, RoutedEventArgs e) =>
		{
			UpdateTextSource();
		};
		SetBinding(TextProperty, new Binding("StringParamProperty")
		{
			Source = this,
			Mode = BindingMode.TwoWay
		});
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		StringTextBox = (StringTextBox)template.FindName("StringTextBox", this);
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[7] { "Foreground", "Margin", "Font", "Background", "BindingPath", "OverRideWidth", "FitSize" };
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
		if (13000 == BindingDataContext?.NodeId)
		{
			GetGlobalVarParamUnit();
			return;
		}
		_paramItems = BindingDataContext.Value as IParamItem[];
		if (_paramItems != null && _paramItems.Length != 0)
		{
			_paramItem = _paramItems[_paramItems.Length - 1];
			_paramItemIndex = _paramItems.ToList().IndexOf(_paramItem);
		}
		else
		{
			_paramItem = BindingDataContext.Value as IParamItem;
		}
		Text = ((_paramItem != null) ? (_paramItem.DisplayNameA + ": ") : string.Empty);
		if (_paramItem != null)
		{
			_paramItem.GetParamUnit();
			Text = _paramItem.Value;
			_paramItem.SetValueCompleted += SetValue_Completed;
		}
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
			try
			{
				value = GrobalVariableHelper.GetGlobalVar(DataSourceHelper.RemoveExternParentheses(strs[1]));
				StringParamProperty = value;
			}
			catch (Exception ex)
			{
				StringParamProperty = "";
				LogHelper.frontedLog.Error((object)ex);
			}
			iTaskCount--;
		});
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		if (Width < 1.0 && _size.Width == 1.0)
		{
			Width = _size.Width;
		}
		Height = double.NaN;
	}

	private void SetValue_Completed(object sender, EventArgs e)
	{
		if (_paramItem != null)
		{
			_paramItem.GetParamUnit();
			Text = _paramItem.Value;
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		if (StringTextBox != null)
		{
			StringTextBox.KeyUp += StringTextBox_KeyUp;
			StringTextBox.LostKeyboardFocus += StringTextBox_LostKeyboardFocus;
			StringTextBox.LostFocus += StringTextBox_LostFocus;
			StringTextBox.SetBinding(TextBox.TextProperty, new Binding("Text")
			{
				Source = this
			});
			WorkStatusChanged -= StringParamControl_WorkStatusChanged;
			WorkStatusChanged += StringParamControl_WorkStatusChanged;
		}
	}

	private void StringTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath) || StringTextBox == null || !StringTextBox.Valid || !BindingPath.Contains(GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				return;
			}
			string[] array = BindingPath.Split('.');
			if (array != null && array.Length == 2)
			{
				object obj = SevSolution.Instance?[array[0]];
				if (!(StringTextBox.Value == Text) || !(Text != "0"))
				{
					GrobalVariableHelper.SetGlobalVar(DataSourceHelper.RemoveExternParentheses(array[1]), StringTextBox.Value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
		if (StringTextBox != null)
		{
			StringTextBox.KeyUp -= StringTextBox_KeyUp;
			StringTextBox.LostKeyboardFocus -= StringTextBox_LostKeyboardFocus;
			StringTextBox.LostFocus -= StringTextBox_LostFocus;
			BindingOperations.ClearBinding(StringTextBox, TextBox.TextProperty);
			WorkStatusChanged -= StringParamControl_WorkStatusChanged;
		}
	}

	private void StringParamControl_WorkStatusChanged(object sender, ProcessStatusArgs e)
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

	private void StringTextBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath) || StringTextBox == null)
			{
				return;
			}
			bool valid = StringTextBox.Valid;
			if (!valid)
			{
				return;
			}
			if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				string[] array = BindingPath.Split('.');
				if (array != null && array.Length == 2)
				{
					object obj = SevSolution.Instance?[array[0]];
					if (!(StringTextBox.Value == Text) || !(Text != "0"))
					{
						GrobalVariableHelper.SetGlobalVar(DataSourceHelper.RemoveExternParentheses(array[1]), StringTextBox.Value);
					}
				}
				return;
			}
			Exception ex = null;
			if (!valid)
			{
				SevMessageBox.Show("值错误", (ex == null) ? "设置数值错误" : string.Format(SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_ErrorInfo"), ex.Message), MessageIcons.Error, isTranslate: true);
			}
			else
			{
				if (string.IsNullOrWhiteSpace(BindingPath))
				{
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
				if (!string.IsNullOrWhiteSpace(text))
				{
					object obj2 = SevSolution.Instance?[text];
					if (obj2 != null)
					{
						((IUserStringData)(obj2 as ISevModule).Params)[array2[array2.Length - 1]] = StringTextBox.Text;
					}
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error((object)ex2);
		}
	}

	private void StringTextBox_KeyUp(object sender, KeyEventArgs e)
	{
		if (e != null && e.Key == Key.Return)
		{
			Focus();
		}
	}

	public void RemoveTextSource()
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

	public void UpdateTextSource()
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
				string bindingPath = BindingPath;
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
						StringParamProperty = ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]];
					}
					catch (SevCoreException ex2)
					{
						LogHelper.frontedLog.Error((object)ex2);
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
				StringParamProperty = ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]];
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
			iTaskCount--;
		});
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		ValueEventArgs valueEventArgs;
		if ((valueEventArgs = e as ValueEventArgs) != null)
		{
			Dispatcher.Invoke(() =>
			{
				Text = GetSevIOValue(valueEventArgs.Value, valueEventArgs.ValueType);
			});
		}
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
}
