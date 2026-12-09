using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using SunEyeVision.Log;
using SunEyeVision.UIHelper.Extern;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.FrontendUI.Design.Helper;
using SunEyeVision.PropertyGrid.Tools.Helper;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("文本框", "基础", IndexGroup = 6)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 1)]
public class Label : BaseControl
{
	private readonly List<Formatter> _formatters = new List<Formatter>();

	private const string FormatDecimalPattern = "<%(\\d+d|\\d+\\.\\d+f|s)>";

	private string _format;

	private string _orginFormat;

	private bool _isvalid;

	private string _formatmsg = string.Empty;

	private string _outputFormat = string.Empty;

	private CommonResource.EnumValueType _vtype = CommonResource.EnumValueType.stringType;

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	private bool _isCleanBindingInfoing = false;

	private string dfColorValue = "#FFE6E6E6";

	public static readonly DependencyProperty ValueTypeSourceProperty;

	public static readonly DependencyProperty LabelPropertyProperty;

	public static readonly DependencyProperty DefaultShowValueProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty TextDataSourceProperty;

	public static readonly DependencyProperty TextSourceProperty;

	public static readonly DependencyProperty BindingSourceProperty;

	public static readonly DependencyProperty FormatSourceProperty;

	public static readonly DependencyProperty IsSubControlProperty;

	public static readonly DependencyProperty ColorConditionListProperty;

	public static readonly DependencyProperty TextForegroundProperty;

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

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "LabelValueType", DisplayNameA = "LabelValueType", SortNumberA = 0)]
	public CommonResource.EnumValueType LabelValueType
	{
		get
		{
			return _vtype;
		}
		set
		{
			if (_vtype == value)
			{
				return;
			}
			_vtype = value;
			ValueType = CommonResource.EnumValueTypeConvertsToString(_vtype);
			try
			{
				if (IsDesignMode)
				{
					if (BindingPath != null)
					{
						ReflectionHelper.SetPropertyValue(this, "BindingPath", null);
					}
					if (IsLoaded && Format != null)
					{
						ReflectionHelper.SetPropertyValue(this, "Format", null);
					}
				}
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			OnPropertyChanged("LabelValueType");
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "Format", DisplayNameA = "Format", SortNumberA = 2)]
	[MaxLengthStringValidationRuleAttributes(1.0, 256.0, false, false, "")]
	public string Format
	{
		get
		{
			return _format;
		}
		set
		{
			if (!(_format == value))
			{
				_orginFormat = _format;
				_format = value;
				if (IsDesignMode && UIExtern.IsInDesignMode(this))
				{
					SetValueToXaml("Format", value);
				}
				_formatmsg = string.Empty;
				FormatSource = value;
				OnPropertyChanged("Format");
			}
		}
	}

	public string LabelProperty
	{
		get
		{
			return (string)GetValue(LabelPropertyProperty);
		}
		set
		{
			SetValue(LabelPropertyProperty, value);
		}
	}

	public string DefaultShowValue
	{
		get
		{
			return (string)GetValue(DefaultShowValueProperty);
		}
		set
		{
			SetValue(DefaultShowValueProperty, value);
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "Text", DisplayNameA = "Text", SortNumberA = 3)]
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
			if (!(base.BindingPath != value))
			{
				return;
			}
			base.BindingPath = value;
			if (!_isCleanBindingInfoing)
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (value == "SolutionPath")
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
			if (IsDesignMode)
			{
				SetValueToXaml("BindingPath", value);
				OnPropertyChanged("BindingPath");
			}
		}
	}

	public string BindingSource
	{
		get
		{
			return (string)GetValue(BindingSourceProperty);
		}
		set
		{
			SetValue(BindingSourceProperty, value);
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

	public bool IsSubControl
	{
		get
		{
			return (bool)GetValue(IsSubControlProperty);
		}
		set
		{
			SetValue(IsSubControlProperty, value);
		}
	}

	public ObservableCollection<ColorConditionInfo> ColorConditionList
	{
		get
		{
			return (ObservableCollection<ColorConditionInfo>)GetValue(ColorConditionListProperty);
		}
		set
		{
			SetValue(ColorConditionListProperty, value);
		}
	}

	public Brush TextForeground
	{
		get
		{
			return (Brush)GetValue(TextForegroundProperty);
		}
		set
		{
			SetValue(TextForegroundProperty, value);
		}
	}

	static Label()
	{
		ValueTypeSourceProperty = DependencyProperty.Register("ValueTypeSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnValueTypeSourceChanged));
		LabelPropertyProperty = DependencyProperty.Register("LabelProperty", typeof(string), typeof(Label), new PropertyMetadata("Label"));
		DefaultShowValueProperty = DependencyProperty.Register("DefaultShowValue", typeof(string), typeof(Label), new PropertyMetadata("Label", OnDefaultShowValueChanged));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(Label), new PropertyMetadata("Label"));
		TextDataSourceProperty = DependencyProperty.Register("TextDataSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnTextDataSourceChanged));
		TextSourceProperty = DependencyProperty.Register("TextSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnTextSourceChanged));
		BindingSourceProperty = DependencyProperty.Register("BindingSource", typeof(string), typeof(Label), new PropertyMetadata(string.Empty, OnBindingSourceChanged));
		FormatSourceProperty = DependencyProperty.Register("FormatSource", typeof(object), typeof(Label), new PropertyMetadata(null, OnFormatSourceChanged));
		IsSubControlProperty = DependencyProperty.Register("IsSubControl", typeof(bool), typeof(Label), new PropertyMetadata(false));
		ColorConditionListProperty = DependencyProperty.Register("ColorConditionList", typeof(ObservableCollection<ColorConditionInfo>), typeof(Label), new PropertyMetadata(null));
		TextForegroundProperty = DependencyProperty.Register("TextForeground", typeof(Brush), typeof(Label), new PropertyMetadata(null, OnTextForegroundChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(Label));
	}

	public Label()
	{
		ValueType = CommonResource.EnumValueTypeConvertsToString(LabelValueType);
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
	}

	private static void OnValueTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Label label = (Label)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			label._vtype = CommonResource.StringToEnumValueTypeConverts(newValue.ToString());
			label.ValueType = CommonResource.EnumValueTypeConvertsToString(label._vtype);
		}
		else
		{
			label._vtype = CommonResource.EnumValueType.stringType;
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

	private static void OnDefaultShowValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Label label = (Label)d;
		object newValue = e.NewValue;
		if (newValue != null && label.Text == "Label")
		{
			label.Text = newValue.ToString();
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
		ISevFullPath vmFullPath = e.OldValue as ISevFullPath;
		ISevFullPath vmFullPath2 = e.NewValue as ISevFullPath;
		if (e.OldValue != null)
		{
			label.RemoveTextSource(vmFullPath?.FullPath);
		}
		label._bingdingPath = null;
		if (e.NewValue != null)
		{
			label._bingdingPath = ((vmFullPath2 != null) ? vmFullPath2.FullPath : e.NewValue.ToString());
			label.Label_BindingDataChanged(label._bingdingPath);
			label.UpdateTextSource();
		}
	}

	private static void OnBindingSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Label label = (Label)d;
		string text = e.OldValue as string;
		string text2 = e.NewValue as string;
		if (text != null)
		{
		}
		if (text2 != null)
		{
			label.IsSubControl = true;
			label.BindingPath = text2;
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

	private static void OnTextForegroundChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Label ic = (Label)d;
		Brush brush = e.OldValue as Brush;
		Brush newValue = e.NewValue as Brush;
		if (!ic.IsSubControl || newValue == null)
		{
			return;
		}
		ic.dfColorValue = newValue.ToString();
		ic.Dispatcher.BeginInvoke((Action)(() =>
		{
			if (!string.IsNullOrEmpty(ic.BindingPath) && Enumerable.Count(ic.ColorConditionList) != 0)
			{
				if ((!ic.BindingPath.Contains(ic.GlobalVariableModuleKey) || string.IsNullOrWhiteSpace(ic.GlobalVariableModuleKey)) && !ic.BindingPath.Contains("SolutionPath"))
				{
					ic.Foreground = newValue;
				}
			}
			else
			{
				ic.Foreground = newValue;
			}
		}));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (!IsDesignMode)
		{
			UpdateTextSourceFromFirstLaodWindow();
		}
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
			Format = ResourceBinding.FindResoure(BindingDataContext.FilterName) + ":";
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
		if (!string.IsNullOrWhiteSpace(bingdingPath) && !IsSubControl && IsLoaded && IsDesignMode)
		{
			string strFormat = string.Empty;
			if (SetFormatFromBingdingPath(bingdingPath, ValueType, GlobalVariableModuleKey, out strFormat))
			{
				Format = strFormat;
			}
		}
	}

	internal static bool SetFormatFromBingdingPath(string bingdingPath, string ValueType, string strGlobalVariableModuleKey, out string strFormat)
	{
		bool result = false;
		strFormat = string.Empty;
		try
		{
			if (bingdingPath.Contains(strGlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(strGlobalVariableModuleKey))
			{
				string[] array = bingdingPath.Split('.');
				if (array == null || array.Length != 2)
				{
					return result;
				}
				strFormat = DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(array[1])) + ":";
			}
			else if (bingdingPath.Contains("SolutionPath"))
			{
				strFormat = ResourceBinding.FindResoure("Lang_SolutionPath") + ":";
			}
			else
			{
				string[] array2 = bingdingPath.Split('.');
				if (array2 == null || array2.Length < 2)
				{
					return result;
				}
				string text = array2[array2.Length - 1];
				string localVariableModuleFullName = bingdingPath.Replace($".{text}", "");
				ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
				if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
				{
					strFormat = ResourceBinding.FindResoure(DataSourceHelper.RemoveExternParentheses(text)) + ":";
				}
				else
				{
					int num = array2.Length;
					if (num < 2)
					{
						return result;
					}
					strFormat = ResourceBinding.FindResoure(DataSourceHelper.RemoveExternParentheses(array2[num - 1])) + ":";
				}
			}
			switch (ValueType)
			{
			case "int":
				strFormat += "<%0d>";
				break;
			case "float":
				strFormat += "<%1.3f>";
				break;
			case "string":
				strFormat += "<%s>";
				break;
			}
			result = true;
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		return result;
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
				msg = string.Format("{0}:{1}!", ResourceBinding.FindResoure("Lang_Err"), ResourceBinding.FindResoure("Lang_InputEpt"));
				return false;
			}
			_outputFormat = format;
			MatchCollection matchCollection = Regex.Matches(format, "<%(\\d+d|\\d+\\.\\d+f|s)>");
			if (Regex.IsMatch(format, "\\{\\d+\\}"))
			{
				msg = string.Format("{0}:{1}!", ResourceBinding.FindResoure("Lang_Err"), ResourceBinding.FindResoure("Lang_UnSptChar"));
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
				msg = string.Format("{0}:{1}!", ResourceBinding.FindResoure("Lang_Err"), ResourceBinding.FindResoure("无效的格式化字符串"));
				return false;
			}
			_outputFormat = Regex.Replace(format, "<%(\\d+d|\\d+\\.\\d+f|s)>", (Match m) => $"{{{index++}}}");
			return true;
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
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
		string empty = string.Empty;
		if (iTaskCount >= 5)
		{
			return;
		}
		iTaskCount++;
		Task.Run(() =>
		{
			try
			{
				string[] arrayGlobalVar = GrobalVariableHelper.GetArrayGlobalVar(DataSourceHelper.RemoveExternParentheses(strs[1]));
				UpdateFromArrayValue(arrayGlobalVar, CommonResource.EnumValueTypeConvertsToString(_vtype));
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}

	private void GetSolutionPath()
	{
		if (!string.IsNullOrWhiteSpace(BindingPath) && !string.IsNullOrWhiteSpace(Format) && !string.IsNullOrWhiteSpace(_outputFormat) && BindingPath.Contains("SolutionPath"))
		{
			string text = SevSolution.Instance?.SolutionPath;
			string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
			Text = ((_formatters.Count > 0) ? string.Format(format, (CommonResource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(text)) ? text : System.Convert.ToDouble(text).toString(_formatters[0].Format)) : _outputFormat);
		}
	}

	private void GetLoackVarParamUnit(ISevModule localVarModule, string varName)
	{
		if (localVarModule == null || string.IsNullOrWhiteSpace(varName) || string.IsNullOrWhiteSpace(Format) || string.IsNullOrWhiteSpace(_outputFormat))
		{
			return;
		}
		varName = DataSourceHelper.RemoveExternParentheses(varName);
		string empty = string.Empty;
		if (iTaskCount >= 5)
		{
			return;
		}
		iTaskCount++;
		Task.Run(() =>
		{
			try
			{
				string[] arrayLocalVar = GrobalVariableHelper.GetArrayLocalVar(localVarModule, varName);
				UpdateFromArrayValue(arrayLocalVar, CommonResource.EnumValueTypeConvertsToString(_vtype));
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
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
			string text = Text;
			if (!string.IsNullOrWhiteSpace(text))
			{
				int num = text.LastIndexOf(':');
				if (num == -1)
				{
					string text2 = "0";
					string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
					Text = ((_formatters.Count > 0) ? string.Format(format, (CommonResource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(text2)) ? text2 : System.Convert.ToDouble(text2).toString(_formatters[0].Format)) : _outputFormat);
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
		AlgorithmTabRoot algorithmTabRoot = (obj as SevModule).Params?.GetParamRoot();
		if (algorithmTabRoot == null)
		{
			return result;
		}
		IBottomCommand bottomCommand = algorithmTabRoot.FindBaseNodeByName("CalculatorPro") as IBottomCommand;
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
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
		return result;
	}

	public override void CleanBindingInfo()
	{
		if (IsDesignMode)
		{
			_isCleanBindingInfoing = true;
			BindingPath = null;
			SetValueToXaml("BindingPath", null);
			_format = null;
			SetValueToXaml("Format", null);
			_isCleanBindingInfoing = false;
		}
	}

	public string SetForeground(ObservableCollection<ColorConditionInfo> list, string value)
	{
		string colorValue = dfColorValue;
		if (list == null)
		{
			return colorValue;
		}
		foreach (ColorConditionInfo item in list)
		{
			if (item == null)
			{
				continue;
			}
			if (ValueType == "int")
			{
				if (string.IsNullOrWhiteSpace(item.CompareValue) || !int.TryParse(item.CompareValue, out var result) || !int.TryParse(value, out var result2))
				{
					continue;
				}
				switch (item.CompareType)
				{
				case "==":
					if (result2 == result)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case "!=":
				case "<>":
					if (result2 != result)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case ">":
					if (result2 > result)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case "<":
					if (result2 < result)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case ">=":
					if (result2 >= result)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case "<=":
					if (result2 <= result)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				}
			}
			else if (ValueType == "float")
			{
				if (string.IsNullOrWhiteSpace(item.CompareValue) || !float.TryParse(item.CompareValue, out var result3) || !float.TryParse(value, out var result4))
				{
					continue;
				}
				switch (item.CompareType)
				{
				case "==":
					if (result4 == result3)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case "!=":
				case "<>":
					if (result4 != result3)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case ">":
					if (result4 > result3)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case "<":
					if (result4 < result3)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case ">=":
					if (result4 >= result3)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case "<=":
					if (result4 <= result3)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				}
			}
			else
			{
				if (!(ValueType == "string"))
				{
					continue;
				}
				switch (item.CompareType)
				{
				case "==":
					if (value == item.CompareValue)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				case "!=":
				case "<>":
					if (value != item.CompareValue)
					{
						colorValue = item.ColorValue;
						return colorValue;
					}
					break;
				}
			}
		}
		if (string.IsNullOrWhiteSpace(colorValue))
		{
			return dfColorValue;
		}
		return colorValue;
	}

	public void RemoveTextSource(string tempBindingPath)
	{
		if (IsDesignMode || string.IsNullOrWhiteSpace(tempBindingPath))
		{
			return;
		}
		if (tempBindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
		{
			if (SevSolution.Instance?[tempBindingPath] is ISevIO source)
			{
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.CloseGlobaleVarReport();
			}
			return;
		}
		string[] array = tempBindingPath.Split('.');
		if (array == null || array.Length < 2)
		{
			return;
		}
		string arg = array[array.Length - 1];
		string text = array[array.Length - 2];
		string localVariableModuleFullName = tempBindingPath.Replace($".{arg}", "");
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
			if (SevSolution.Instance?[tempBindingPath] is ISevIO { Owner: not null } vmIO)
			{
				if (vmIO.Owner.SubscribeCount > 0)
				{
					vmIO.Owner.SubscribeCount--;
				}
				WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			}
		});
	}

	public void UpdateTextSource()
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
				WeakEventManager<ISevIO, EventArgs>.AddHandler(source, "ValueChanged", GlobaleVarDynamicSevIO_ValueChanged);
				FrontendWindowData.Instance.OpenGlobaleVarReport();
			}
			GetGlobalVarParamUnit();
		}
		else if (BindingPath.Contains("SolutionPath"))
		{
			GetSolutionPath();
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
					GetLoackVarParamUnit(loaclVariableFromFullNamePath, text);
				}
				return;
			}
			ISevIO obj = SevSolution.Instance?[BindingPath] as ISevIO;
			if (obj == null)
			{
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
					try
					{
						string text2 = ((IUserStringData)(vMModule as ISevModule).Params)[strs[len - 1]];
						if (!_isvalid)
						{
							Text = _formatmsg;
						}
						else
						{
							string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
							Text = ((_formatters.Count > 0) ? string.Format(format, (CommonResource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(text2)) ? text2 : System.Convert.ToDouble(text2).toString(_formatters[0].Format)) : _outputFormat);
						}
					}
					catch (Exception message)
					{
						LogHelper.frontedLog.Error(message);
					}
				}));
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
				UpdateFromArrayValue(varItem.ValueArray, varItem.Type);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
			iTaskCount--;
		});
	}

	private void UpdateFromArrayValue(object valueArray, string valueType)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (IsSubControl)
			{
				Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dfColorValue));
			}
		}));
		if (!_isvalid)
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				LabelProperty = _formatmsg;
			}));
			return;
		}
		string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
		if (valueType == "string")
		{
			string result = GetAllGlobaleVarDynamicSevIOValue(valueArray, valueType);
			Dispatcher.BeginInvoke((Action)(() =>
			{
				if (!string.IsNullOrEmpty(result))
				{
					string text2 = SetForeground(ColorConditionList, result);
					if (!text2.Equals(dfColorValue))
					{
						Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(text2));
					}
				}
				LabelProperty = ((_formatters.Count > 0) ? string.Format(format, result) : _outputFormat);
			}));
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (!(ValueType == "int") && !(ValueType == "float"))
		{
			return;
		}
		if (valueArray is string[] array)
		{
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text != null && double.TryParse(text, out var result2))
				{
					stringBuilder.Append(result2.toString(_formatters[0].Format)).Append(";");
				}
			}
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
		}
		string result3 = stringBuilder.ToString();
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (!string.IsNullOrEmpty(result3))
			{
				string text2 = SetForeground(ColorConditionList, result3);
				if (!text2.Equals(dfColorValue))
				{
					Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(text2));
				}
			}
			LabelProperty = ((_formatters.Count > 0) ? string.Format(format, result3) : _outputFormat);
		}));
	}

	private void UpdateTextSourceFromFirstLaodWindow()
	{
		if (string.IsNullOrWhiteSpace(BindingPath) || string.IsNullOrWhiteSpace(Format) || string.IsNullOrWhiteSpace(_outputFormat))
		{
			return;
		}
		if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
		{
			GetGlobalVarParamUnit();
			InitColor();
			return;
		}
		if (BindingPath.Contains("SolutionPath"))
		{
			GetSolutionPath();
			InitColor();
			return;
		}
		string bindingPath = BindingPath;
		string[] array = bindingPath.Split('.');
		if (array != null && array.Length >= 2)
		{
			string text = array[array.Length - 1];
			string localVariableModuleFullName = bindingPath.Replace($".{text}", "");
			ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
			if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
			{
				GetLoackVarParamUnit(loaclVariableFromFullNamePath, text);
			}
			else if (SevSolution.Instance?[BindingPath] is ISevIO vmIO)
			{
				object values = (vmIO as SevIO).Value as Array;
				UpdateFromSevIOValue(values, ValueType);
			}
		}
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		if (sender != null && e is ValueEventArgs { Value: not null } e2)
		{
			UpdateFromSevIOValue(e2.Value, e2.ValueType);
		}
	}

	private void UpdateFromSevIOValue(object values, string valueType)
	{
		if (string.IsNullOrWhiteSpace(valueType) || valueType != ValueType)
		{
			return;
		}
		Dispatcher.BeginInvoke((Action)(() =>
		{
			try
			{
				if (IsSubControl)
				{
					Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(dfColorValue));
				}
				if (!_isvalid)
				{
					Text = _formatmsg;
				}
				else if (valueType == "string")
				{
					string allSevIOValue = GetAllSevIOValue(values, valueType);
					if (!string.IsNullOrEmpty(allSevIOValue))
					{
						string text = SetForeground(ColorConditionList, allSevIOValue);
						if (!text.Equals(dfColorValue))
						{
							Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(text));
						}
					}
					string format = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
					Text = ((_formatters.Count > 0) ? string.Format(format, (CommonResource.EnumValueTypeConvertsToString(_vtype) == "string" || string.IsNullOrWhiteSpace(allSevIOValue)) ? allSevIOValue : System.Convert.ToDouble(allSevIOValue).toString(_formatters[0].Format)) : _outputFormat);
				}
				else
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (ValueType == "int" || ValueType == "float")
					{
						if (values is Array array)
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
						string text2 = stringBuilder.ToString();
						if (!string.IsNullOrEmpty(text2))
						{
							string text3 = SetForeground(ColorConditionList, text2);
							if (!text3.Equals(dfColorValue))
							{
								Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(text3));
							}
						}
						string format2 = Regex.Replace(_outputFormat.Replace("{", "{{").Replace("}", "}}"), "\\{\\{\\d+\\}\\}", (Match m) => string.Format("{0}", m.Value.Replace("{{", "{").Replace("}}", "}")));
						Text = ((_formatters.Count > 0) ? string.Format(format2, text2) : _outputFormat);
					}
				}
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
			}
		}));
	}

	private void Label_ControlsActionEvnetChangedCallBack(object sender, EventArgs e)
	{
		if (e is ControlActionEventArgs { ParamName: "ResetLabelControlShow" } e2)
		{
			CheckClearForCalculator(e2.ParamValue);
		}
	}

	internal override void Instance_InitDesignerSurfaceEndEvnetChangedCallBack(object sender, EventArgs e)
	{
		base.Instance_InitDesignerSurfaceEndEvnetChangedCallBack(sender, e);
		if (!IsDesignMode)
		{
			UpdateTextSourceFromFirstLaodWindow();
		}
	}

	public void InitColor()
	{
		if (IsSubControl)
		{
			string text = SetForeground(ColorConditionList, Text);
			if (!text.Equals(dfColorValue))
			{
				Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString(text));
			}
		}
	}
}
