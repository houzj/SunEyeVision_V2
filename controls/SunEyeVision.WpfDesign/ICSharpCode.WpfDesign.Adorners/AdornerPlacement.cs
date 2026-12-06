using System.Windows;

namespace ICSharpCode.WpfDesign.Adorners;

/// <summary>
/// Defines how a design-time adorner is placed.
/// </summary>
public abstract class AdornerPlacement
{
	private sealed class FillContentPlacement : AdornerPlacement
	{
		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			adorner.Arrange(new Rect(adornedElementSize));
		}
	}

	/// <summary>
	/// A placement instance that places the adorner above the content, using the same bounds as the content.
	/// </summary>
	public static readonly AdornerPlacement FillContent = new FillContentPlacement();

	/// <summary>
	/// Arranges the adorner element on the specified adorner panel.
	/// </summary>
	public abstract void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize);
}
