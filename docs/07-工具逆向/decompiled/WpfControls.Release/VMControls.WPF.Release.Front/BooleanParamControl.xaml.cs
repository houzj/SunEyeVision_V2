using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace VMControls.WPF.Release.Front;

/// <summary>
/// BooleanParamControl.xaml 的交互逻辑
/// </summary>
/// <summary>
/// BooleanParamControl
/// </summary>
public partial class BooleanParamControl : ContentControl, IComponentConnector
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

	public BooleanParamControl()
	{
		InitializeComponent();
	}
}
