using System;
using System.Reflection;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer;

public class CallCommand : DependencyObject, ICommand
{
	private FrameworkElement element;

	private string methodName;

	private MethodInfo method;

	public static readonly DependencyProperty CanCallProperty = DependencyProperty.Register("CanCall", typeof(bool), typeof(CallCommand), new PropertyMetadata(true));

	public bool CanCall
	{
		get
		{
			return (bool)GetValue(CanCallProperty);
		}
		set
		{
			SetValue(CanCallProperty, value);
		}
	}

	public object DataContext => element.DataContext;

	public event EventHandler CanExecuteChanged;

	public CallCommand(FrameworkElement element, string methodName)
	{
		this.element = element;
		this.methodName = methodName;
		element.DataContextChanged += target_DataContextChanged;
		BindingOperations.SetBinding(this, CanCallProperty, new Binding("DataContext.Can" + methodName)
		{
			Source = element
		});
		GetMethod();
	}

	protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(e);
		if (e.Property == CanCallProperty)
		{
			RaiseCanExecuteChanged();
		}
	}

	private void GetMethod()
	{
		if (DataContext == null)
		{
			method = null;
		}
		else
		{
			method = DataContext.GetType().GetMethod(methodName, Type.EmptyTypes);
		}
	}

	private void target_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		GetMethod();
		RaiseCanExecuteChanged();
	}

	private void RaiseCanExecuteChanged()
	{
		if (CanExecuteChanged != null)
		{
			CanExecuteChanged(this, EventArgs.Empty);
		}
	}

	public bool CanExecute(object parameter)
	{
		return method != null && CanCall;
	}

	public void Execute(object parameter)
	{
		method.Invoke(DataContext, null);
	}
}
