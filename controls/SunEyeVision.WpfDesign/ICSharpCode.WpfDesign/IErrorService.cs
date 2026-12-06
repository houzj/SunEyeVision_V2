using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Service for showing error UI.
/// </summary>
public interface IErrorService
{
	/// <summary>
	/// Shows an error tool tip.
	/// </summary>
	void ShowErrorTooltip(FrameworkElement attachTo, UIElement errorElement);
}
