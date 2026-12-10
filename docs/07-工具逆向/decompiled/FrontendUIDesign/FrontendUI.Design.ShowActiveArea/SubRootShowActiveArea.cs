using System.Linq;
using System.Windows;
using System.Windows.Controls;
using FrontendUI.Design.Controls;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer.ShowActiveArea;

namespace FrontendUI.Design.ShowActiveArea;

public class SubRootShowActiveArea : GridShowActiveArea
{
	public override Rect GetActiveRect(Rect rect, DesignItem di)
	{
		if (di.View is SubRoot subRoot)
		{
			rect = GetRealRect(subRoot, rect);
			int columnIndex = ((ShowActiveAreaBase)this).GetColumnIndex((FrameworkElement)subRoot, rect.Left);
			int num = ((ShowActiveAreaBase)this).GetEndColumnIndex((FrameworkElement)subRoot, rect.Right);
			if (num < columnIndex)
			{
				num = columnIndex;
			}
			int rowIndex = ((ShowActiveAreaBase)this).GetRowIndex((FrameworkElement)subRoot, rect.Top);
			int num2 = ((ShowActiveAreaBase)this).GetEndRowIndex((FrameworkElement)subRoot, rect.Bottom);
			if (num2 < rowIndex)
			{
				num2 = rowIndex;
			}
			return new Rect(new Point(((ShowActiveAreaBase)this).GetColumnOffset((FrameworkElement)subRoot, columnIndex), ((ShowActiveAreaBase)this).GetRowOffset((FrameworkElement)subRoot, rowIndex)), new Point(((ShowActiveAreaBase)this).GetColumnOffset((FrameworkElement)subRoot, num + 1), ((ShowActiveAreaBase)this).GetRowOffset((FrameworkElement)subRoot, num2 + 1)));
		}
		return default;
	}

	private Rect GetRealRect(SubRoot fe, Rect rect)
	{
		Point point = new Point(rect.Left, rect.Top);
		foreach (SubBorder item in fe.Children.OfType<SubBorder>())
		{
			RowDefinition rowDefinition = ((fe.RowDefinitions.Count > 0) ? fe.RowDefinitions[Grid.GetRow(item)] : null);
			ColumnDefinition columnDefinition = ((fe.ColumnDefinitions.Count > 0) ? fe.ColumnDefinitions[Grid.GetColumn(item)] : null);
			RowDefinition rowDefinition2 = ((fe.RowDefinitions.Count > 0) ? fe.RowDefinitions[Grid.GetRow(item) + Grid.GetRowSpan(item) - 1] : null);
			ColumnDefinition columnDefinition2 = ((fe.ColumnDefinitions.Count > 0) ? fe.ColumnDefinitions[Grid.GetColumn(item) + Grid.GetColumnSpan(item) - 1] : null);
			double x = columnDefinition?.Offset ?? 0.0;
			double y = rowDefinition?.Offset ?? 0.0;
			double width = ((columnDefinition2 != null && columnDefinition != null) ? (columnDefinition2.Offset - columnDefinition.Offset + columnDefinition2.ActualWidth) : fe.ActualWidth);
			double height = ((rowDefinition2 != null && rowDefinition != null) ? (rowDefinition2.Offset - rowDefinition.Offset + rowDefinition2.ActualHeight) : fe.ActualHeight);
			Rect result = new Rect(x, y, width, height);
			if (result.Contains(point))
			{
				return result;
			}
		}
		return rect;
	}
}
