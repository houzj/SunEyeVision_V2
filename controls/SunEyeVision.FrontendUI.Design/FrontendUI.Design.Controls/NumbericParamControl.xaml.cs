using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.AppInterface;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.XmlParser.Variable;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.Frontend.Base.Utility;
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

[ShowInDesignerAsDataSource("参数设置", "基础", IndexGroup = 9)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "OverRideWidth", DisplayNameA = "OverRideWidth", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Fontsize", DisplayNameA = "Font", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 2)]
[TemplatePart(Name = "NumbericTextBox", Type = typeof(NumbericTextBox))]
public partial class NumbericParamControl : BaseControl, IComponentConnector
{
	private NumbericTextBox NumbericTextBox;

	private CommonResource.Pattern _paramType;

	private SunEyeVision.AppInterface.IParamItem _paramItem;

	private SunEyeVision.AppInterface.IParamItem[] _paramItems;

	private int _paramItemIndex = 0;

	private string myVar = "0";

	private int iTaskCount = 0;

	private const int IMaxTaskCout = 5;

	public static readonly DependencyProperty IsComSetWidthPropertyProperty = DependencyProperty.Register("IsComSetWidthProperty", typeof(bool), typeof(NumbericParamControl), new PropertyMetadata(false));

	public static readonly DependencyProperty ParamSetterWidthPropertyProperty = DependencyProperty.Register("ParamSetterWidthProperty", typeof(double), typeof(NumbericParamControl), new PropertyMetadata(51.0, OnParamSetterWidthSourceChanged));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(NumbericParamControl), new PropertyMetadata((object)null));

	public static readonly DependencyProperty ParamNameProperty = DependencyProperty.Register("ParamName", typeof(string), typeof(NumbericParamControl), new PropertyMetadata(null, OnParamNameChanged));

	public static readonly DependencyProperty MarginThicknessProperty = DependencyProperty.Register("MarginThickness", typeof(Thickness), typeof(NumbericParamControl), new PropertyMetadata(new Thickness(0.0, 0.0, 10.0, 0.0)));

	public static readonly DependencyProperty ParamTypeSourceProperty = DependencyProperty.Register("ParamTypeSource", typeof(object), typeof(NumbericParamControl), new PropertyMetadata(null, OnParamTypeSourceChanged));

	public static readonly DependencyProperty NumbericParamSourceProperty = DependencyProperty.Register("NumbericParamSource", typeof(object), typeof(NumbericParamControl), new PropertyMetadata(null, OnTextSourceChanged));

	private int _theNumberOfDecimalPlaces;

	public static readonly DependencyProperty DecimalSourceProperty = DependencyProperty.Register("DecimalSource", typeof(int), typeof(NumbericParamControl), new PropertyMetadata(0, OnDecimalSourceChanged));

	public static readonly DependencyProperty TextBlockWidthProperty = DependencyProperty.Register("TextBlockWidth", typeof(double), typeof(NumbericParamControl), new PropertyMetadata(105.0));

	private Font _font;

	public static readonly DependencyProperty TheNumberOfDecimalPlacesSourceProperty = DependencyProperty.Register("TheNumberOfDecimalPlacesSource", typeof(object), typeof(NumbericParamControl), new PropertyMetadata(null, OnTheNumberOfDecimalPlacesSourceChanged));

	private bool _isProcessingLostFocusEvent = false;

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

	public bool IsComSetWidthProperty
	{
		get
		{
			return (bool)GetValue(IsComSetWidthPropertyProperty);
		}
		set
		{
			SetValue(IsComSetWidthPropertyProperty, value);
		}
	}

	public double ParamSetterWidthProperty
	{
		get
		{
			return (double)GetValue(ParamSetterWidthPropertyProperty);
		}
		set
		{
			SetValue(ParamSetterWidthPropertyProperty, value);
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

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "ParamName", DisplayNameA = "Lang_ParamName", SortNumberA = 2)]
	public string ParamName
	{
		get
		{
			return (string)GetValue(ParamNameProperty);
		}
		set
		{
			SetValue(ParamNameProperty, value);
		}
	}

	public Thickness MarginThickness
	{
		get
		{
			return (Thickness)GetValue(MarginThicknessProperty);
		}
		set
		{
			SetValue(MarginThicknessProperty, value);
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
					NumbericParamSource = SevSolution.Instance?[value] as ISevIO;
				}
				else
				{
					NumbericParamSource = null;
				}
				if (IsDesignMode)
				{
					SetValueToXaml("BindingPath", value);
					OnPropertyChanged("BindingPath");
				}
			}
		}
	}

	[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "TheNumberOfDecimalPlaces", DisplayNameA = "TheNumberOfDecimalPlaces", SortNumberA = 3)]
	[MinMaxValidationRule(0.0, 10.0)]
	public int TheNumberOfDecimalPlaces
	{
		get
		{
			return _theNumberOfDecimalPlaces;
		}
		set
		{
			if (_theNumberOfDecimalPlaces != value)
			{
				_theNumberOfDecimalPlaces = value;
				OnPropertyChanged("TheNumberOfDecimalPlaces");
			}
		}
	}

	public int DecimalSource
	{
		get
		{
			return (int)GetValue(DecimalSourceProperty);
		}
		set
		{
			SetValue(DecimalSourceProperty, value);
		}
	}

	public string FormatToStringKey => "F" + TheNumberOfDecimalPlaces;

	public double TextBlockWidth
	{
		get
		{
			return (double)GetValue(TextBlockWidthProperty);
		}
		set
		{
			SetValue(TextBlockWidthProperty, value);
		}
	}

	public Font Fontsize
	{
		get
		{
			return _font ?? (_font = new Font(FontFamily.ToString(), (float)FontSize, GetFontStyle(), GraphicsUnit.Pixel));
		}
		set
		{
			_font = value;
			FontSize = _font.Size;
			FontWeight = (_font.Bold ? FontWeights.Bold : FontWeights.Normal);
			FontStyle = (_font.Italic ? FontStyles.Italic : FontStyles.Normal);
			FontFamily = new System.Windows.Media.FontFamily(_font.FontFamily.Name);
			if (!(bool)GetValue(IsComSetWidthPropertyProperty))
			{
				string text = (string)GetValue(ParamNameProperty);
				double ellipsisWidth = 0.0;
				double num = CalculateTextBlockWidth(text, FontSize, 8, out ellipsisWidth);
				SetValue(TextBlockWidthProperty, num);
				if (IsChinese(text) && text.Length == 8)
				{
					SetValue(MarginThicknessProperty, new Thickness(0.0, 0.0, 10.0 + ellipsisWidth, 0.0));
				}
				else
				{
					SetValue(MarginThicknessProperty, new Thickness(0.0, 0.0, 10.0, 0.0));
				}
			}
		}
	}

	public object TheNumberOfDecimalPlacesSource
	{
		get
		{
			return GetValue(TheNumberOfDecimalPlacesSourceProperty);
		}
		set
		{
			SetValue(TheNumberOfDecimalPlacesSourceProperty, value);
		}
	}

	public NumbericParamControl()
	{
		InitializeComponent();
		Text = "0";
		ValueType = ((ParamType == CommonResource.Pattern.intType) ? "int" : "float");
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
		HidePropertyLstA.Add(new FilterProperty("Size", "Size", "Layout"));
		HidePropertyLstA.Add(new FilterProperty("AutoStrechA", "", ""));
	}

	private static void OnParamSetterWidthSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumbericParamControl numbericParamControl = (NumbericParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			numbericParamControl.OverRideWidth = System.Convert.ToDouble(newValue);
		}
	}

	private static void OnParamNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumbericParamControl numbericParamControl = (NumbericParamControl)d;
		bool isComSetWidthProperty = numbericParamControl.IsComSetWidthProperty;
		if (numbericParamControl != null && !isComSetWidthProperty)
		{
			double fontSize = numbericParamControl.FontSize;
			string text = (string)e.NewValue;
			double ellipsisWidth = 0.0;
			numbericParamControl.TextBlockWidth = CalculateTextBlockWidth(text, fontSize, 8, out ellipsisWidth);
			if (IsChinese(text) && text.Length == 8)
			{
				numbericParamControl.MarginThickness = new Thickness(0.0, 0.0, 10.0 + ellipsisWidth, 0.0);
			}
			else
			{
				numbericParamControl.MarginThickness = new Thickness(0.0, 0.0, 10.0, 0.0);
			}
		}
	}

	public static double CalculateTextBlockWidth(string text, double fontSize, int maxCharacters, out double ellipsisWidth)
	{
		if (!string.IsNullOrEmpty(text))
		{
			FormattedText formattedText = new FormattedText(text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface("Microsoft YaHei"), fontSize, System.Windows.Media.Brushes.Black);
			double num = 0.0;
			ellipsisWidth = 0.8333 * fontSize;
			if (IsChinese(text) && text.Length == maxCharacters)
			{
				double num2 = formattedText.Width / (double)text.Length;
				return num2 * (double)maxCharacters;
			}
			return fontSize * (double)maxCharacters + ellipsisWidth;
		}
		ellipsisWidth = 0.0;
		return 0.0;
	}

	public static bool IsChinese(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return Regex.IsMatch(text, "^[\\u4e00-\\u9fa5]+$");
		}
		return false;
	}

	private static void OnParamTypeSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumbericParamControl numbericParamControl = (NumbericParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (e.OldValue != null)
		{
		}
		if (e.NewValue != null)
		{
			numbericParamControl._paramType = CommonResource.StringToPatternTypeConverts(newValue.ToString());
			numbericParamControl.ValueType = ((numbericParamControl._paramType == CommonResource.Pattern.intType) ? "int" : "float");
			if (numbericParamControl.NumbericTextBox != null)
			{
				numbericParamControl.NumbericTextBox.CurrentPattern = numbericParamControl._paramType;
			}
		}
		else
		{
			numbericParamControl._paramType = CommonResource.Pattern.intType;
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
			if (newValue is ISevFullPath vmFullPath)
			{
				numbericParamControl._bingdingPath = vmFullPath.FullPath;
			}
			else
			{
				numbericParamControl._bingdingPath = newValue.ToString();
			}
			numbericParamControl.UpdateSource();
		}
		else
		{
			numbericParamControl._bingdingPath = null;
		}
	}

	private static void OnDecimalSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumbericParamControl numbericParamControl = (NumbericParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			numbericParamControl._theNumberOfDecimalPlaces = System.Convert.ToInt32(newValue);
			numbericParamControl.OnPropertyChanged("TheNumberOfDecimalPlaces");
		}
		else
		{
			numbericParamControl._theNumberOfDecimalPlaces = 0;
		}
	}

	private static void OnTheNumberOfDecimalPlacesSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumbericParamControl numbericParamControl = (NumbericParamControl)d;
		object newValue = e.NewValue;
		if (newValue != null)
		{
			numbericParamControl._theNumberOfDecimalPlaces = int.Parse(newValue.ToString());
		}
		else
		{
			numbericParamControl._theNumberOfDecimalPlaces = 0;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ControlTemplate template = Template;
		NumbericTextBox = (NumbericTextBox)template.FindName("NumbericTextBox", this);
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
		_paramItems = BindingDataContext.Value as SunEyeVision.AppInterface.IParamItem[];
		if (_paramItems != null)
		{
			_paramItem = _paramItems[_paramItems.Length - 1];
			_paramItemIndex = _paramItems.ToList().IndexOf(_paramItem);
		}
		else
		{
			_paramItem = BindingDataContext.Value as SunEyeVision.AppInterface.IParamItem;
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
			try
			{
				value = GrobalVariableHelper.GetGlobalVar(13000u, strs[1]);
				NumProperty = SwitchValue(ParamType, value);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
				NumProperty = "0";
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
				NumProperty = SwitchValue(ParamType, value);
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
				NumProperty = "0";
			}
			iTaskCount--;
		});
	}

	protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
	{
		base.OnRenderSizeChanged(sizeInfo);
		Height = double.NaN;
		if (Width < 1.0 && Size.Width == 1.0)
		{
			Width = Size.Width;
		}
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

	private void text_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			Focus();
		}
	}

	private void Text_LostFocus(object sender, EventArgs e)
	{
		if (_isProcessingLostFocusEvent)
		{
			return;
		}
		_isProcessingLostFocusEvent = true;
		object obj = null;
		string[] array = null;
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath) || NumbericTextBox == null || !IsLoaded || NumbericTextBox.Value == Text)
			{
				return;
			}
			bool valid = NumbericTextBox.Valid;
			Exception ex = null;
			if (!valid)
			{
				SevMessageBox.Show("值错误", (ex == null) ? "设置数值错误" : string.Format(ResourceBinding.FindResoure("Lang_ErrorInfo"), ex.Message), MessageIcons.Error, isTranslate: true);
				return;
			}
			if (NumbericTextBox.Text != NumbericTextBox.Value)
			{
				NumbericTextBox.Text = NumbericTextBox.Value;
			}
			if (BindingPath.Contains(GlobalVariableModuleKey) && !string.IsNullOrWhiteSpace(GlobalVariableModuleKey))
			{
				array = BindingPath.Split('.');
				if (array != null && array.Length == 2)
				{
					obj = SevSolution.Instance?[array[0]];
					if (obj != null && !(NumbericTextBox.Value == Text))
					{
						GrobalVariableHelper.SetGlobalVar(13000u, array[1], NumbericTextBox.Value);
						NumProperty = NumbericTextBox.Value;
					}
				}
			}
			else
			{
				if (string.IsNullOrWhiteSpace(BindingPath))
				{
					return;
				}
				string bindingPath = BindingPath;
				array = bindingPath.Split('.');
				if (array == null || array.Length < 2)
				{
					return;
				}
				string text = array[array.Length - 1];
				string localVariableModuleFullName = bindingPath.Replace($".{text}", "");
				ISevModule loaclVariableFromFullNamePath = FrontendWindowData.GetLoaclVariableFromFullNamePath(localVariableModuleFullName);
				if (loaclVariableFromFullNamePath != null && loaclVariableFromFullNamePath.ModuleType == 25)
				{
					GrobalVariableHelper.SetGlobalVar(loaclVariableFromFullNamePath.ID, text, NumbericTextBox.Value);
					NumProperty = NumbericTextBox.Value;
				}
				else
				{
					if (array == null || array.Length < 4)
					{
						return;
					}
					int num = array.Length - 2;
					string text2 = "";
					for (int i = 0; i < num; i++)
					{
						text2 = text2 + array[i] + ".";
					}
					text2 = text2.TrimEnd('.');
					if (string.IsNullOrWhiteSpace(text2))
					{
						return;
					}
					obj = SevSolution.Instance?[text2];
					if (obj == null)
					{
						return;
					}
					ISevIO vmIO = (obj as SevModule).GetParamsDataEditSources().FirstOrDefault((ISevIO f) => (f as ISevFullPath).FullPath.Equals(BindingPath));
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
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
							if (num4 < num3)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
						else if (vmIO != null && vmIO.Tag != null && vmIO.Tag is Float { MaxValueA: var maxValueA2 } obj2)
						{
							num2 = float.Parse(maxValueA2.ToString());
							num3 = float.Parse(obj2.MinValueA.ToString());
							num4 = float.Parse(NumbericTextBox.Value);
							if (num4 > num2)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
							if (num4 < num3)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
						else if (vmIO != null && vmIO.Tag != null && vmIO.Tag is IntegerBettween { MaxValueA: var maxValueA3 } integerBettween)
						{
							num2 = float.Parse(maxValueA3.ToString());
							num3 = float.Parse(integerBettween.MinValueA.ToString());
							num4 = float.Parse(NumbericTextBox.Value);
							int num5 = -1;
							string text3 = array[array.Length - 1];
							int num6 = Enumerable.Count(integerBettween.IntegersA);
							for (int num7 = 0; num7 < num6; num7++)
							{
								if ((integerBettween.IntegersA[num7] as Integer).NameA == text3)
								{
									num5 = num7;
									break;
								}
							}
							switch (num5)
							{
							case 0:
							{
								float num9 = float.Parse(((IUserStringData)(obj as ISevModule).Params)[(integerBettween.IntegersA[1] as Integer).NameA]);
								if (num4 > (double)num9)
								{
									throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
								}
								break;
							}
							case 1:
							{
								float num8 = float.Parse(((IUserStringData)(obj as ISevModule).Params)[(integerBettween.IntegersA[0] as Integer).NameA]);
								if (num4 < (double)num8)
								{
									throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
								}
								break;
							}
							}
							if (num4 > num2)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
							if (num4 < num3)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
						else if (vmIO != null && vmIO.Tag != null && vmIO.Tag is FloatBettween { MaxValueA: var maxValueA4 } floatBettween)
						{
							num2 = float.Parse(maxValueA4.ToString());
							num3 = float.Parse(floatBettween.MinValueA.ToString());
							num4 = float.Parse(NumbericTextBox.Value);
							int num10 = -1;
							string text4 = array[array.Length - 1];
							int num11 = Enumerable.Count(floatBettween.FloatsA);
							for (int num12 = 0; num12 < num11; num12++)
							{
								if ((floatBettween.FloatsA[num12] as Float).NameA == text4)
								{
									num10 = num12;
									break;
								}
							}
							switch (num10)
							{
							case 0:
							{
								float num14 = float.Parse(((IUserStringData)(obj as ISevModule).Params)[(floatBettween.FloatsA[1] as Float).NameA]);
								if (num4 > (double)num14)
								{
									throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
								}
								break;
							}
							case 1:
							{
								float num13 = float.Parse(((IUserStringData)(obj as ISevModule).Params)[(floatBettween.FloatsA[0] as Float).NameA]);
								if (num4 < (double)num13)
								{
									throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
								}
								break;
							}
							}
							if (num4 > num2)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
							if (num4 < num3)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
					}
					else if ((obj as SevModule).IsDynamicModu)
					{
						num4 = float.Parse(NumbericTextBox.Value);
						if (array[array.Length - 1].EndsWith("_Min"))
						{
							string key = array[array.Length - 1].Replace("Min", "Max");
							float num15 = float.Parse(((IUserStringData)(obj as ISevModule).Params)[key]);
							if (num4 > (double)num15)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
						else if (array[array.Length - 1].EndsWith("_Max"))
						{
							string key2 = array[array.Length - 1].Replace("Max", "Min");
							float num16 = float.Parse(((IUserStringData)(obj as ISevModule).Params)[key2]);
							if (num4 < (double)num16)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
						if (ValueType.Equals("int"))
						{
							if (num4 > 999999999.0)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
							if (num4 < -999999999.0)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
						else if (ValueType.Equals("float"))
						{
							if (num4 > 100000.0)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
							if (num4 < -100000.0)
							{
								throw new Exception(ResourceBinding.FindResoure("Lang_OutOfRang"));
							}
						}
					}
					((IUserStringData)(obj as ISevModule).Params)[array[array.Length - 1]] = NumbericTextBox.Value;
					NumProperty = NumbericTextBox.Value;
				}
			}
		}
		catch (Exception ex2)
		{
			LogHelper.frontedLog.Error(ex2);
			if (obj is ISevModule vmModule)
			{
				NumbericTextBox.Text = ((IUserStringData)vmModule.Params)[array[array.Length - 1]];
			}
			SevMessageBox.Show("值错误", (ex2 == null) ? "设置数值错误" : string.Format(ResourceBinding.FindResoure("Lang_ErrorInfo"), ex2.Message), MessageIcons.Error, isTranslate: true);
		}
		finally
		{
			_isProcessingLostFocusEvent = false;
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
		}
	}

	public void RemoveSource()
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
		else if (array != null && array.Length >= 4)
		{
			ISevModule vmModule = GetSevModule();
			if (vmModule != null)
			{
				WeakEventManager<ISevModule, EventArgs>.RemoveHandler(vmModule, "ModuleParamChanged", ModuleParamCallBack);
			}
		}
	}

	public void UpdateSource()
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
							NumProperty = SwitchValue(ParamType, ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]]);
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
					string value = array[0];
					Dispatcher.BeginInvoke((Action)(() =>
					{
						NumProperty = SwitchValue(ParamType, value);
					}));
				}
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
		if (e is ValueEventArgs e2)
		{
			string result = GetSevIOValue(e2.Value, e2.ValueType);
			Dispatcher.BeginInvoke((Action)(() =>
			{
				Text = result;
			}));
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
				NumProperty = SwitchValue(ParamType, ((IUserStringData)ivmmodule.Params)[strs[strs.Length - 1]]);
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

	private string SwitchValue(CommonResource.Pattern paramType, string inputValue)
	{
		string result = "0";
		switch (paramType)
		{
		case CommonResource.Pattern.intType:
		{
			int result3 = 0;
			if (int.TryParse(inputValue, out result3))
			{
				result = result3.ToString();
			}
			break;
		}
		case CommonResource.Pattern.floatType:
		{
			double result2 = 0.0;
			if (double.TryParse(inputValue, out result2))
			{
				result = ((TheNumberOfDecimalPlaces > 0) ? result2.ToString(FormatToStringKey) : result2.ToString());
			}
			break;
		}
		}
		return result;
	}
}
