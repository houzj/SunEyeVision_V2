using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Represents a top level window.
/// </summary>
public interface ITopLevelWindow
{
	/// <summary>
	/// Sets child.Owner to the top level window.
	/// </summary>
	void SetOwner(Window child);

	/// <summary>
	/// Activates the window.
	/// </summary>
	bool Activate();
}
