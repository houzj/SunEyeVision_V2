using System.Windows.Input;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Describes a tool that can handle input on the design surface.
/// Modelled after the description on http://urbanpotato.net/Default.aspx/document/2300
/// </summary>
public interface ITool
{
	/// <summary>
	/// Gets the cursor used by the tool.
	/// </summary>
	Cursor Cursor { get; }

	/// <summary>
	/// Activates the tool, attaching its event handlers to the design panel.
	/// </summary>
	void Activate(IDesignPanel designPanel);

	/// <summary>
	/// Deactivates the tool, detaching its event handlers from the design panel.
	/// </summary>
	void Deactivate(IDesignPanel designPanel);
}
