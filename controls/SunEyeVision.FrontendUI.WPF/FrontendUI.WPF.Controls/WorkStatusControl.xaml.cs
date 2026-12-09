using System.ComponentModel;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.FrontendUI.WPF.Editors;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.WPF.Controls;

public partial class WorkStatusControl : BaseControl, INotifyPropertyChanged, IComponentConnector
{
	public const string _AllProcessKey = "AllProcess";

	public static readonly DependencyProperty DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(WorkStatusControl), new PropertyMetadata(null, OnDataSourceChanged));

	private string dataSourceInfo;

	public static readonly DependencyProperty BusyBackColorProperty = DependencyProperty.Register("BusyBackColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(252, 245, 240))));

	public static readonly DependencyProperty BusyForeColorProperty = DependencyProperty.Register("BusyForeColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(248, 127, 38))));

	public static readonly DependencyProperty FreeBackColorProperty = DependencyProperty.Register("FreeBackColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(235, 44, 44))));

	public static readonly DependencyProperty FreeForeColorProperty = DependencyProperty.Register("FreeForeColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(254, 254, 254))));

	public object DataSource
	{
		get
		{
			return GetValue(DataSourceProperty);
		}
		set
		{
			SetValue(DataSourceProperty, value);
		}
	}

	[Editor(typeof(CurProcessInfoEditor), typeof(string))]
	public string DataSourceInfo
	{
		get
		{
			return dataSourceInfo;
		}
		set
		{
			if (dataSourceInfo != value)
			{
				dataSourceInfo = value;
				if (!string.IsNullOrEmpty(dataSourceInfo))
				{
					DataSource = SevSolution.Instance?[(dataSourceInfo == "AllProcess") ? "" : dataSourceInfo];
				}
				else
				{
					DataSource = null;
				}
			}
		}
	}

	public Brush BusyBackColor
	{
		get
		{
			return (Brush)GetValue(BusyBackColorProperty);
		}
		set
		{
			SetValue(BusyBackColorProperty, value);
		}
	}

	public Brush BusyForeColor
	{
		get
		{
			return (Brush)GetValue(BusyForeColorProperty);
		}
		set
		{
			SetValue(BusyForeColorProperty, value);
		}
	}

	public Brush FreeBackColor
	{
		get
		{
			return (Brush)GetValue(FreeBackColorProperty);
		}
		set
		{
			SetValue(FreeBackColorProperty, value);
		}
	}

	public Brush FreeForeColor
	{
		get
		{
			return (Brush)GetValue(FreeForeColorProperty);
		}
		set
		{
			SetValue(FreeForeColorProperty, value);
		}
	}

	public WorkStatusControl()
	{
		InitializeComponent();
	}

	private static void OnDataSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		WorkStatusControl workStatusControl = (WorkStatusControl)d;
		object oldValue = e.OldValue;
		object newValue = e.NewValue;
		if (oldValue != null)
		{
		}
		if (newValue != null)
		{
			workStatusControl.dataSourceInfo = (((newValue as ISevFullPath).FullPath == "") ? "AllProcess" : (newValue as ISevFullPath).FullPath);
		}
		else
		{
			workStatusControl.dataSourceInfo = null;
		}
	}

	protected override void PreInit()
	{
		base.PreInit();
		_propertyFilters = new string[9] { "Margin", "Size", "FreeBackColor", "FreeForeColor", "BusyForeColor", "BusyBackColor", "CornerRadius", "FitSize", "DataSourceInfo" };
	}

	protected override void OnLoaded()
	{
		base.OnLoaded();
	}

	protected override void OnUnLoaded()
	{
		base.OnUnLoaded();
	}
}
