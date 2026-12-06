using System;
using System.Collections.Generic;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Manages selecting components.
/// </summary>
public interface ISelectionService
{
	/// <summary>
	/// Gets the collection of selected components.
	/// This is a copy of the actual selected components collection, the returned copy
	/// of the collection will not reflect future changes to the selection.
	/// </summary>
	ICollection<DesignItem> SelectedItems { get; }

	/// <summary>Gets the object that is currently the primary selected object.</summary>
	/// <returns>The object that is currently the primary selected object.</returns>
	DesignItem PrimarySelection { get; }

	/// <summary>Gets the count of selected objects.</summary>
	/// <returns>The number of selected objects.</returns>
	int SelectionCount { get; }

	/// <summary>Occurs when the current selection is about to change.</summary>
	event EventHandler SelectionChanging;

	/// <summary>Occurs after the current selection has changed.</summary>
	event EventHandler<DesignItemCollectionEventArgs> SelectionChanged;

	/// <summary>Occurs when the primary selection is about to change.</summary>
	event EventHandler PrimarySelectionChanging;

	/// <summary>Occurs after the primary selection has changed.</summary>
	event EventHandler PrimarySelectionChanged;

	/// <summary>
	/// Gets if the specified component is selected.
	/// </summary>
	bool IsComponentSelected(DesignItem component);

	/// <summary>
	/// Replaces the current selection with the specified selection.
	/// </summary>
	void SetSelectedComponents(ICollection<DesignItem> components);

	/// <summary>
	/// Modifies the current selection using the specified components and selectionType.
	/// </summary>
	void SetSelectedComponents(ICollection<DesignItem> components, SelectionTypes selectionType);
}
