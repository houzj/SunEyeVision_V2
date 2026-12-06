namespace ICSharpCode.WpfDesign;

/// <summary>
/// Event arguments specifying a component and property as parameter.
/// </summary>
public class DesignItemPropertyChangedEventArgs : DesignItemEventArgs
{
	private readonly DesignItemProperty _itemProperty;

	/// <summary>
	/// The property affected by the event.
	/// </summary>
	public DesignItemProperty ItemProperty => _itemProperty;

	/// <summary>
	/// Creates a new ComponentEventArgs instance.
	/// </summary>
	public DesignItemPropertyChangedEventArgs(DesignItem item, DesignItemProperty itemProperty)
		: base(item)
	{
		_itemProperty = itemProperty;
	}
}
