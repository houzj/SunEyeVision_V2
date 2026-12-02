using System.Collections.Specialized;
using System.Windows.Controls;
using Microsoft.Xaml.Behaviors;

namespace SunEyeVision.GateWay.Control.Behaviors;

public class ListBoxScrollToBottomBehavior : Behavior<ListBox>
{
	protected override void OnAttached()
	{
		base.OnAttached();
		((INotifyCollectionChanged)base.AssociatedObject.Items).CollectionChanged += ListBoxScrollToBottomBehavior_CollectionChanged;
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		((INotifyCollectionChanged)base.AssociatedObject.Items).CollectionChanged -= ListBoxScrollToBottomBehavior_CollectionChanged;
	}

	private void ListBoxScrollToBottomBehavior_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (base.AssociatedObject.HasItems)
		{
			base.AssociatedObject.ScrollIntoView(base.AssociatedObject.Items[base.AssociatedObject.Items.Count - 1]);
		}
	}
}
