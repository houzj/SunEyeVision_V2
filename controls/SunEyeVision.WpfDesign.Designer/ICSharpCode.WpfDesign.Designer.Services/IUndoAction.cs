using System.Collections.Generic;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// Describes an action available on the undo or redo stack.
/// </summary>
public interface IUndoAction
{
	/// <summary>
	/// The list of elements affected by the action.
	/// </summary>
	ICollection<DesignItem> AffectedElements { get; }

	/// <summary>
	/// The title of the action.
	/// </summary>
	string Title { get; }
}
