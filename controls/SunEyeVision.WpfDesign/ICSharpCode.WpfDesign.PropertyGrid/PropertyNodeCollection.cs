using System;

namespace ICSharpCode.WpfDesign.PropertyGrid;

/// <summary>
/// A SortedObservableCollection{PropertyNode, string} that sorts by the PropertyNode's Name.
/// </summary>
public class PropertyNodeCollection : SortedObservableCollection<PropertyNode, string>
{
	/// <summary>
	/// Creates a new PropertyNodeCollection instance.
	/// </summary>
	public PropertyNodeCollection()
		: base((Func<PropertyNode, string>)((PropertyNode n) => n.Name))
	{
	}
}
