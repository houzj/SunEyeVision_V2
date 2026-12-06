using System;

namespace ICSharpCode.WpfDesign;

/// <summary>
/// Event arguments specifying a component as parameter.
/// </summary>
public class DesignItemEventArgs : EventArgs
{
	private readonly DesignItem _item;

	/// <summary>
	/// The component affected by the event.
	/// </summary>
	public DesignItem Item => _item;

	/// <summary>
	/// Creates a new ComponentEventArgs instance.
	/// </summary>
	public DesignItemEventArgs(DesignItem item)
	{
		_item = item;
	}
}
