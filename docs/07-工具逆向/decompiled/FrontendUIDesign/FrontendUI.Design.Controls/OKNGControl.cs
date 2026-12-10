using System;
using System.Drawing;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Apps.Log;
using DesignerModifyDataSource;
using FrontendUI.Design.Editors;
using FrontendUI.Design.Extension;
using HandyControl.Interface;
using HnadyControl.CustomAttribute;
using VM.Core;
using VMControls.BaseInterface;
using VMControls.Interface;

namespace FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("OK&NG", "基础", IndexGroup = 5)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInGroupGrid("OK", 4)]
[ShowInGroupGrid("NG", 5)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "CornerRadius", DisplayNameA = "CornerRadius", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "OK", PropertyNameA = "OKContent", DisplayNameA = "OKContent", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "OK", PropertyNameA = "OKBackColor", DisplayNameA = "OKBackColor", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "OK", PropertyNameA = "OKFont", DisplayNameA = "OKFont", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "OK", PropertyNameA = "OKForeColor", DisplayNameA = "OKForeColor", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "OK", PropertyNameA = "OKBorderThickness", DisplayNameA = "OKBorderThickness", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "OK", PropertyNameA = "OKBorderColor", DisplayNameA = "OKBorderColor", SortNumberA = 5)]
[ShowInPropertyGrid(CategoryNameA = "NG", PropertyNameA = "NGContent", DisplayNameA = "NGContent", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "NG", PropertyNameA = "NGBackColor", DisplayNameA = "NGBackColor", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "NG", PropertyNameA = "NGFont", DisplayNameA = "NGFont", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "NG", PropertyNameA = "NGForeColor", DisplayNameA = "NGForeColor", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "NG", PropertyNameA = "NGBorderThickness", DisplayNameA = "NGBorderThickness", SortNumberA = 4)]
[ShowInPropertyGrid(CategoryNameA = "NG", PropertyNameA = "NGBorderColor", DisplayNameA = "NGBorderColor", SortNumberA = 5)]
public class OKNGControl : BaseControl
{
	public const string CValueType = "int";

	private const int MaxLen = 255;

	private Font _okFont = new Font("Microsoft YaHei", 28f, System.Drawing.FontStyle.Bold);

	private Font _ngFont = new Font("Microsoft YaHei", 28f, System.Drawing.FontStyle.Bold);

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

	public static readonly DependencyProperty TextSourceProperty;

	public static readonly DependencyProperty IsOKProperty;

	public static readonly DependencyProperty OKContentSourceProperty;

	public static readonly DependencyProperty NGContentSourceProperty;

	public IVmIO DataSource
	{
		get
		{
			return (IVmIO)GetValue(TextSourceProperty);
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
				RemoveImageSource(base.BindingPath);
				base.BindingPath = value;
				if (!string.IsNullOrEmpty(value))
				{
					DataSource = VmSolution.Instance?[value] as IVmIO;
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

	[MaxLengthStringValidationRuleAttributes(0.0, 254.0, false, true, "")]
	public string OKContent
	{
		get
		{
			return _okcontent;
		}
		set
		{
			if (!(_okcontent == value))
			{
				_okcontent = value;
				OnPropertyChanged("OKContent");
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

	[MinMaxValidationRule(0.0, 10000.0)]
	public uint OKBorderThickness
	{
		get
		{
			return _okBorderThickness;
		}
		set
		{
			if (_okBorderThickness != value)
			{
				_okBorderThickness = value;
				OnPropertyChanged("OKBorderThickness");
			}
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
			if (_okBackColor != value)
			{
				_okBackColor = value;
				OnPropertyChanged("OKBackColor");
			}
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
			if (_okBorderColor != value)
			{
				_okBorderColor = value;
				OnPropertyChanged("OKBorderColor");
			}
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
			if (_okforeColor != value)
			{
				_okforeColor = value;
				OnPropertyChanged("OKForeColor");
			}
		}
	}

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

	[MaxLengthStringValidationRuleAttributes(0.0, 254.0, false, true, "")]
	public string NGContent
	{
		get
		{
			return _ngcontent;
		}
		set
		{
			if (!(_ngcontent == value))
			{
				_ngcontent = value;
				OnPropertyChanged("NGContent");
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

	[MinMaxValidationRule(0.0, 10000.0)]
	public uint NGBorderThickness
	{
		get
		{
			return _ngBorderThickness;
		}
		set
		{
			if (_ngBorderThickness != value)
			{
				_ngBorderThickness = value;
				OnPropertyChanged("NGBorderThickness");
			}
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
			if (_ngBackColor != value)
			{
				_ngBackColor = value;
				OnPropertyChanged("NGBackColor");
			}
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
			if (_ngBorderColor != value)
			{
				_ngBorderColor = value;
				OnPropertyChanged("NGBorderColor");
			}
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
			if (_ngforeColor != value)
			{
				_ngforeColor = value;
				OnPropertyChanged("NGForeColor");
			}
		}
	}

	static OKNGControl()
	{
		TextSourceProperty = DependencyProperty.Register("DataSource", typeof(IVmIO), typeof(OKNGControl), new PropertyMetadata(null, OnOKNGControlSourceChanged));
		IsOKProperty = DependencyProperty.Register("IsOK", typeof(bool), typeof(OKNGControl), new PropertyMetadata(false));
		OKContentSourceProperty = DependencyProperty.Register("OKContentSource", typeof(object), typeof(OKNGControl), new PropertyMetadata(null, OnOKContentSourceChanged));
		NGContentSourceProperty = DependencyProperty.Register("NGContentSource", typeof(object), typeof(OKNGControl), new PropertyMetadata(null, OnNGContentSourceChanged));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(OKNGControl));
	}

	public OKNGControl()
	{
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
		ValueType = "int";
	}

	public override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		RemoveImageSource();
	}

	private static void OnOKNGControlSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		OKNGControl oKNGControl = (OKNGControl)d;
		IVmFullPath vmFullPath = e.OldValue as IVmFullPath;
		IVmFullPath vmFullPath2 = e.NewValue as IVmFullPath;
		if (vmFullPath != null)
		{
			oKNGControl.RemoveImageSource();
		}
		if (vmFullPath2 != null)
		{
			oKNGControl.BindingPath = vmFullPath2.FullPath;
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

	public void RemoveImageSource(string bindingPath)
	{
		if (IsDesignMode || string.IsNullOrWhiteSpace(bindingPath))
		{
			return;
		}
		Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
		{
			if (VmSolution.Instance?[bindingPath] is IVmIO { Owner: not null } vmIO)
			{
				if (vmIO.Owner.SubscribeCount > 0)
				{
					vmIO.Owner.SubscribeCount--;
				}
				WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", VmIO_OnGetAllData);
			}
		}));
	}

	public void RemoveImageSource()
	{
		if (IsDesignMode || string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
		{
			if (VmSolution.Instance?[BindingPath] is IVmIO { Owner: not null } vmIO)
			{
				if (vmIO.Owner.SubscribeCount > 0)
				{
					vmIO.Owner.SubscribeCount--;
				}
				WeakEventManager<IVmIO, EventArgs>.RemoveHandler(vmIO, "ValueChanged", VmIO_OnGetAllData);
			}
		}));
	}

	public void UpdateImageSource()
	{
		if (IsDesignMode || string.IsNullOrWhiteSpace(BindingPath))
		{
			return;
		}
		IVmIO obj = VmSolution.Instance?[BindingPath] as IVmIO;
		if (obj == null)
		{
			try
			{
				string[] strs = BindingPath.Split('.');
				if (strs != null && strs.Length >= 3)
				{
					object vMModule = VmSolution.Instance?[strs[0] + "." + strs[1]];
					if (vMModule != null)
					{
						Dispatcher.Invoke(() =>
						{
							string value = ((IUserStringData)(vMModule as IVmModule).Params)[strs[2]];
							IsOK = !string.IsNullOrWhiteSpace(value);
						});
					}
				}
				return;
			}
			catch (Exception message)
			{
				LogHelper.frontedLog.Error(message);
				return;
			}
		}
		Dispatcher.BeginInvoke(DispatcherPriority.Background, (Action)(() =>
		{
			if (obj.Owner != null)
			{
				obj.Owner.SubscribeCount++;
				WeakEventManager<IVmIO, EventArgs>.RemoveHandler(obj, "ValueChanged", VmIO_OnGetAllData);
				WeakEventManager<IVmIO, EventArgs>.AddHandler(obj, "ValueChanged", VmIO_OnGetAllData);
				LogHelper.frontedLog.Info("Register IVmIO[" + obj.FullName + "] OK.");
			}
		}));
	}

	private void VmIO_OnGetAllData(object sender, EventArgs e)
	{
		ValueEventArgs valueEventArgs;
		if ((valueEventArgs = e as ValueEventArgs) == null)
		{
			return;
		}
		if (valueEventArgs.ValueType == "int")
		{
			Dispatcher.BeginInvoke((Action)(() =>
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
			}));
		}
		else
		{
			Dispatcher.BeginInvoke((Action)(() =>
			{
				IsOK = false;
			}));
		}
	}
}
