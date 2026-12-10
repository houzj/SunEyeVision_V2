using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using SunEyeVision.Data;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Frontend.Base;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.WPF.Extension;
using SunEyeVision.FrontendUI.WPF.Helper;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public sealed class Label : BaseControl
{
	private readonly List<Formatter> _formatters = new List<Formatter>();

	private const string FormatDecimalPattern = "<%(\\d+d|\\d+\\.\\d+f|s)>";

	private const int MaxLen = 256;

	private string _format;

	private string _orginFormat;

	private bool _isvalid;

	private string _formatmsg = string.Empty;

	private string _outputFormat = string.Empty;

	private EnumValueType _vtype = (EnumValueType)0;

	private const int _globalVariableModulenNode = 13000;

	private const string _globalSciptKey = "GlobalScipt-";

	private static readonly string solutionPathKey;

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	public static readonly DependencyProperty ValueTypeSourceProperty;

	private string myVar = "Label";

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty TextDataSourceProperty;

	public static readonly DependencyProperty TextSourceProperty;

	public static readonly DependencyProperty FormatSourceProperty;

	private string _globalVariableModuleKey = string.Empty;

	public object ValueTypeSource
	{
		get
		{
			return GetValue(ValueTypeSourceProperty);
		}
		set
		{
			SetValue(ValueTypeSourceProperty, value);
		}
	}

	public EnumValueType LabelValueType
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			return _vtype;
		}
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (_vtype == value)
			{
				return;
			}
			_vtype = value;
			ValueType = Resource.EnumValueTypeConvertsToString(_vtype);
			try
			{
				if (IsDesignMode)
				{
					BindingPath = null;
				}
				if (!IsDesignMode || !IsLoaded)
				{
					return;
				}
				Format = null;
			}
			catch
			{
			}
			OnPropertyChanged("LabelValueType");
		}
	}

	public string Format
	{
		get
		{
			return _format;
		}
		set
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Expected Obj, but got Unknown
			if (!string.IsNullOrEmpty(value) && value.Length > 256)
			{
				XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("Format"));
				SevMessageBox.Show("Lang_ParamErr", "Lang_ContentLong", MessageIcons.Warning, isTranslate: true);
			}
			else if (!(_format == value))
			{
				_orginFormat = _format;
				_format = value;
				if (IsDesignMode && this.IsInDesignMode())
				{
					SetValueToXaml("Format", value);
				}
				_formatmsg = string.Empty;
				FormatSource = value;
				if (_orginFormat == null && !IsDesignMode)
				{
					UpdateTextSourceFromFirstLaodWindow();
				}
			}
		}
	}

	public string LabelProperty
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
				OnPropertyChanged("LabelProperty");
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

	public object TextDataSource
	{
		get
		{
			return GetValue(TextDataSourceProperty);
		}
		set
		{
			SetValue(TextDataSourceProperty, value);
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
			if (!(base.BindingPath != value))
			{
				return;
			}
			base.BindingPath = value;
			SetValueToXaml("BindingPath", value);
			if (!string.IsNullOrEmpty(value))
			{
				if (value == solutionPathKey)
				{
					TextSource = value;
				}
				else
				{
					TextSource = SevSolution.Instance?[value];
				}
			}
			else
			{
				TextSource = null;
			}
		}
	}

	public object FormatSource
	{
		get
		{
			return GetValue(FormatSourceProperty);
		}
		set
		{
			SetValue(FormatSourceProperty, value);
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

	static Label()
	{
		solutionPathKey = "SolutionPath";
		ValueTypeSourceProperty = DependencyProperty.Register("ValueTypeSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnValueTypeSourceChanged));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(Label), new PropertyMetadata("Label"));
		TextDataSourceProperty = DependencyProperty.Register("TextDataSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnTextDataSourceChanged));
		TextSourceProperty = DependencyProperty.Register("TextSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnTextSourceChanged));
		FormatSourceProperty = DependencyProperty.Register("FormatSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnFormatSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(Label));
	}

	public Label()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		ValueType = Resource.EnumValueTypeConvertsToString(LabelValueType);
		SetBinding(TextProperty, new Binding("LabelProperty")
		{
			Source = this,
			Mode = BindingMode.TwoWay
		});
		WeakEventManager<IControlsActionHelper, EventArgs>.RemoveHandler(ControlsActionHelper.Instance, "ControlsActionEvnetChangedCallBack", Label_ControlsActionEvnetChangedCallBack);
		WeakEventManager<IControlsActionHelper, EventArgs>.AddHandler(ControlsActionHelper.Instance, "ControlsActionEvnetChangedCallBack", Label_ControlsActionEvnetChangedCallBack);
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		RemoveTextSource(BindingPath);
		WeakEventManager<IControlsActionHelper, EventArgs>.RemoveHandler(ControlsActionHelper.Instance, "ControlsActionEvnetChangedCallBack", Label_ControlsActionEvnetChangedCallBack);
	}

	protected override void OnValueChanged()
	{
		base.OnValueChanged();
		if (BindingDataContext == null)
		{
			return;
		}
		if (!_isvalid)
		{
			Text = _formatmsg;
			return;
		}
		string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
		string text;
		if (_formatters.Count <= 0)
		{
			text = _outputFormat;
		}
		else
		{
			object[] args = _formatters.Select((Formatter p) => p.GetValue(BindingDataContext.Value)).ToArray();
			text = string.Format(format, args);
		}
		Text = text;
	}

	private void Label_BindingDataContextChanged(object sender, EventArgs e)
	{
		if (!IsLoaded || !IsDesignMode)
		{
			return;
		}
		Format = string.Empty;
		if (BindingDataContext != null)
		{
			Format = SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure(BindingDataContext.FilterName) + ":";
			switch (BindingDataContext.Type)
			{
			case "int":
				Format += "<%0d>";
				break;
			case "float":
				Format += "<%1.3f>";
				break;
			case "string":
				Format += "<%s>";
				break;
			}
		}
	}

	private void Label_BindingDataChanged(string bingdingPath)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(bingdingPath) || !IsLoaded || !IsDesignMode)
			{
				return;
			}
			if (bingdingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				string[] array = bingdingPath.Split('.');
				if (array == null || array.Length != 2)
				{
					return;
				}
				Format = DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(array[1])) + ":";
			}
			else if (bingdingPath.Contains(solutionPathKey))
			{
				Format = SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_SolutionPath") + ":";
			}
			else
			{
				string[] array2 = bingdingPath.Split('.');
				if (array2 == null)
				{
					return;
				}
				int num = array2.Length;
				if (num < 2)
				{
					return;
				}
				Format = SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure(DataSourceHelper.RemoveExternParentheses(array2[num - 1])) + ":";
			}
			switch (ValueType)
			{
			case "int":
				Format += "<%0d>";
				break;
			case "float":
				Format += "<%1.3f>";
				break;
			case "string":
				Format += "<%s>";
				break;
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[7] { "Foreground", "Margin", "Font", "Text", "Format", "LabelValueType", "BindingPath" };
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		double width = (Height = double.NaN);
		Width = width;
	}

	public bool ValidFormat(string format, out string msg)
	{
		try
		{
			_formatters.Clear();
			_outputFormat = string.Empty;
			msg = string.Empty;
			if (string.IsNullOrEmpty(format) || format.Trim() == string.Empty)
			{
				msg = string.Format("{0}:{1}!", SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_InputEpt"));
				return false;
			}
			_outputFormat = format;
			MatchCollection matchCollection = Regex.Matches(format, "<%(\\d+d|\\d+\\.\\d+f|s)>");
			if (Regex.IsMatch(format, "\\{\\d+\\}"))
			{
				msg = string.Format("{0}:{1}!", SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_UnSptChar"));
				return false;
			}
			bool flag = false;
			foreach (object item in matchCollection)
			{
				string text = item.ToString();
				text = text.Substring(1);
				text = text.Substring(0, text.Length - 1);
				Formatter formatter = new Formatter
				{
					Format = text
				};
				_formatters.Add(formatter);
				if (!flag)
				{
					int[] source = DecimalFormatter.GeInt(formatter.Format);
					if (source.Any((int p) => p > 10))
					{
						flag = true;
					}
				}
			}
			if (flag && IsDesignMode)
			{
				SevMessageBox.Show("Format Check", "Lang_Truncate", MessageIcons.Warning, isTranslate: true);
			}
			int index = 0;
			if (_formatters.Count <= 0)
			{
				msg = string.Format("{0}:{1}!", SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("Lang_Err"), SunEyeVision.FrontendUI.WPF.Helper.ResourceBinding.FindResoure("无效的格式化字符串"));
				return false;
			}
			_outputFormat = Regex.Replace(format, "<%(\\d+d|\\d+\\.\\d+f|s)>", (Match m) => $"{{{index++}}}");
			return true;
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
			msg = string.Empty;
			return false;
		}
	}

	private void GetGlobalVarParamUnit()
	{
		if (string.IsNullOrWhiteSpace(BindingPath) || string.IsNullOrWhiteSpace(Format) || string.IsNullOrWhiteSpace(_outputFormat) || !BindingPath.Contains(GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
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
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				value = GrobalVariableHelper.GetGlobalVar(DataSourceHelper.RemoveExternParentheses(strs[1]));
				if (!_isvalid)
				{
					LabelProperty = _formatmsg;
				}
				else
				{
					string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
					LabelProperty = ((_formatters.Count > 0) ? string.Format(format, (Resource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(value)) ? value : System.Convert.ToDouble(value).toString(_formatters[0].Format)) : _outputFormat);
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
			iTaskCount--;
		});
	}

	private void GetSolutionPath()
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrWhiteSpace(BindingPath) && !string.IsNullOrWhiteSpace(Format) && !string.IsNullOrWhiteSpace(_outputFormat) && BindingPath.Contains(solutionPathKey))
		{
			string text = SevSolution.Instance?.SolutionPath;
			string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
			Text = ((_formatters.Count > 0) ? string.Format(format, (Resource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(text)) ? text : System.Convert.ToDouble(text).toString(_formatters[0].Format)) : _outputFormat);
		}
	}

	internal void ClearTextForCalculator()
	{
		Dictionary<string, float> dicKeyValues = GetDefaultValueOneCalculators();
		if (dicKeyValues == null || Enumerable.Count(dicKeyValues) == 0)
		{
			return;
		}
		Dispatcher.BeginInvoke((Action)(() =>
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			string text = Text;
			if (!string.IsNullOrWhiteSpace(text))
			{
				int num = text.LastIndexOf(':');
				if (num == -1)
				{
					string text2 = "0";
					string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
					Text = ((_formatters.Count > 0) ? string.Format(format, (Resource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(text2)) ? text2 : System.Convert.ToDouble(text2).toString(_formatters[0].Format)) : _outputFormat);
				}
				else
				{
					int num2 = text.IndexOf(':');
					string text3 = text.Substring(num2 + 1);
					string text4 = "";
					if (text3.IndexOf(':') == -1 || text3.IndexOf(';') == -1)
					{
						if (!dicKeyValues.TryGetValue(text.Substring(0, num2), out var value))
						{
							return;
						}
						text4 = value.ToString();
					}
					else
					{
						string[] array = text3.Split(';');
						if (array == null || array.Count() == 0)
						{
							return;
						}
						int num3 = array.Count();
						for (int num4 = 0; num4 < num3; num4++)
						{
							if (!string.IsNullOrWhiteSpace(array[num4]))
							{
								string[] array2 = array[num4].Split(':');
								if (array2 != null && array2.Count() >= 2)
								{
									if (dicKeyValues.TryGetValue(array2[0], out var value2))
									{
										array[num4] = array2[0] + ":" + value2;
									}
									text4 = text4 + array[num4] + ";";
								}
							}
						}
					}
					Text = text.Substring(0, num2) + ":" + text4;
				}
			}
		}));
	}

	internal bool CheckBindingPath(string inputPath)
	{
		bool result = false;
		if (string.IsNullOrWhiteSpace(inputPath) || string.IsNullOrWhiteSpace(BindingPath))
		{
			return result;
		}
		return BindingPath.Contains(inputPath);
	}

	public void CheckClearForCalculator(string ModuleName)
	{
		if (string.IsNullOrWhiteSpace(ModuleName))
		{
			if (!(GetSevModule() is SevModule { StrModuleName: not null } vmModule) || !vmModule.StrModuleName.Equals("CalculatorModule"))
			{
				return;
			}
		}
		else if (!CheckBindingPath(ModuleName))
		{
			return;
		}
		ClearTextForCalculator();
	}

	private Dictionary<string, float> GetDefaultValueOneCalculators()
	{
		Dictionary<string, float> result = null;
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return result;
		}
		if (BindingPath.EndsWith(".ModuStatus"))
		{
			return result;
		}
		string bindingPath = BindingPath;
		string[] array = BindingPath.Split('.');
		if (array == null || array.Length < 3)
		{
			return result;
		}
		int num = array.Length - 1;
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
		object obj = SevSolution.Instance?[text];
		if (obj == null)
		{
			return result;
		}
		if (obj == null || !(obj is SevModule) || (obj as SevModule).StrModuleName == null)
		{
			return result;
		}
		if (!(obj as SevModule).StrModuleName.Equals("CalculatorModule"))
		{
			return result;
		}
		IBottomCommand bottomCommand = new AlgorithmTabRoot((obj as SevModule).Params)?.FindBaseNodeByName("CalculatorPro") as IBottomCommand;
		string[] obj2 = new string[2]
		{
			"GetInitialValueCommand",
			DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(array[array.Length - 1]))
		};
		object obj3 = bottomCommand?.ExecuteFunction(obj2);
		if (obj3 != null && obj3 is Dictionary<string, float>)
		{
			result = obj3 as Dictionary<string, float>;
		}
		return result;
	}

	private ISevModule GetSevModule()
	{
		ISevModule result = null;
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return result;
		}
		string[] array = BindingPath.Split('.');
		if (array == null || array.Length < 3)
		{
			return result;
		}
		int num = array.Length - 1;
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

	private static void OnValueTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Label label = (Label)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			label._vtype = Resource.StringToEnumValueTypeConverts(newValue.ToString());
			label.ValueType = Resource.EnumValueTypeConvertsToString(label._vtype);
		}
		else
		{
			label._vtype = (EnumValueType)0;
			label.ValueType = "string";
		}
	}

	private void TryValidFormat(string orgin)
	{
		try
		{
			_isvalid = ValidFormat(_format, out _formatmsg);
		}
		catch
		{
			SevMessageBox.Show("Lang_ParamErr", "Lang_InvalidValue", MessageIcons.Warning, isTranslate: true);
			_format = orgin;
			ValidFormat(_format, out _formatmsg);
		}
	}

	private static void OnTextDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Label label = (Label)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			label.Text = newValue.ToString();
		}
		else
		{
			label.Text = "Label";
		}
	}

	private static void OnTextSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Label label = (Label)d;
		ISevIO vmIO = e.OldValue as ISevIO;
		ISevIO vmIO2 = e.NewValue as ISevIO;
		if (e.OldValue != null)
		{
			label.RemoveTextSource(vmIO?.FullName);
		}
		label._bingdingPath = null;
		if (e.NewValue != null)
		{
			label._bingdingPath = ((vmIO2 != null) ? vmIO2.FullName : e.NewValue.ToString());
			label.Label_BindingDataChanged(label._bingdingPath);
			label.UpdateTextSource();
		}
	}

	private static void OnFormatSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Label label = (Label)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			label._orginFormat = oldValue.ToString();
		}
		if (newValue != null)
		{
			label._format = newValue.ToString();
			label.OnPropertyChanged("Format");
			label.TryValidFormat(label._orginFormat);
		}
		else
		{
			label._format = null;
		}
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
		WorkStatusChanged -= Label_WorkStatusChanged;
		WorkStatusChanged += Label_WorkStatusChanged;
	}

	private void Label_WorkStatusChanged(object sender, ProcessStatusArgs e)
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

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
		WorkStatusChanged -= Label_WorkStatusChanged;
	}

	public void RemoveTextSource(string tempBindingPath)
	{
		if (!string.IsNullOrWhiteSpace(tempBindingPath) && SevSolution.Instance?[tempBindingPath] is ISevIO { Owner: not null } vmIO)
		{
			if (vmIO.Owner.SubscribeCount > 0)
			{
				vmIO.Owner.SubscribeCount--;
			}
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
		}
	}

	public void UpdateTextSource()
	{
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
		{
			GetGlobalVarParamUnit();
		}
		else if (BindingPath.Contains(solutionPathKey))
		{
			GetSolutionPath();
		}
		else if (!(SevSolution.Instance?[BindingPath] is ISevIO vmIO))
		{
			string[] strs = BindingPath.Split('.');
			if (strs == null)
			{
				return;
			}
			int len = strs.Length;
			if (len < 3)
			{
				return;
			}
			object vMModule = SevSolution.Instance?[strs[0] + "." + strs[1]];
			if (vMModule == null)
			{
				return;
			}
			Dispatcher.BeginInvoke((Action)(() =>
			{
				//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
				try
				{
					string text = ((IUserStringData)(vMModule as ISevModule).Params)[strs[len - 1]];
					if (!_isvalid)
					{
						Text = _formatmsg;
					}
					else
					{
						string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
						Text = ((_formatters.Count > 0) ? string.Format(format, (Resource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(text)) ? text : System.Convert.ToDouble(text).toString(_formatters[0].Format)) : _outputFormat);
					}
				}
				catch (Exception ex)
				{
					LogHelper.frontedLog.Error((object)ex);
				}
			}));
		}
		else if (vmIO.Owner != null)
		{
			vmIO.Owner.SubscribeCount++;
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			if (Text != "Label")
			{
				Text = "Label";
			}
		}
	}

	private void UpdateTextSourceFromFirstLaodWindow()
	{
		if (!string.IsNullOrWhiteSpace(BindingPath))
		{
			if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				GetGlobalVarParamUnit();
			}
			else if (BindingPath.Contains(solutionPathKey))
			{
				GetSolutionPath();
			}
		}
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		ValueEventArgs valueEventArgs;
		if ((valueEventArgs = e as ValueEventArgs) == null || valueEventArgs.Value == null || string.IsNullOrWhiteSpace(valueEventArgs.ValueType) || valueEventArgs.ValueType != ValueType)
		{
			return;
		}
		Dispatcher.Invoke(() =>
		{
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!_isvalid)
				{
					Text = _formatmsg;
				}
				else if (valueEventArgs.ValueType == "string")
				{
					string allSevIOValue = GetAllSevIOValue(valueEventArgs.Value, valueEventArgs.ValueType);
					string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
					Text = ((_formatters.Count > 0) ? string.Format(format, (Resource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(allSevIOValue)) ? allSevIOValue : System.Convert.ToDouble(allSevIOValue).toString(_formatters[0].Format)) : _outputFormat);
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (ValueType == "int" || ValueType == "float")
					{
						if (valueEventArgs.Value is Array array)
						{
							foreach (object item in array)
							{
								if (item != null)
								{
									stringBuilder.Append(System.Convert.ToDouble(item.ToString()).toString(_formatters[0].Format)).Append(";");
								}
							}
						}
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Remove(stringBuilder.Length - 1, 1);
						}
						string arg = stringBuilder.ToString();
						string format2 = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
						Text = ((_formatters.Count > 0) ? string.Format(format2, arg) : _outputFormat);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
			}
		});
	}

	private void Label_ControlsActionEvnetChangedCallBack(object sender, EventArgs e)
	{
		if (e is ControlActionEventArgs { ParamName: "ResetLabelControlShow" } e2)
		{
			CheckClearForCalculator(e2.ParamValue);
		}
	}
}
