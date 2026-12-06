using System.Windows;

namespace ICSharpCode.WpfDesign.Designer.ShowActiveArea;

public sealed class CanvasShowActiveArea : ShowActiveAreaBase
{
	protected override double GetColumnOffset(FrameworkElement fe, int index)
	{
		if (index == 0)
		{
			return 0.0;
		}
		return fe.ActualWidth;
	}

	protected override double GetRowOffset(FrameworkElement fe, int index)
	{
		if (index == 0)
		{
			return 0.0;
		}
		return fe.ActualHeight;
	}

	protected override int GetColumnIndex(FrameworkElement fe, double x)
	{
		return 0;
	}

	protected override int GetRowIndex(FrameworkElement fe, double y)
	{
		return 0;
	}

	protected override int GetEndColumnIndex(FrameworkElement fe, double x)
	{
		return 0;
	}

	protected override int GetEndRowIndex(FrameworkElement fe, double y)
	{
		return 0;
	}
}
