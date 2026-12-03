using System;
using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace VMControls.WPF.Release.Front;

/// <summary>
/// SubWindow.xaml 的交互逻辑
/// </summary>
/// <summary>
/// SubWindow
/// </summary>
public partial class SubWindow : ContentControl, IComponentConnector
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

	public uint CornerRadius
	{
		get
		{
			return PART_Control.CornerRadius;
		}
		set
		{
			PART_Control.CornerRadius = value;
		}
	}

	public bool ShowIcon
	{
		get
		{
			return PART_Control.ShowIcon;
		}
		set
		{
			PART_Control.ShowIcon = value;
		}
	}

	public object DocumentDataSource
	{
		get
		{
			return PART_Control.DocumentDataSource;
		}
		set
		{
			object documentDataSource;
			if ((documentDataSource = value) != null)
			{
				PART_Control.DocumentDataSource = documentDataSource;
				return;
			}
			throw new ArgumentException("DocumentDataSource Type Error!");
		}
	}

	public object TextDataSource
	{
		get
		{
			return PART_Control.TextDataSource;
		}
		set
		{
			object textDataSource;
			if ((textDataSource = value) != null)
			{
				PART_Control.TextDataSource = textDataSource;
				return;
			}
			throw new ArgumentException("TextDataSource Type Error!");
		}
	}

	public object SubWindowPasswordSource
	{
		get
		{
			return PART_Control.SubWindowPasswordSource;
		}
		set
		{
			object subWindowPasswordSource;
			if ((subWindowPasswordSource = value) != null)
			{
				PART_Control.SubWindowPasswordSource = subWindowPasswordSource;
				return;
			}
			throw new ArgumentException("SubWindowPasswordSource Type Error!");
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

	public SubWindow()
	{
		InitializeComponent();
	}
}
