using System.Windows.Media;

namespace FrontendUI.Design.Controls;

internal class GridBlockInfo
{
	internal int col;

	internal int row;

	internal Brush color;

	public override string ToString()
	{
		return string.Join(",", col, row, color?.ToString() ?? "");
	}
}
