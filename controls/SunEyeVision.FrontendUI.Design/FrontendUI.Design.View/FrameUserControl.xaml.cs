using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using SunEyeVision.FrontendUI.Design.Controls;
using SunEyeVision.FrontendUI.Design.Tool;

namespace SunEyeVision.FrontendUI.Design.View;

public partial class FrameUserControl : UserControl, IComponentConnector
{
	private List<Border> _gridBorderList = new List<Border>();

	public static readonly DependencyProperty FrameTypeAProperty = DependencyProperty.Register("FrameTypeA", typeof(FrameType?), typeof(FrameUserControl), new PropertyMetadata(null, FrameTypeChangedCallback));

	public static readonly DependencyProperty RowCountProperty = DependencyProperty.Register("RowCount", typeof(int), typeof(FrameUserControl), new PropertyMetadata(1, RowCountChangedCallback));

	public static readonly DependencyProperty ColumnCountProperty = DependencyProperty.Register("ColumnCount", typeof(int), typeof(FrameUserControl), new PropertyMetadata(1, ColumnCountChangedCallback));

	public static readonly DependencyProperty FrameBrushProperty = DependencyProperty.Register("FrameBrush", typeof(SolidColorBrush), typeof(FrameUserControl), new PropertyMetadata(Brushes.Black, OnFrameBrushChanged));

	public FrameType? FrameTypeA
	{
		get
		{
			return (FrameType?)GetValue(FrameTypeAProperty);
		}
		set
		{
			SetValue(FrameTypeAProperty, value);
		}
	}

	public int RowCount
	{
		get
		{
			return (int)GetValue(RowCountProperty);
		}
		set
		{
			SetValue(RowCountProperty, value);
		}
	}

	public int ColumnCount
	{
		get
		{
			return (int)GetValue(ColumnCountProperty);
		}
		set
		{
			SetValue(ColumnCountProperty, value);
		}
	}

	public SolidColorBrush FrameBrush
	{
		get
		{
			return (SolidColorBrush)GetValue(FrameBrushProperty);
		}
		set
		{
			SetValue(FrameBrushProperty, value);
		}
	}

	public FrameUserControl()
	{
		InitializeComponent();
	}

	public static void FrameTypeChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameUserControl frameUserControl = d as FrameUserControl;
		FrameType frameType = (FrameType)e.NewValue;
		frameUserControl.grid.ColumnDefinitions.Clear();
		if (frameType == FrameType.Custom)
		{
			frameUserControl.CustomBtn.Visibility = Visibility.Visible;
			frameUserControl.Background = Brushes.Transparent;
			frameUserControl.BorderBrush = Brushes.Transparent;
			return;
		}
		FrameTypeHelper.ConvertTypeToGridLayoutInfo(frameType, out var nRowCount, out var ColumCount);
		for (int i = 0; i < ColumCount; i++)
		{
			frameUserControl.grid.ColumnDefinitions.Add(new ColumnDefinition());
		}
		for (int j = 0; j < nRowCount; j++)
		{
			frameUserControl.grid.RowDefinitions.Add(new RowDefinition());
		}
		frameUserControl.Showborder();
	}

	public static void RowCountChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameUserControl frameUserControl = d as FrameUserControl;
		int num = (int)e.NewValue;
		frameUserControl.grid.RowDefinitions.Clear();
		for (int i = 0; i < num; i++)
		{
			frameUserControl.grid.RowDefinitions.Add(new RowDefinition());
		}
		frameUserControl.Showborder();
	}

	public static void ColumnCountChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameUserControl frameUserControl = d as FrameUserControl;
		int num = (int)e.NewValue;
		frameUserControl.grid.ColumnDefinitions.Clear();
		for (int i = 0; i < num; i++)
		{
			frameUserControl.grid.ColumnDefinitions.Add(new ColumnDefinition());
		}
		frameUserControl.Showborder();
	}

	private static void OnFrameBrushChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FrameUserControl frameUserControl = d as FrameUserControl;
		SolidColorBrush background = e.NewValue as SolidColorBrush;
		foreach (Border item in frameUserControl.grid.Children.OfType<Border>())
		{
			item.Background = background;
		}
	}

	public void Showborder()
	{
		showborder(FrameBrush, 1, bShowOutLineBorder: false);
	}

	protected void showborder(SolidColorBrush borderColor, int nBorderThickness, bool bShowOutLineBorder = true)
	{
		foreach (Border gridBorder in _gridBorderList)
		{
			if (grid.Children.Contains(gridBorder))
			{
				grid.Children.Remove(gridBorder);
			}
		}
		_gridBorderList.Clear();
		int num = grid.RowDefinitions.Count;
		int num2 = grid.ColumnDefinitions.Count;
		if (num > 0 || num2 > 0)
		{
			num = Math.Max(num, 1);
			num2 = Math.Max(num2, 1);
		}
		if (bShowOutLineBorder)
		{
			Border border = new Border
			{
				BorderBrush = borderColor,
				BorderThickness = new Thickness(nBorderThickness),
				SnapsToDevicePixels = true,
				Margin = new Thickness(-1.0, -1.0, 0.0, 0.0)
			};
			Grid.SetRow(border, 0);
			Grid.SetColumn(border, 0);
			if (num > 0)
			{
				Grid.SetRowSpan(border, num);
			}
			if (num2 > 0)
			{
				Grid.SetColumnSpan(border, num2);
			}
			Panel.SetZIndex(border, -1);
			grid.Children.Add(border);
			_gridBorderList.Add(border);
		}
		if (num * num2 < 1)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				Border border2 = new Border
				{
					Background = borderColor,
					BorderBrush = Brushes.Transparent,
					BorderThickness = new Thickness(nBorderThickness, nBorderThickness, nBorderThickness, nBorderThickness),
					SnapsToDevicePixels = true
				};
				Thickness borderThickness = border2.BorderThickness;
				if (i == 0)
				{
					borderThickness.Top = 0.0;
					border2.BorderThickness = borderThickness;
				}
				if (j == 0)
				{
					borderThickness.Left = 0.0;
					border2.BorderThickness = borderThickness;
				}
				if (j == num2 - 1)
				{
					borderThickness.Right = 0.0;
					border2.BorderThickness = borderThickness;
				}
				if (i == num - 1)
				{
					borderThickness.Bottom = 0.0;
					border2.BorderThickness = borderThickness;
				}
				Grid.SetRow(border2, i);
				Grid.SetColumn(border2, j);
				Panel.SetZIndex(border2, -1);
				border2.IsHitTestVisible = false;
				grid.Children.Add(border2);
				_gridBorderList.Add(border2);
			}
		}
	}
}
