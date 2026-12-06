using System.Windows;
using ICSharpCode.WpfDesign.Adorners;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// Resize thumb that automatically disappears if the adornered element is too small.
/// </summary>
public sealed class ResizeThumb : DesignerThumb
{
	private bool checkWidth;

	private bool checkHeight;

	public ResizeThumb(bool checkWidth, bool checkHeight)
	{
		this.checkWidth = checkWidth;
		this.checkHeight = checkHeight;
	}

	protected override Size ArrangeOverride(Size arrangeBounds)
	{
		if (Parent is AdornerPanel { AdornedElement: not null } adornerPanel)
		{
			if (checkWidth)
			{
				ThumbVisible = PlacementOperation.GetRealElementSize(adornerPanel.AdornedElement).Width > 14.0;
			}
			else if (checkHeight)
			{
				ThumbVisible = PlacementOperation.GetRealElementSize(adornerPanel.AdornedElement).Height > 14.0;
			}
		}
		return base.ArrangeOverride(arrangeBounds);
	}
}
