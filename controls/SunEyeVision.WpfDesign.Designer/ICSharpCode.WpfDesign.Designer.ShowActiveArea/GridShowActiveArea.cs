using System.Windows;
using System.Windows.Controls;

namespace ICSharpCode.WpfDesign.Designer.ShowActiveArea;

public class GridShowActiveArea : ShowActiveAreaBase
{
	private const double epsilon = 1E-08;

	protected override int GetColumnIndex(FrameworkElement fe, double x)
	{
		Grid grid = fe as Grid;
		if (grid.ColumnDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.ColumnDefinitions.Count; i++)
		{
			if (x < grid.ColumnDefinitions[i].Offset - 1E-08)
			{
				return i - 1;
			}
		}
		return grid.ColumnDefinitions.Count - 1;
	}

	protected override int GetRowIndex(FrameworkElement fe, double y)
	{
		Grid grid = fe as Grid;
		if (grid.RowDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.RowDefinitions.Count; i++)
		{
			if (y < grid.RowDefinitions[i].Offset - 1E-08)
			{
				return i - 1;
			}
		}
		return grid.RowDefinitions.Count - 1;
	}

	protected override int GetEndColumnIndex(FrameworkElement fe, double x)
	{
		Grid grid = fe as Grid;
		if (grid.ColumnDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.ColumnDefinitions.Count; i++)
		{
			if (x <= grid.ColumnDefinitions[i].Offset + 1E-08)
			{
				return i - 1;
			}
		}
		return grid.ColumnDefinitions.Count - 1;
	}

	protected override int GetEndRowIndex(FrameworkElement fe, double y)
	{
		Grid grid = fe as Grid;
		if (grid.RowDefinitions.Count == 0)
		{
			return 0;
		}
		for (int i = 1; i < grid.RowDefinitions.Count; i++)
		{
			if (y <= grid.RowDefinitions[i].Offset + 1E-08)
			{
				return i - 1;
			}
		}
		return grid.RowDefinitions.Count - 1;
	}

	protected override double GetColumnOffset(FrameworkElement fe, int index)
	{
		Grid grid = fe as Grid;
		if (index == 0)
		{
			return 0.0;
		}
		if (index < grid.ColumnDefinitions.Count)
		{
			return grid.ColumnDefinitions[index].Offset;
		}
		return grid.ActualWidth;
	}

	protected override double GetRowOffset(FrameworkElement fe, int index)
	{
		Grid grid = fe as Grid;
		if (index == 0)
		{
			return 0.0;
		}
		if (index < grid.RowDefinitions.Count)
		{
			return grid.RowDefinitions[index].Offset;
		}
		return grid.ActualHeight;
	}
}
