namespace ICSharpCode.WpfDesign;

/// <summary>
/// Service for providing the designer with information about available event handlers.
/// </summary>
public interface IEventHandlerService
{
	/// <summary>
	/// Creates an event handler for the specified event.
	/// </summary>
	void CreateEventHandler(DesignItemProperty eventProperty);

	/// <summary>
	/// Gets the default event of the specified design item.
	/// </summary>
	DesignItemProperty GetDefaultEvent(DesignItem item);
}
