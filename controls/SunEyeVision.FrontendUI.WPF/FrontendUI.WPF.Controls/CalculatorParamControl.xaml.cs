using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.AppInterface;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.Frontend.Base.Utility;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;
using static SunEyeVision.Frontend.Base.Utility.Resource;

namespace SunEyeVision.FrontendUI.WPF.Controls;

[TemplatePart(Name = "NumbericTextBox", Type = typeof(CalculatorParamControl))]
public partial class CalculatorParamControl : BaseControl, IComponentConnector
{
	public const string CValueType = "calculator";

	private NumbericTextBox NumbericTextBox;

	private IParamItem _paramItem;

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(CalculatorParamControl), new PropertyMetadata(null, OnDataSourceChanged));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(CalculatorParamControl), new PropertyMetadata((object)null));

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
					DataSource = SevSolution.Instance?[value];
				}
				else
				{
					DataSource = null;
				}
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

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CalculatorParamControl calculatorParamControl = (CalculatorParamControl)d;
		ISevIO vmIO = e.OldValue as ISevIO;
		ISevIO vmIO2 = e.NewValue as ISevIO;
		if (vmIO != null)
		{
			calculatorParamControl.RemoveImageSource();
		}
		if (vmIO2 != null)
		{
			calculatorParamControl._bingdingPath = vmIO2.FullName;
			calculatorParamControl.UpdateImageSource();
		}
		else
		{
			calculatorParamControl._bingdingPath = null;
		}
	}

	public CalculatorParamControl()
	{
		InitializeComponent();
		Text = "0";
		ValueType = "calculator";
		Loaded += (object s, RoutedEventArgs e) =>
		{
			UpdateImageSource();
		};
		Unloaded += (object s, RoutedEventArgs e) =>
		{
			RemoveImageSource();
		};
	}

	private void text_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			Focus();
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
		_paramItem = BindingDataContext.Value as IParamItem;
		if (_paramItem != null)
		{
			Text = $"{_paramItem.GetPropertyValueByName(BindingDataContext.FilterName)}";
			_paramItem.SetValueCompleted += SetValue_Completed;
		}
	}

	private void SetValue_Completed(object sender, EventArgs e)
	{
	}

	private void Text_LostFocus(object sender, EventArgs e)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath))
			{
				return;
			}
			string bindingPath = BindingPath;
			string[] strs = BindingPath.Split('.');
			if (strs == null || strs.Length < 3)
			{
				return;
			}
			int num = strs.Length - 1;
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text = text + strs[i] + ".";
			}
			text = text.TrimEnd('.');
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			object vMModule = SevSolution.Instance?[text];
			if (vMModule != null)
			{
				Dispatcher.Invoke(() =>
				{
					string text2 = ((IUserStringData)(vMModule as ISevModule).Params)[DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(strs[strs.Length - 1]))];
				});
				IBottomCommand bottomCommand = new AlgorithmTabRoot((vMModule as SevModule).Params)?.FindBaseNodeByName("CalculatorPro") as IBottomCommand;
				string[] obj = new string[3]
				{
					"SetValueCommand",
					DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(strs[strs.Length - 1])),
					NumbericTextBox.Value
				};
				bottomCommand?.ExecuteFunction(obj);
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
		_propertyFilters = new string[7] { "Foreground", "Margin", "Font", "Background", "BindingPath", "OverRideWidth", "FitSize" };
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

	public void RemoveImageSource()
	{
		if (!string.IsNullOrWhiteSpace(BindingPath) && SevSolution.Instance?[BindingPath] is ISevIO source)
		{
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(source, "ValueChanged", SevIO_OnGetAllData);
		}
	}

	public void UpdateImageSource()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(BindingPath))
			{
				return;
			}
			if (!(SevSolution.Instance?[BindingPath] is ISevIO vmIO))
			{
				string bindingPath = BindingPath;
				string[] strs = BindingPath.Split('.');
				if (strs == null || strs.Length < 3)
				{
					return;
				}
				int num = strs.Length - 1;
				string text = "";
				for (int i = 0; i < num; i++)
				{
					text = text + strs[i] + ".";
				}
				text = text.TrimEnd('.');
				if (string.IsNullOrWhiteSpace(text))
				{
					return;
				}
				object vMModule = SevSolution.Instance?[text];
				if (vMModule != null)
				{
					Dispatcher.Invoke(() =>
					{
						string text3 = ((IUserStringData)(vMModule as ISevModule).Params)[DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(strs[strs.Length - 1]))];
					});
				}
			}
			else
			{
				if (NumbericTextBox == null)
				{
					return;
				}
				NumbericTextBox.CurrentPattern = ((vmIO.TypeName == "int") ? Pattern.intType : Pattern.floatType);
				if (string.IsNullOrWhiteSpace(BindingPath))
				{
					return;
				}
				string bindingPath2 = BindingPath;
				string[] array = BindingPath.Split('.');
				if (array == null || array.Length < 3)
				{
					return;
				}
				int num2 = array.Length - 1;
				string text2 = "";
				for (int num3 = 0; num3 < num2; num3++)
				{
					text2 = text2 + array[num3] + ".";
				}
				text2 = text2.TrimEnd('.');
				if (string.IsNullOrWhiteSpace(text2))
				{
					return;
				}
				object obj = SevSolution.Instance?[text2];
				if (obj != null)
				{
					IBottomCommand bottomCommand = new AlgorithmTabRoot((obj as SevModule).Params)?.FindBaseNodeByName("CalculatorPro") as IBottomCommand;
					string[] obj2 = new string[2]
					{
						"GetValueCommand",
						DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(array[array.Length - 1]))
					};
					object obj3 = bottomCommand?.ExecuteFunction(obj2);
					if (obj3 != null && obj3 is string inputStr)
					{
						Text = Str2DStr(inputStr);
					}
					WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
					WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private string Str2DStr(string inputStr)
	{
		if (string.IsNullOrWhiteSpace(inputStr))
		{
			return string.Empty;
		}
		return System.Convert.ToDouble(inputStr).ToString();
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
}
