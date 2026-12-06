using System;
using System.Collections.Generic;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Event arguments specifying a component as parameter.
/// </summary>
public class DesignItemCollectionEventArgs : EventArgs
{
	private readonly ICollection<DesignItem> _items;

	/// <summary>
	/// The components affected by the event.
	/// </summary>
	public ICollection<DesignItem> Items => _items;

	/// <summary>
	/// Creates a new ComponentCollectionEventArgs instance.
	/// </summary>
	public DesignItemCollectionEventArgs(ICollection<DesignItem> items)
	{
		_items = items;
	}
}
