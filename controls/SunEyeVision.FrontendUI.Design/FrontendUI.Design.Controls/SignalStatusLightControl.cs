using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using SunEyeVision.Log;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("信号灯", "基础", IndexGroup = 12)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "SignalLightContent", DisplayNameA = "SignalLightContent", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Font", DisplayNameA = "Font", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "Foreground", DisplayNameA = "Foreground", SortNumberA = 2)]
public class SignalStatusLightControl : BaseControl
{
	public static readonly string CValueType;

	private const int MaxLen = 255;

	private Brush _okBorderColor = new SolidColorBrush(Color.FromRgb(6, 143, 44));

	private Brush _okBackColor = new SolidColorBrush(Color.FromRgb(10, 191, 61));

	private uint _okBorderThickness = 2u;

	private Brush _ngBorderColor = new SolidColorBrush(Color.FromRgb(166, 31, 31));

	private Brush _ngBackColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private uint _ngBorderThickness = 2u;

	public static readonly DependencyProperty TextSourceProperty;

	public static readonly DependencyProperty IsRunOKProperty;

	private string _signalLightContent;

	public static readonly DependencyProperty SignalLightContentSourceProperty;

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

	public bool? IsRunOK
	{
		get
		{
			return (bool)GetValue(IsRunOKProperty);
		}
		set
		{
			SetValue(IsRunOKProperty, value);
		}
	}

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
				SignalLightContentDataSource = value;
				OnPropertyChanged("SignalLightContent");
			}
		}
	}

	public object SignalLightContentDataSource
	{
		get
		{
			return GetValue(SignalLightContentSourceProperty);
		}
		set
		{
			SetValue(SignalLightContentSourceProperty, value);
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

	static SignalStatusLightControl()
	{
		CValueType = "ModuleStatus";
		TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(SignalStatusLightControl), new PropertyMetadata(null, OnDataSourceChanged));
		IsRunOKProperty = DependencyProperty.Register("IsRunOK", typeof(bool?), typeof(SignalStatusLightControl), new PropertyMetadata((object)null));
		SignalLightContentSourceProperty = DependencyProperty.Register("SignalLightContentDataSource", typeof(object), typeof(SignalStatusLightControl), new PropertyMetadata(null, OnSignalLightContentSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(SignalStatusLightControl));
	}

	public SignalStatusLightControl()
	{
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
		SignalStatusLightControl signalStatusLightControl = (SignalStatusLightControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
			signalStatusLightControl.RemoveSource();
		}
		if (newValue != null)
		{
			if (newValue is ISevFullPath vmFullPath)
			{
				signalStatusLightControl._bingdingPath = vmFullPath.FullPath;
			}
			else
			{
				signalStatusLightControl._bingdingPath = newValue.ToString();
			}
			signalStatusLightControl.UpdateSource();
		}
		else
		{
			signalStatusLightControl._bingdingPath = null;
		}
	}

	private static void OnSignalLightContentSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SignalStatusLightControl signalStatusLightControl = (SignalStatusLightControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			signalStatusLightControl._signalLightContent = newValue.ToString();
			signalStatusLightControl.OnPropertyChanged("SignalLightContent");
		}
		else
		{
			signalStatusLightControl._signalLightContent = null;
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
			if (string.IsNullOrWhiteSpace(BindingPath) || IsDesignMode)
			{
				return;
			}
			string bindingPath = BindingPath;
			string[] array = BindingPath.Split('.');
			if (array == null || array.Length < 2)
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
			if (!string.IsNullOrWhiteSpace(text))
			{
				object obj = SevSolution.Instance?[text];
				if (obj != null)
				{
					SetBinding(IsRunOKProperty, new Binding
					{
						Source = obj,
						Path = new PropertyPath("IsRunOK"),
						Mode = BindingMode.OneWay
					});
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.frontedLog.Error(message);
		}
	}

	private void RemoveSource()
	{
		if (!IsDesignMode)
		{
			BindingOperations.ClearBinding(this, IsRunOKProperty);
		}
	}
}
