using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace VMControls.WPF.Release.Front;

/// <summary>
/// ProductionStatistics.xaml 的交互逻辑
/// </summary>
/// <summary>
/// ProductionStatistics
/// </summary>
public partial class ProductionStatistics : ContentControl, IComponentConnector
{
	public bool FitSize
	{
		get
		{
			return PART_Control.FitSize;
		}
		set
		{
			PART_Control.FitSize = value;
		}
	}

	public bool AutoStrechA
	{
		get
		{
			return PART_Control.AutoStrechA;
		}
		set
		{
			PART_Control.AutoStrechA = value;
		}
	}

	public Size Size
	{
		get
		{
			return PART_Control.Size;
		}
		set
		{
			PART_Control.Size = value;
		}
	}

	public string Title
	{
		get
		{
			return PART_Control.Title;
		}
		set
		{
			PART_Control.Title = value;
		}
	}

	public Brush TitleColor
	{
		get
		{
			return PART_Control.TitleColor;
		}
		set
		{
			PART_Control.TitleColor = value;
		}
	}

	public Brush TitleTextColor
	{
		get
		{
			return PART_Control.TitleTextColor;
		}
		set
		{
			PART_Control.TitleTextColor = value;
		}
	}

	public bool ShowTitleBar
	{
		get
		{
			return PART_Control.ShowTitleBar;
		}
		set
		{
			PART_Control.ShowTitleBar = value;
		}
	}

	public Brush GridHeadColor
	{
		get
		{
			return PART_Control.GridHeadColor;
		}
		set
		{
			PART_Control.GridHeadColor = value;
		}
	}

	public Brush GridHeadTextColor
	{
		get
		{
			return PART_Control.GridHeadTextColor;
		}
		set
		{
			PART_Control.GridHeadTextColor = value;
		}
	}

	public Brush GridBackgroud
	{
		get
		{
			return PART_Control.GridBackgroud;
		}
		set
		{
			PART_Control.GridBackgroud = value;
		}
	}

	public Brush ZebraStripeColor
	{
		get
		{
			return PART_Control.ZebraStripeColor;
		}
		set
		{
			PART_Control.ZebraStripeColor = value;
		}
	}

	public Brush ForeColor
	{
		get
		{
			return PART_Control.ForeColor;
		}
		set
		{
			PART_Control.ForeColor = value;
		}
	}

	public object BindingPathSource
	{
		get
		{
			return PART_Control.BindingPathSource;
		}
		set
		{
			object bindingPathSource;
			if ((bindingPathSource = value) != null)
			{
				PART_Control.BindingPathSource = bindingPathSource;
				return;
			}
			throw new ArgumentException("BindingPathSource Type Error!");
		}
	}

	public object ShowColsInfoASource
	{
		get
		{
			return PART_Control.ShowColsInfoASource;
		}
		set
		{
			object showColsInfoASource;
			if ((showColsInfoASource = value) != null)
			{
				PART_Control.ShowColsInfoASource = showColsInfoASource;
				return;
			}
			throw new ArgumentException("ShowColsInfoASource Type Error!");
		}
	}

	public object DisplayNumSelectSource
	{
		get
		{
			return PART_Control.DisplayNumSelectSource;
		}
		set
		{
			object displayNumSelectSource;
			if ((displayNumSelectSource = value) != null)
			{
				PART_Control.DisplayNumSelectSource = displayNumSelectSource;
				return;
			}
			throw new ArgumentException("DisplayNumSelectSource Type Error!");
		}
	}

	public string CellAlign
	{
		get
		{
			return PART_Control.CellAlign;
		}
		set
		{
			PART_Control.CellAlign = value;
		}
	}

	public ProductionStatistics()
	{
		InitializeComponent();
	}
}
