using System;
using System.Collections.Generic;
using System.ComponentModel;
using ICSharpCode.WpfDesign.PropertyGrid;

namespace ICSharpCode.WpfDesign.Designer.PropertyGrid;

public interface IPropertyGrid
{
	IEnumerable<DesignItem> SelectedItems { get; set; }

	Dictionary<MemberDescriptor, PropertyNode> NodeFromDescriptor { get; }

	DesignItem SingleItem { get; }

	string Name { get; set; }

	string OldName { get; }

	bool IsNameCorrect { get; set; }

	bool ReloadActive { get; }

	void Reload();

	event EventHandler AggregatePropertiesUpdated;

	event PropertyChangedEventHandler PropertyChanged;
}
