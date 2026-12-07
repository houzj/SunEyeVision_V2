using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.Log;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class SignalStatusLightControl : BaseControl, IComponentConnector
{
	public static readonly string CValueType = "ModuleStatus";

	private const int MaxLen = 255;

	private Brush _okBorderColor = new SolidColorBrush(Color.FromRgb(6, 143, 44));

	private Brush _okBackColor = new SolidColorBrush(Color.FromRgb(10, 191, 61));

	private uint _okBorderThickness = 2u;

	private Brush _ngBorderColor = new SolidColorBrush(Color.FromRgb(166, 31, 31));

	private Brush _ngBackColor = new SolidColorBrush(Color.FromRgb(236, 0, 0));

	private uint _ngBorderThickness = 2u;

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(SignalStatusLightControl), new PropertyMetadata(null, OnDataSourceChanged));

	public static readonly DependencyProperty IsRunOKProperty = DependencyProperty.Register("IsRunOK", typeof(bool?), typeof(SignalStatusLightControl), new PropertyMetadata((object)null));

	private string _signalLightContent;

	public static readonly DependencyProperty SignalLightContentSourceProperty = DependencyProperty.Register("SignalLightContentDataSource", typeof(object), typeof(SignalStatusLightControl), new PropertyMetadata(null, OnSignalLightContentSourceChanged));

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
					DataSource = value;
				}
				else
				{
					DataSource = null;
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

	public string SignalLightContent
	{
		get
		{
			return _signalLightContent;
		}
		set
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			if (!(_signalLightContent == value))
			{
				if (!string.IsNullOrEmpty(value) && value.Length >= 255)
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("SignalLightContent"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_ContentLong", MessageIcons.Warning, isTranslate: true);
				}
				else
				{
					_signalLightContent = value;
					SignalLightContentDataSource = value;
					OnPropertyChanged("SignalLightContent");
				}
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

	public SignalStatusLightControl()
	{
		InitializeComponent();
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
			signalStatusLightControl._bingdingPath = newValue.ToString();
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

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[4] { "Margin", "BindingPath", "SignalLightContent", "Size" };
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
		catch (Exception ex)
		{
			LogHelper.frontedLog.Error((object)ex);
		}
	}

	private void RemoveSource()
	{
		BindingOperations.ClearBinding(this, IsRunOKProperty);
	}
}
