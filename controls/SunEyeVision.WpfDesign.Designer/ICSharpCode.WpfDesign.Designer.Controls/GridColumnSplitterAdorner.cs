using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public sealed class GridColumnSplitterAdorner : GridSplitterAdorner
{
	protected override DependencyProperty RowColumnSizeProperty => ColumnDefinition.WidthProperty;

	static GridColumnSplitterAdorner()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(GridColumnSplitterAdorner), new FrameworkPropertyMetadata(typeof(GridColumnSplitterAdorner)));
		FrameworkElement.CursorProperty.OverrideMetadata(typeof(GridColumnSplitterAdorner), new FrameworkPropertyMetadata(Cursors.SizeWE));
	}

	internal GridColumnSplitterAdorner(GridRailAdorner rail, DesignItem gridItem, DesignItem firstRow, DesignItem secondRow)
		: base(rail, gridItem, firstRow, secondRow)
	{
	}

	protected override double GetCoordinate(Point point)
	{
		return point.X;
	}

	protected override void RememberOriginalSize()
	{
		ColumnDefinition columnDefinition = (ColumnDefinition)firstRow.Component;
		ColumnDefinition columnDefinition2 = (ColumnDefinition)secondRow.Component;
		original1 = (GridLength)columnDefinition.GetValue(ColumnDefinition.WidthProperty);
		original2 = (GridLength)columnDefinition2.GetValue(ColumnDefinition.WidthProperty);
		originalPixelSize1 = columnDefinition.ActualWidth;
		originalPixelSize2 = columnDefinition2.ActualWidth;
	}
}
