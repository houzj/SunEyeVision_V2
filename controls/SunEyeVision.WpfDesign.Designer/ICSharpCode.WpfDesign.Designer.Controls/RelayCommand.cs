using System;
using System.Windows.Input;

namespace ICSharpCode.WpfDesign.Designer.Controls;

/// <summary>
/// A command that invokes a delegate.
/// The command parameter must be of type T.
/// </summary>
public class RelayCommand<T> : ICommand
{
	private readonly Predicate<T> canExecute;

	private readonly Action<T> execute;

	public event EventHandler CanExecuteChanged
	{
		add
		{
			if (canExecute != null)
			{
				CommandManager.RequerySuggested += value;
			}
		}
		remove
		{
			if (canExecute != null)
			{
				CommandManager.RequerySuggested -= value;
			}
		}
	}

	public RelayCommand(Action<T> execute)
	{
		if (execute == null)
		{
			throw new ArgumentNullException("execute");
		}
		this.execute = execute;
	}

	public RelayCommand(Action<T> execute, Predicate<T> canExecute)
	{
		if (execute == null)
		{
			throw new ArgumentNullException("execute");
		}
		this.execute = execute;
		this.canExecute = canExecute;
	}

	public bool CanExecute(object parameter)
	{
		if (parameter == null || !(parameter is T))
		{
			return false;
		}
		return canExecute == null || canExecute((T)parameter);
	}

	public void Execute(object parameter)
	{
		if (parameter != null)
		{
			execute((T)parameter);
		}
	}
}
/// <summary>
/// A command that invokes a delegate.
/// This class does not provide the command parameter to the delegate -
/// if you need that, use the generic version of this class instead.
/// </summary>
public class RelayCommand : ICommand
{
	private readonly Func<bool> canExecute;

	private readonly Action execute;

	public event EventHandler CanExecuteChanged
	{
		add
		{
			if (canExecute != null)
			{
				CommandManager.RequerySuggested += value;
			}
		}
		remove
		{
			if (canExecute != null)
			{
				CommandManager.RequerySuggested -= value;
			}
		}
	}

	public RelayCommand(Action execute)
	{
		if (execute == null)
		{
			throw new ArgumentNullException("execute");
		}
		this.execute = execute;
	}

	public RelayCommand(Action execute, Func<bool> canExecute)
	{
		if (execute == null)
		{
			throw new ArgumentNullException("execute");
		}
		this.execute = execute;
		this.canExecute = canExecute;
	}

	public bool CanExecute(object parameter)
	{
		return canExecute == null || canExecute();
	}

	public void Execute(object parameter)
	{
		execute();
	}
}
