using System;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace VMControls.WPF.Release.Front;

/// <summary>
/// SignalStatusLightControl.xaml 的交互逻辑
/// </summary>
/// <summary>
/// SignalStatusLightControl
/// </summary>
public partial class SignalStatusLightControl : ContentControl, IComponentConnector
{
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

	public System.Windows.Size Size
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

	public object DataSource
	{
		get
		{
			return PART_Control.DataSource;
		}
		set
		{
			object dataSource;
			if ((dataSource = value) != null)
			{
				PART_Control.DataSource = dataSource;
				return;
			}
			throw new ArgumentException("DataSource Type Error!");
		}
	}

	public object SignalLightContentDataSource
	{
		get
		{
			return PART_Control.SignalLightContentDataSource;
		}
		set
		{
			object signalLightContentDataSource;
			if ((signalLightContentDataSource = value) != null)
			{
				PART_Control.SignalLightContentDataSource = signalLightContentDataSource;
				return;
			}
			throw new ArgumentException("SignalLightContentDataSource Type Error!");
		}
	}

	public Font Font
	{
		get
		{
			return PART_Control.Font;
		}
		set
		{
			PART_Control.Font = value;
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

	public SignalStatusLightControl()
	{
		InitializeComponent();
	}
}
