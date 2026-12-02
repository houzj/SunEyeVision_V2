using System;
using System.Windows;
using System.Windows.Input;

namespace SunEyeVision.UIHelper.Attach;

public class EventOfMouseDownToDoubleClick : AttachedRoutedEventBase
{
	public static readonly DependencyProperty EventProperty = DependencyProperty.RegisterAttached("Event", typeof(RoutedEvent), typeof(EventOfMouseDownToDoubleClick), new PropertyMetadata(null, OnEventChanged));

	private static void Control_MouseDoubleClick(object sender, EventArgs e)
	{
		MouseButtonEventArgs e2 = e as MouseButtonEventArgs;
		if (e2.ClickCount == 2)
		{
			DependencyObject obj = sender as DependencyObject;
			ICommand command = AttachedRoutedEventBase.GetCommand(obj);
			object commandParameter = AttachedRoutedEventBase.GetCommandParameter(obj);
			if (command.CanExecute(null))
			{
				command.Execute(commandParameter);
			}
		}
	}

	public static RoutedEvent GetEvent(DependencyObject obj)
	{
		return (RoutedEvent)obj.GetValue(EventProperty);
	}

	public static void SetEvent(DependencyObject obj, RoutedEvent value)
	{
		obj.SetValue(EventProperty, value);
	}

	private static void OnEventChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RoutedEvent routedEvent = GetEvent(d);
		(d as UIElement).AddHandler(routedEvent, new RoutedEventHandler(Control_MouseDoubleClick));
	}
}
