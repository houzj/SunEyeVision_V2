using System;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace VMControls.WPF.Release.Front;

/// <summary>
/// TableControl.xaml 的交互逻辑
/// </summary>
/// <summary>
/// TableControl
/// </summary>
public partial class TableControl : ContentControl, IComponentConnector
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

	public object ColumnsDataSource
	{
		get
		{
			return PART_Control.ColumnsDataSource;
		}
		set
		{
			object columnsDataSource;
			if ((columnsDataSource = value) != null)
			{
				PART_Control.ColumnsDataSource = columnsDataSource;
				return;
			}
			throw new ArgumentException("ColumnsDataSource Type Error!");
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

	public System.Windows.Media.Brush TitleColor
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

	public System.Windows.Media.Brush TitleTextColor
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

	public object ColumnCountSource
	{
		get
		{
			return PART_Control.ColumnCountSource;
		}
		set
		{
			object columnCountSource;
			if ((columnCountSource = value) != null)
			{
				PART_Control.ColumnCountSource = columnCountSource;
				return;
			}
			throw new ArgumentException("ColumnCountSource Type Error!");
		}
	}

	public object RowCountSource
	{
		get
		{
			return PART_Control.RowCountSource;
		}
		set
		{
			object rowCountSource;
			if ((rowCountSource = value) != null)
			{
				PART_Control.RowCountSource = rowCountSource;
				return;
			}
			throw new ArgumentException("RowCountSource Type Error!");
		}
	}

	public string RowTitleName
	{
		get
		{
			return PART_Control.RowTitleName;
		}
		set
		{
			PART_Control.RowTitleName = value;
		}
	}

	/// <summary>
	/// 表格内容行背景色
	/// </summary>
	public System.Windows.Media.Brush RowBackgroundColor
	{
		get
		{
			return PART_Control.RowBackgroundColor;
		}
		set
		{
			PART_Control.RowBackgroundColor = value;
		}
	}

	/// <summary>
	/// 表格内容交替行背景色
	/// </summary>
	public System.Windows.Media.Brush AlternatingRowBackgroundColor
	{
		get
		{
			return PART_Control.AlternatingRowBackgroundColor;
		}
		set
		{
			PART_Control.AlternatingRowBackgroundColor = value;
		}
	}

	/// <summary>
	/// 表格列头行背景色
	/// </summary>
	public System.Windows.Media.Brush DataGridColumnHeaderBackgroundColor
	{
		get
		{
			return PART_Control.DataGridColumnHeaderBackgroundColor;
		}
		set
		{
			PART_Control.DataGridColumnHeaderBackgroundColor = value;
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

	public TableControl()
	{
		InitializeComponent();
	}
}
