using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using SunEyeVision.AppInterface;
using SunEyeVision.Log;
using SunEyeVision.XmlParser.ParamTab;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.FrontendUI.Design.Common;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("设置变量", "基础", IndexGroup = 10)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "AutoStrechA", DisplayNameA = "RunParam_AutoFill", SortNumberA = 0, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "Size", DisplayNameA = "Size", SortNumberA = 1, IsShowProperty = false)]
[ShowInPropertyGrid(CategoryNameA = "Layout", PropertyNameA = "OverRideWidth", DisplayNameA = "OverRideWidth", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Background", DisplayNameA = "Background", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 2)]
[TemplatePart(Name = "NumbericTextBox", Type = typeof(CalculatorParamControl))]
public partial class CalculatorParamControl : BaseControl, IComponentConnector
{
	private NumbericTextBox NumbericTextBox;
	public const string CValueType = "calculator";


	private IParamItem _paramItem;

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(CalculatorParamControl), new PropertyMetadata(null, OnDataSourceChanged));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(CalculatorParamControl), new PropertyMetadata((object)null));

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
					DataSource = SevSolution.Instance?[value];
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
		HidePropertyLstA.Add(new FilterProperty("Size", "Size", "Layout"));
		HidePropertyLstA.Add(new FilterProperty("AutoStrechA", "", ""));
	}

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		CalculatorParamControl calculatorParamControl = (CalculatorParamControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			calculatorParamControl.RemoveImageSource();
		}
		if (newValue != null)
		{
			if (newValue is ISevFullPath vmFullPath)
			{
				calculatorParamControl._bingdingPath = vmFullPath.FullPath;
			}
			else
			{
				calculatorParamControl._bingdingPath = newValue.ToString();
			}
			calculatorParamControl.UpdateImageSource();
		}
		else
		{
			calculatorParamControl._bingdingPath = null;
		}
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
			if (string.IsNullOrWhiteSpace(BindingPath) || !(SevSolution.Instance?[BindingPath] is ISevIO vmIO))
			{
				return;
			}
			if (vmIO.TypeName != "int" && vmIO.TypeName != "float")
			{
				if (NumbericTextBox != null)
				{
					NumbericTextBox.Text = Text;
				}
			}
			else
			{
				if (!NumbericTextBox.Valid)
				{
					return;
				}
				string value = NumbericTextBox.Value;
				double result = 0.0;
				if (!double.TryParse(value, out result))
				{
					return;
				}
				Text = NumbericTextBox.Value;
				string bindingPath = BindingPath;
				string[] array = BindingPath.Split('.');
				if (array == null || array.Length < 3)
				{
					return;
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
					return;
				}
				object obj = SevSolution.Instance?[text];
				if (obj != null)
				{
					AlgorithmTabRoot algorithmTabRoot = (obj as SevModule).Params?.GetParamRoot();
					if (algorithmTabRoot != null)
					{
						IBottomCommand bottomCommand = algorithmTabRoot.FindBaseNodeByName("CalculatorPro") as IBottomCommand;
						string[] obj2 = new string[3]
						{
							"SetValueCommand",
							DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(array[array.Length - 1])),
							NumbericTextBox.Value
						};
						bottomCommand?.ExecuteFunction(obj2);
					}
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	protected override void PreInit()
	{
		base.PreInit();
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

	public void RemoveImageSource()
	{
		if (!IsDesignMode && !string.IsNullOrWhiteSpace(BindingPath) && SevSolution.Instance?[BindingPath] is ISevIO)
		{
			AlgorithmTabRoot rootFromPath = GetRootFromPath(BindingPath);
			if (rootFromPath != null && rootFromPath.FindBaseNodeByName("CalculatorPro") is IButtonSelectedValueChange source)
			{
				WeakEventManager<IButtonSelectedValueChange, KeyValueEventArgs>.RemoveHandler(source, "OnValueChange", OnButtonSelectedValueChanged);
			}
		}
	}

	public void UpdateImageSource()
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
				if ((vmIO.TypeName != "int" && vmIO.TypeName != "float") || NumbericTextBox == null)
				{
					return;
				}
				NumbericTextBox.CurrentPattern = CommonResource.Pattern.floatType;
				AlgorithmTabRoot rootFromPath = GetRootFromPath(BindingPath);
				if (rootFromPath == null)
				{
					return;
				}
				string[] array = BindingPath.Split('.');
				if (array == null || array.Length < 3)
				{
					return;
				}
				if (rootFromPath.FindBaseNodeByName("CalculatorPro") is IBottomCommand bottomCommand)
				{
					string[] obj = new string[2]
					{
						"GetValueCommand",
						DataSourceHelper.Convert100SignValue(DataSourceHelper.RemoveExternParentheses(array[array.Length - 1]))
					};
					object obj2 = bottomCommand?.ExecuteFunction(obj);
					if (obj2 != null && obj2 is string text2 && !string.IsNullOrWhiteSpace(text2))
					{
						Text = text2;
					}
				}
				if (rootFromPath.FindBaseNodeByName("CalculatorPro") is IButtonSelectedValueChange source)
				{
					WeakEventManager<IButtonSelectedValueChange, KeyValueEventArgs>.RemoveHandler(source, "OnValueChange", OnButtonSelectedValueChanged);
					WeakEventManager<IButtonSelectedValueChange, KeyValueEventArgs>.AddHandler(source, "OnValueChange", OnButtonSelectedValueChanged);
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void OnButtonSelectedValueChanged(object sender, KeyValueEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(BindingPath) && e != null && e.Key != null && BindingPath.Contains(e.Key.ToString()) && e.Value is string text && !string.IsNullOrWhiteSpace(text))
		{
			Text = text;
		}
	}

	private AlgorithmTabRoot GetRootFromPath(string path)
	{
		AlgorithmTabRoot result = null;
		if (string.IsNullOrWhiteSpace(path))
		{
			return result;
		}
		string[] array = path.Split('.');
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
		return (obj as SevModule).Params?.GetParamRoot();
	}
}
