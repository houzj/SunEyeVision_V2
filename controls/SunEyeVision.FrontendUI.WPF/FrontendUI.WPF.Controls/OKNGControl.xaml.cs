using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.Log;
using SunEyeVision.FrontendUI.WPF.Editors;
using ICSharpCode.WpfDesign.XamlDom;
using SunEyeVision.Controls;
using SunEyeVision.Core;
using SunEyeVision.Controls.BaseInterface;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class OKNGControl : BaseControl, IComponentConnector
{
	public const string CValueType = "int";

	private const int MaxLen = 255;

	private bool _isFree = true;

	private Font _okFont = new Font("Microsoft YaHei", 23f, System.Drawing.FontStyle.Bold);

	private Font _ngFont = new Font("Microsoft YaHei", 23f, System.Drawing.FontStyle.Bold);

	private const int NGValue = 0;

	private string _okcontent = "OK";

	private string _ngcontent = "NG";

	private System.Windows.Media.Brush _okforeColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(254, 254, 254));

	private System.Windows.Media.Brush _okBorderColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 153, 43));

	private System.Windows.Media.Brush _okBackColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 213, 60));

	private uint _okBorderThickness = 3u;

	private System.Windows.Media.Brush _ngforeColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(254, 254, 254));

	private System.Windows.Media.Brush _ngBorderColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(166, 31, 31));

	private System.Windows.Media.Brush _ngBackColor = new SolidColorBrush(System.Windows.Media.Color.FromRgb(235, 44, 44));

	private uint _ngBorderThickness = 3u;

	public static readonly DependencyProperty TextSourceProperty = DependencyProperty.Register("DataSource", typeof(ISevIO), typeof(OKNGControl), new PropertyMetadata(null, OnOKNGControlSourceChanged));

	public static readonly DependencyProperty IsOKProperty = DependencyProperty.Register("IsOK", typeof(bool), typeof(OKNGControl), new PropertyMetadata(false));

	public static readonly DependencyProperty OKContentSourceProperty = DependencyProperty.Register("OKContentSource", typeof(object), typeof(OKNGControl), new PropertyMetadata(null, OnOKContentSourceChanged));

	public static readonly DependencyProperty NGContentSourceProperty = DependencyProperty.Register("NGContentSource", typeof(object), typeof(OKNGControl), new PropertyMetadata(null, OnNGContentSourceChanged));

	public ISevIO DataSource
	{
		get
		{
			return (ISevIO)GetValue(TextSourceProperty);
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
				RemoveImageSource(base.BindingPath);
				base.BindingPath = value;
				if (!string.IsNullOrEmpty(value))
				{
					DataSource = SevSolution.Instance?[value] as ISevIO;
				}
				else
				{
					DataSource = null;
				}
			}
		}
	}

	public bool IsOK
	{
		get
		{
			return (bool)GetValue(IsOKProperty);
		}
		set
		{
			SetValue(IsOKProperty, value);
		}
	}

	[Editor(typeof(FontStyleEditor), typeof(Font))]
	public Font OKFont
	{
		get
		{
			return _okFont;
		}
		set
		{
			if (_okFont != null)
			{
				_okFont.Dispose();
			}
			_okFont = value;
			OnPropertyChanged("OKFont");
		}
	}

	public string OKContent
	{
		get
		{
			return _okcontent;
		}
		set
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			if (!(_okcontent == value))
			{
				if (!string.IsNullOrEmpty(value) && value.Length >= 255)
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("OKContent"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_ContentLong", MessageIcons.Warning, isTranslate: true);
				}
				else
				{
					_okcontent = value;
					OnPropertyChanged("OKContent");
				}
			}
		}
	}

	public object OKContentSource
	{
		get
		{
			return GetValue(OKContentSourceProperty);
		}
		set
		{
			SetValue(OKContentSourceProperty, value);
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

	public System.Windows.Media.Brush OKBackColor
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

	public System.Windows.Media.Brush OKBorderColor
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

	public System.Windows.Media.Brush OKForeColor
	{
		get
		{
			return _okforeColor;
		}
		set
		{
			_okforeColor = value;
			OnPropertyChanged("OKForeColor");
		}
	}

	[Editor(typeof(FontStyleEditor), typeof(Font))]
	public Font NGFont
	{
		get
		{
			return _ngFont;
		}
		set
		{
			if (_ngFont != null)
			{
				_ngFont.Dispose();
			}
			_ngFont = value;
			OnPropertyChanged("NGFont");
		}
	}

	public string NGContent
	{
		get
		{
			return _ngcontent;
		}
		set
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			if (!(_ngcontent == value))
			{
				if (!string.IsNullOrEmpty(value) && value.Length >= 255)
				{
					XamlPropertyValidationFunc.OnPropertyTransValidate(new object(), new PropertyTransValidateEventArgs("NGContent"));
					SevMessageBox.Show("Lang_ParamErr", "Lang_ContentLong", MessageIcons.Warning, isTranslate: true);
				}
				else
				{
					_ngcontent = value;
					OnPropertyChanged("NGContent");
				}
			}
		}
	}

	public object NGContentSource
	{
		get
		{
			return GetValue(NGContentSourceProperty);
		}
		set
		{
			SetValue(NGContentSourceProperty, value);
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

	public System.Windows.Media.Brush NGBackColor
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

	public System.Windows.Media.Brush NGBorderColor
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

	public System.Windows.Media.Brush NGForeColor
	{
		get
		{
			return _ngforeColor;
		}
		set
		{
			_ngforeColor = value;
			OnPropertyChanged("NGForeColor");
		}
	}

	public OKNGControl()
	{
		InitializeComponent();
		ValueType = "int";
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		RemoveImageSource();
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[17]
		{
			"Margin", "BindingPath", "OKFont", "OKContent", "OKBorderThickness", "OKBackColor", "OKBorderColor", "OKForeColor", "NGFont", "NGContent",
			"NGBorderThickness", "NGBackColor", "NGBorderColor", "NGForeColor", "CornerRadius", "Size", "FitSize"
		};
	}

	protected override void OnValueChanged()
	{
		base.OnValueChanged();
	}

	public void RemoveImageSource(string bindingPath)
	{
		if (!string.IsNullOrWhiteSpace(bindingPath) && SevSolution.Instance?[bindingPath] is ISevIO { Owner: not null } vmIO)
		{
			if (vmIO.Owner.SubscribeCount > 0)
			{
				vmIO.Owner.SubscribeCount--;
			}
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
		}
	}

	public void RemoveImageSource()
	{
		if (!string.IsNullOrWhiteSpace(BindingPath) && SevSolution.Instance?[BindingPath] is ISevIO { Owner: not null } vmIO)
		{
			if (vmIO.Owner.SubscribeCount > 0)
			{
				vmIO.Owner.SubscribeCount--;
			}
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
		}
	}

	public void UpdateImageSource()
	{
		if (string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		if (!(SevSolution.Instance?[BindingPath] is ISevIO vmIO))
		{
			try
			{
				string[] strs = BindingPath.Split('.');
				if (strs != null && strs.Length >= 3)
				{
					object vMModule = SevSolution.Instance?[strs[0] + "." + strs[1]];
					if (vMModule != null)
					{
						Dispatcher.Invoke(() =>
						{
							string value = ((IUserStringData)(vMModule as ISevModule).Params)[strs[2]];
							IsOK = !string.IsNullOrWhiteSpace(value);
						});
					}
				}
				return;
			}
			catch (Exception ex)
			{
				LogHelper.frontedLog.Error((object)ex);
				return;
			}
		}
		if (vmIO.Owner != null)
		{
			vmIO.Owner.SubscribeCount++;
			WeakEventManager<ISevIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			WeakEventManager<ISevIO, EventArgs>.AddHandler(vmIO, "ValueChanged", SevIO_OnGetAllData);
			LogHelper.frontedLog.Info((object)("Register ISevIO[" + vmIO?.FullName + "] OK."));
		}
	}

	private void SevIO_OnGetAllData(object sender, EventArgs e)
	{
		ValueEventArgs valueEventArgs;
		if ((valueEventArgs = e as ValueEventArgs) == null)
		{
			return;
		}
		if (valueEventArgs.ValueType == "int")
		{
			Dispatcher.Invoke(() =>
			{
				if (valueEventArgs.Value is Array array)
				{
					if (array == null || array.Length == 0)
					{
						IsOK = false;
					}
					else
					{
						bool flag = true;
						for (int i = 0; i < array.Length; i++)
						{
							if (array.GetValue(i).ToString() != "0")
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							IsOK = false;
						}
						else if (string.IsNullOrEmpty(BindingPath))
						{
							IsOK = false;
						}
						else
						{
							string[] array2 = BindingPath.Split('.');
							if (array2 == null || array2.Length < 2)
							{
								IsOK = false;
							}
							else
							{
								IsOK = true;
							}
						}
					}
				}
			});
		}
		else
		{
			Dispatcher.Invoke(() =>
			{
				IsOK = false;
			});
		}
	}

	private static void OnOKNGControlSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		OKNGControl oKNGControl = (OKNGControl)d;
		ISevIO vmIO = e.OldValue as ISevIO;
		ISevIO vmIO2 = e.NewValue as ISevIO;
		if (vmIO != null)
		{
			oKNGControl.RemoveImageSource();
		}
		if (vmIO2 != null)
		{
			oKNGControl.BindingPath = vmIO2.FullName;
			oKNGControl.UpdateImageSource();
		}
	}

	private static void OnOKContentSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		OKNGControl oKNGControl = (OKNGControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			oKNGControl._okcontent = newValue.ToString();
			oKNGControl.OnPropertyChanged("OKContent");
		}
		else
		{
			oKNGControl._okcontent = null;
		}
	}

	private static void OnNGContentSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		OKNGControl oKNGControl = (OKNGControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			oKNGControl._ngcontent = newValue.ToString();
			oKNGControl.OnPropertyChanged("NGContent");
		}
		else
		{
			oKNGControl._ngcontent = null;
		}
	}
}
