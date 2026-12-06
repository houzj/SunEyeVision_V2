using System;
using System.Collections.Generic;
using System.Windows;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// 拖拽多选
/// </summary>
public interface IDragMulSelctionService
{
	DesignItem PrimarySelection { get; }

	Rect SelectionRect { get; set; }

	event EventHandler<Rect> SelectionChanging;

	/// <summary>
	/// 开始拖
	/// </summary>
	/// <param name="components"></param>
	event EventHandler<DesignItemCollectionEventArgs> SelectionChanged;

	/// <summary>
	/// Gets if the specified component is selected.
	/// </summary>
	bool IsComponentSelected(DesignItem component);

	void SetSelectedStartDrag(ICollection<DesignItem> components, SelectionTypes selectionType);

	/// <summary>
	/// Replaces the current selection with the specified selection.
	/// </summary>
	void SetSelectedComponents(ICollection<DesignItem> components, Rect rect);

	void ClearSelected(DesignItemCollectionEventArgs e);
}
