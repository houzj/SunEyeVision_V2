using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.AppInterface;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.PlatformSDKCS;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("字符设置", "基础", IndexGroup = 11)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "OverRideWidth", DisplayNameA = "OverRideWidth", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 2)]
[TemplatePart(Name = "StringTextBox", Type = typeof(StringTextBox))]
public partial class StringParamControl : BaseControl, IComponentConnector
{
	private StringTextBox StringTextBox;

	private CommonResource.Pattern _paramType;

	private IParamItem _paramItem;

	private IParamItem[] _paramItems;

	private int _paramItemIndex = 0;

	public static string CValueType = "string";

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	private string myVar = "";

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(StringParamControl), new PropertyMetadata((object)null));

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("TextSource", typeof(object), typeof(StringParamControl), new PropertyMetadata(null, OnTextSourceChanged));

	[MinMaxValidationRule(1.0, 10000.0)]
	public double OverRideWidth
	{
		get
		{
			return Width;
		}
		set
		{
			Width = value;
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

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "BindingPath", DisplayNameA = "BindingPath", SortNumberA = 0)]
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
					TextSource = SevSolution.Instance?[value];
				}
				else
				{
					TextSource = null;
				}
				if (IsDesignMode)
				{
					SetValueToXaml("BindingPath", value);
					OnPropertyChanged("BindingPath");
				}
			}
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
		HidePropertyLstA.Add(new FilterProperty("Size", "Size", "Layout"));
		HidePropertyLstA.Add(new FilterProperty("AutoStrechA", "", ""));
	}

	private static void OnTextSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		StringParamControl stringParamControl = (StringParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			stringParamControl.RemoveTextSource();
		}
		if (newValue != null)
		{
			if (newValue is ISevFullPath vmFullPath)
			{
				stringParamControl._bingdingPath = vmFullPath.FullPath;
			}
			else
			{
				stringParamControl._bingdingPath = newValue.ToString();
			}
			stringParamControl.UpdateTextSource();
		}
		else
		{
			stringParamControl._bingdingPath = null;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		StringTextBox = (StringTextBox)template.FindName("StringTextBox", this);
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
				value = GrobalVariableHelper.GetGlobalVar(13000u, DataSourceHelper.RemoveExternParentheses(strs[1]));
				StringParamProperty = value;
			}
			catch (Exception message)
			{
				StringParamProperty = "";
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
				StringParamProperty = value;
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
				StringParamProperty = "";
			}
			iTaskCount--;
		});
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		if (Width < 1.0 && Size.Width == 1.0)
		{
			Width = Size.Width;
		}
		Height = double.NaN;
		OnPropertyChanged("OverRideWidth");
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
		}
	}

	private void StringTextBox_LostFocus(object sender, RoutedEventArgs e)
	{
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
		}
	}

	private void StringTextBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath) || StringTextBox == null || StringTextBox.Value == StringParamProperty)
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
					GrobalVariableHelper.SetGlobalVar(13000u, array[1], StringTextBox.Value);
					StringParamProperty = StringTextBox.Value;
				}
				return;
			}
			Exception ex = null;
			if (!valid)
			{
				SevMessageBox.Show("值错误", (ex == null) ? "设置数值错误" : string.Format(ResourceBinding.FindResoure("Lang_ErrorInfo"), ex.Message), MessageIcons.Error, isTranslate: true);
			}
			else
			{
				if (string.IsNullOrWhiteSpace(BindingPath))
				{
					return;
				}
				string bindingPath = BindingPath;
				string[] array2 = bindingPath.Split('.');
				if (array2 == null || array2.Length < 2)
				{
					return;
				}
				string text = array2[array2.Length - 1];
				string localVariableModuleFullName = bindingPath.Replace($".{text}", "");
				ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
				if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
				{
					GrobalVariableHelper.SetGlobalVar(loaclVariableFromFullNamePath.ID, text, StringTextBox.Value);
					StringParamProperty = StringTextBox.Value;
				}
				else
				{
					if (array2 == null || array2.Length < 4)
					{
						return;
					}
					int num = array2.Length - 2;
					string text2 = "";
					for (int i = 0; i < num; i++)
					{
						text2 = text2 + array2[i] + ".";
					}
					text2 = text2.TrimEnd('.');
					if (!string.IsNullOrWhiteSpace(text2))
					{
						object obj = SevSolution.Instance?[text2];
						if (obj != null)
						{
							((IUserStringData)(obj as ISevModule).Params)[array2[array2.Length - 1]] = StringTextBox.Text;
							StringParamProperty = StringTextBox.Value;
						}
					}
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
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
		if (IsDesignMode || string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
		{
			if (SevSolution.Instance?[BindingPath] is ISevIO source)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.CloseGlobaleVarReport();
			}
		}
		else
		{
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
			string text = array[array.Length - 2];
			string localVariableModuleFullName = bindingPath.Replace($".{arg}", "");
			ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				if (SevSolution.Instance?[BindingPath] is ISevIO source2)
				{
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source2, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
					FrontendWindowData.Instance.CloseLocalVarReport(loaclVariableFromFullNamePath);
				}
			}
			else
			{
				ISevModule vmModule = GetSevModule();
				if (vmModule != null)
				{
					WeakEventManager<ISevModule, EventArgs>.RemoveHandler(vmModule, "ModuleParamChanged", ModuleParamCallBack);
				}
			}
		}
	}

	public void UpdateTextSource()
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
				string text2 = strs[strs.Length - 2];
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
				}
				else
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
							StringParamProperty = ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]];
						}
						catch (SevCoreException ex)
						{
							LogHelper.frontedLog.Error(ex.errorCode + ":" + ex.errorMessage);
							LogHelper.frontedLog.Error(ex.Message);
							LogHelper.frontedLog.Error(ex.StackTrace);
						}
						catch (Exception message2)
						{
							LogHelper.frontedLog.Error(message2);
						}
						iTaskCount--;
					});
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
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
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		ValueEventArgs valueEventArgs;
		if ((valueEventArgs = e as ValueEventArgs) != null)
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				Text = GetSevIOValue(valueEventArgs.Value, valueEventArgs.ValueType);
			}));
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
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		return result;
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
				string value = GetFirstGlobaleVarDynamicSevIOValue(varItem.ValueArray, varItem.Type);
				Dispatcher.BeginInvoke((Action)(() =>
				{
					StringParamProperty = value;
				}));
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}
}
