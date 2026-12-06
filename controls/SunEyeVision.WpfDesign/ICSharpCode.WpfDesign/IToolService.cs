using System;
using System.Windows.Media;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Service that manages tool selection.
/// </summary>
public interface IToolService
{
	/// <summary>
	/// Set custom HitTestFilterCallback for DesignPanel
	/// </summary>
	HitTestFilterCallback DesignPanelHitTestFilterCallback { set; }

	/// <summary>
	/// Gets the 'pointer' tool.
	/// The pointer tool is the default tool for selecting and moving elements.
	/// </summary>
	ITool PointerTool { get; }

	/// <summary>
	/// Gets/Sets the currently selected tool.
	/// </summary>
	ITool CurrentTool { get; set; }

	/// <summary>
	/// Is raised when the current tool changes.
	/// </summary>
	event EventHandler CurrentToolChanged;
}
