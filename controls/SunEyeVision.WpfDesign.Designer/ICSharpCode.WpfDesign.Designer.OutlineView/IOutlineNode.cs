using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ICSharpCode.WpfDesign.Designer.OutlineView;

public interface IOutlineNode
{
	ISelectionService SelectionService { get; }

	bool IsExpanded { get; set; }

	DesignItem DesignItem { get; set; }

	bool IsSelected { get; set; }

	bool IsDesignTimeVisible { get; set; }

	bool IsDesignTimeLocked { get; }

	string Name { get; }

	ObservableCollection<IOutlineNode> Children { get; }

	bool CanInsert(IEnumerable<IOutlineNode> nodes, IOutlineNode after, bool copy);

	void Insert(IEnumerable<IOutlineNode> nodes, IOutlineNode after, bool copy);
}
