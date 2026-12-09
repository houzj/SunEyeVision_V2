using System.Windows.Media;

namespace SunEyeVision.FrontendUI.Design.Utility;

public static class Brushes
{
	private static readonly SolidColorBrush _foreground = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 153, 153, 153));

	private static readonly SolidColorBrush _background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 56, 56, 56));

	private static readonly SolidColorBrush _borderBrush = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 26, 26, 26));

	public static Brush Foreground => _foreground;

	public static Brush Background => _background;

	public static Brush BorderBrush => _borderBrush;
}
