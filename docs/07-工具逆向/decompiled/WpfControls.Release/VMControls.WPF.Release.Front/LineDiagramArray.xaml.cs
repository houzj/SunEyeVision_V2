using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace VMControls.WPF.Release.Front;

/// <summary>
/// LineDiagramArray.xaml 的交互逻辑
/// </summary>
/// <summary>
/// LineDiagramArray
/// </summary>
public partial class LineDiagramArray : ContentControl, IComponentConnector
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

	public Brush CoordinateAxisColor
	{
		get
		{
			return PART_Control.CoordinateAxisColor;
		}
		set
		{
			PART_Control.CoordinateAxisColor = value;
		}
	}

	/// <summary>
	/// 背景色
	/// </summary>
	public Brush GraphBackground
	{
		get
		{
			return PART_Control.GraphBackground;
		}
		set
		{
			PART_Control.GraphBackground = value;
		}
	}

	/// <summary>
	/// 标题栏显示控制
	/// </summary>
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

	public LineDiagramArray()
	{
		InitializeComponent();
	}
}
