using System.Windows;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Service;

public abstract class AdornerPlacement
{
	private sealed class FillContentPlacement : AdornerPlacement
	{
		public override void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize)
		{
			adorner.Arrange(new Rect(adornedElementSize));
		}
	}

	public static readonly AdornerPlacement FillContent = new FillContentPlacement();

	public abstract void Arrange(AdornerPanel panel, UIElement adorner, Size adornedElementSize);
}
