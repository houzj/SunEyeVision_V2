using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

public class GridRowSplitterAdorner : GridSplitterAdorner
{
	protected override DependencyProperty RowColumnSizeProperty => RowDefinition.HeightProperty;

	static GridRowSplitterAdorner()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(GridRowSplitterAdorner), new FrameworkPropertyMetadata(typeof(GridRowSplitterAdorner)));
		FrameworkElement.CursorProperty.OverrideMetadata(typeof(GridRowSplitterAdorner), new FrameworkPropertyMetadata(Cursors.SizeNS));
	}

	internal GridRowSplitterAdorner(GridRailAdorner rail, DesignItem gridItem, DesignItem firstRow, DesignItem secondRow)
		: base(rail, gridItem, firstRow, secondRow)
	{
	}

	protected override double GetCoordinate(Point point)
	{
		return point.Y;
	}

	protected override void RememberOriginalSize()
	{
		RowDefinition rowDefinition = (RowDefinition)firstRow.Component;
		RowDefinition rowDefinition2 = (RowDefinition)secondRow.Component;
		original1 = (GridLength)rowDefinition.GetValue(RowDefinition.HeightProperty);
		original2 = (GridLength)rowDefinition2.GetValue(RowDefinition.HeightProperty);
		originalPixelSize1 = rowDefinition.ActualHeight;
		originalPixelSize2 = rowDefinition2.ActualHeight;
	}
}
