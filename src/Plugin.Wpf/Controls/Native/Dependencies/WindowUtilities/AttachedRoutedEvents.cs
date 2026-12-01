using System;
using System.Windows;
using System.Windows.Input;

namespace SunEyeVision.Plugin.Wpf.Native.Dependencies.WindowUtilities.Attach;

/// <summary>
/// 原厂 <c>Apps.UIHelper.Attach.AttachedRoutedEventBase</c>：把命令与命令参数挂到任意元素（附加属性）。
/// </summary>
public class AttachedRoutedEventBase : DependencyObject
{
    public static readonly DependencyProperty CommandProperty = DependencyProperty.RegisterAttached(
        "Command", typeof(ICommand), typeof(AttachedRoutedEventBase), new PropertyMetadata(null));

    public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.RegisterAttached(
        "CommandParameter", typeof(object), typeof(AttachedRoutedEventBase), new PropertyMetadata(null));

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

/// <summary>原厂 <c>Apps.UIHelper.Attach.AttachedRoutedEvent</c>：路由事件直接触发命令。</summary>
public class AttachedRoutedEvent : AttachedRoutedEventBase
{
    public static readonly DependencyProperty EventProperty = DependencyProperty.RegisterAttached(
        "Event", typeof(RoutedEvent), typeof(AttachedRoutedEvent), new PropertyMetadata(null, OnEventChanged));

    private static void Control_MouseDoubleClick(object sender, EventArgs e)
    {
        MouseButtonEventArgs e2 = e as MouseButtonEventArgs;
        e2.Handled = true;
        DependencyObject obj = sender as DependencyObject;
        ICommand command = AttachedRoutedEventBase.GetCommand(obj);
        object commandParameter = AttachedRoutedEventBase.GetCommandParameter(obj);
        if (command.CanExecute(null))
        {
            command.Execute(commandParameter);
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
        if (routedEvent != null)
        {
            (d as UIElement).AddHandler(routedEvent, new RoutedEventHandler(Control_MouseDoubleClick));
        }
    }
}

/// <summary>原厂 <c>Apps.UIHelper.Attach.EventOfMouseDownToDoubleClick</c>：把双击（ClickCount==2）转成命令。</summary>
public class EventOfMouseDownToDoubleClick : AttachedRoutedEventBase
{
    public static readonly DependencyProperty EventProperty = DependencyProperty.RegisterAttached(
        "Event", typeof(RoutedEvent), typeof(EventOfMouseDownToDoubleClick), new PropertyMetadata(null, OnEventChanged));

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
