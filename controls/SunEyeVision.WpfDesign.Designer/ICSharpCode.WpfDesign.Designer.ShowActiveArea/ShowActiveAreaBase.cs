using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.ShowActiveArea;

public abstract class ShowActiveAreaBase
{
	protected virtual int GetColumnIndex(FrameworkElement fe, double x)
	{
		return 0;
	}

	protected virtual int GetRowIndex(FrameworkElement fe, double y)
	{
		return 0;
	}

	protected virtual int GetEndColumnIndex(FrameworkElement fe, double x)
	{
		return 0;
	}

	protected virtual int GetEndRowIndex(FrameworkElement fe, double y)
	{
		return 0;
	}

	protected virtual double GetColumnOffset(FrameworkElement fe, int index)
	{
		return 0.0;
	}

	protected virtual double GetRowOffset(FrameworkElement fe, int index)
	{
		return 0.0;
	}

	public virtual Rect GetActiveRect(Rect rect, DesignItem di)
	{
		if (di.View is FrameworkElement fe)
		{
			int columnIndex = GetColumnIndex(fe, rect.Left);
			int num = GetEndColumnIndex(fe, rect.Right);
			if (num < columnIndex)
			{
				num = columnIndex;
			}
			int rowIndex = GetRowIndex(fe, rect.Top);
			int num2 = GetEndRowIndex(fe, rect.Bottom);
			if (num2 < rowIndex)
			{
				num2 = rowIndex;
			}
			return new Rect(new Point(GetColumnOffset(fe, columnIndex), GetRowOffset(fe, rowIndex)), new Point(GetColumnOffset(fe, num + 1), GetRowOffset(fe, num2 + 1)));
		}
		return default;
	}
}
