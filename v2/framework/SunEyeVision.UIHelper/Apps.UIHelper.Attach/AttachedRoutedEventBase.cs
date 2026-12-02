using System.Windows;
using System.Windows.Input;

namespace SunEyeVision.UIHelper.Attach;

public class AttachedRoutedEventBase : DependencyObject
{
	public static readonly DependencyProperty CommandProperty = DependencyProperty.RegisterAttached("Command", typeof(ICommand), typeof(AttachedRoutedEventBase), new PropertyMetadata(null));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.RegisterAttached("CommandParameter", typeof(object), typeof(AttachedRoutedEventBase), new PropertyMetadata(null));

	public static ICommand GetCommand(DependencyObject obj)
	{
		return (ICommand)obj.GetValue(CommandProperty);
	}

	public static void SetCommand(DependencyObject obj, ICommand value)
	{
		obj.SetValue(CommandProperty, value);
	}

	public static object GetCommandParameter(DependencyObject obj)
	{
		return obj.GetValue(CommandParameterProperty);
	}

	public static void SetCommandParameter(DependencyObject obj, object value)
	{
		obj.SetValue(CommandParameterProperty, value);
	}
}
