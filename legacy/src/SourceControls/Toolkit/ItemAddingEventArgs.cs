using System.Windows;
using SunEyeVision.SourceCommon.Controls.Core;

namespace SunEyeVision.SourceCommon.Controls;

public class ItemAddingEventArgs : CancelRoutedEventArgs
{
	public object Item { get; set; }

	public ItemAddingEventArgs(RoutedEvent itemAddingEvent, object itemAdding)
		: base(itemAddingEvent)
	{
		Item = itemAdding;
	}
}
