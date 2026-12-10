using System.Windows;
using System.Windows.Media;
using SunEyeVision.DesignerModifyDataSource;
using SunEyeVision.FrontendUI.Design.Editors;
using SunEyeVision.FrontendUI.Design.Extension;
using SunEyeVision.PropertyGrid.Interface;
using SunEyeVision.PropertyGrid.CustomAttribute;
using SunEyeVision.Core;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

[ShowInDesignerAsDataSource("运行状态", "基础", IndexGroup = 4)]
[ShowInGroupGrid("Data Source", 1)]
[ShowInGroupGrid("Layout", 2)]
[ShowInGroupGrid("Lang_Appearance", 3)]
[ShowInPropertyGrid(CategoryNameA = "Data Source", PropertyNameA = "DataSourceInfo", DisplayNameA = "DataSourceInfo", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "FreeBackColor", DisplayNameA = "FreeBackColor", SortNumberA = 0)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "FreeForeColor", DisplayNameA = "FreeForeColor", SortNumberA = 1)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BusyBackColor", DisplayNameA = "BusyBackColor", SortNumberA = 2)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "BusyForeColor", DisplayNameA = "BusyForeColor", SortNumberA = 3)]
[ShowInPropertyGrid(CategoryNameA = "Lang_Appearance", PropertyNameA = "CornerRadius", DisplayNameA = "CornerRadius", SortNumberA = 4)]
public class WorkStatusControl : BaseControl
{
	public const string _AllProcessKey = "AllProcess";

	public static readonly DependencyProperty DataSourceProperty;

	private string dataSourceInfo;

	public static readonly DependencyProperty BusyBackColorProperty;

	public static readonly DependencyProperty BusyForeColorProperty;

	public static readonly DependencyProperty FreeBackColorProperty;

	public static readonly DependencyProperty FreeForeColorProperty;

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

	[CustomEditor(typeof(ProcessInfoEditor))]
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
				if (IsDesignMode)
				{
					SetValueToXaml("DataSourceInfo", dataSourceInfo);
				}
				OnPropertyChanged("DataSourceInfo");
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

	static WorkStatusControl()
	{
		DataSourceProperty = DependencyProperty.Register("DataSource", typeof(object), typeof(WorkStatusControl), new PropertyMetadata(null, OnDataSourceChanged));
		BusyBackColorProperty = DependencyProperty.Register("BusyBackColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(252, 245, 240))));
		BusyForeColorProperty = DependencyProperty.Register("BusyForeColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(248, 127, 38))));
		FreeBackColorProperty = DependencyProperty.Register("FreeBackColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(235, 44, 44))));
		FreeForeColorProperty = DependencyProperty.Register("FreeForeColor", typeof(Brush), typeof(WorkStatusControl), new PropertyMetadata(new SolidColorBrush(Color.FromRgb(254, 254, 254))));
		FrameworkElement.StyleProperty.OverrideMetadata(typeof(WorkStatusControl));
	}

	public WorkStatusControl()
	{
		HidePropertyLstA.Add(new FilterProperty("Font", "Font", "Lang_Appearance"));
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

	public override void CleanBindingInfo()
	{
		base.CleanBindingInfo();
		if (IsDesignMode && DataSourceInfo != null)
		{
			DataSourceInfo = null;
			SetValueToXaml("DataSourceInfo", null);
		}
	}
}
