using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using ICSharpCode.WpfDesign.Designer.Tool;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// Service supporting Undo/Redo actions on the design surface.
/// </summary>
public sealed class UndoService : IDisposable, INotifyPropertyChanged
{
	private Stack<UndoTransaction> _transactionStack = new Stack<UndoTransaction>();

	private Stack<ITransactionItem> _undoStack = new Stack<ITransactionItem>();

	private Stack<ITransactionItem> _redoStack = new Stack<ITransactionItem>();

	private bool _disposed;

	/// <summary>
	/// Gets if undo actions are available.
	/// </summary>
	public bool CanUndo => _undoStack.Count > 0;

	/// <summary>
	/// Gets the list of names of the available actions on the undo stack.
	/// </summary>
	public IEnumerable<IUndoAction> UndoActions => GetActions(_undoStack);

	/// <summary>
	/// Gets the list of names of the available actions on the undo stack.
	/// </summary>
	public IEnumerable<IUndoAction> RedoActions => GetActions(_redoStack);

	/// <summary>
	/// Gets if there are redo actions available.
	/// </summary>
	public bool CanRedo => _redoStack.Count > 0;

	public event PropertyChangedEventHandler PropertyChanged;

	/// <summary>
	/// Is raised when the undo stack has changed.
	/// </summary>
	public event EventHandler UndoStackChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal UndoTransaction StartTransaction(ICollection<DesignItem> affectedItems)
	{
		UndoTransaction undoTransaction = new UndoTransaction(affectedItems);
		_transactionStack.Push(undoTransaction);
		WeakEventManager<UndoTransaction, EventArgs>.AddHandler(undoTransaction, "Committed", TransactionFinished);
		WeakEventManager<UndoTransaction, EventArgs>.AddHandler(undoTransaction, "RolledBack", TransactionFinished);
		WeakEventManager<UndoTransaction, EventArgs>.AddHandler(undoTransaction, "Committed", Committed);
		return undoTransaction;
	}

	private void Committed(object sender, EventArgs e)
	{
		Execute((UndoTransaction)sender);
	}

	private void TransactionFinished(object sender, EventArgs e)
	{
		if (sender != _transactionStack.Pop())
		{
			throw new Exception("Invalid transaction finish, nested transactions must finish first");
		}
	}

	public void Execute(ITransactionItem item)
	{
		if (_transactionStack.Count == 0)
		{
			item.Do();
			_undoStack.Push(item);
			_redoStack.Clear();
			OnUndoStackChanged(EventArgs.Empty);
		}
		else
		{
			_transactionStack.Peek().Execute(item);
		}
		NotifyStatus();
	}

	private void NotifyStatus()
	{
		OnPropertyChanged("CanUndo");
		OnPropertyChanged("CanRedo");
	}

	private void OnUndoStackChanged(EventArgs e)
	{
		if (UndoStackChanged != null)
		{
			UndoStackChanged(this, e);
		}
	}

	/// <summary>
	/// Undoes the last action.
	/// </summary>
	public void Undo()
	{
		if (!CanUndo)
		{
			throw new InvalidOperationException("Cannot Undo: undo stack is empty");
		}
		if (_transactionStack.Count != 0)
		{
			throw new InvalidOperationException("Cannot Undo while transaction is running");
		}
		ITransactionItem transactionItem = _undoStack.Pop();
		try
		{
			transactionItem.Undo();
			_redoStack.Push(transactionItem);
			OnUndoStackChanged(EventArgs.Empty);
		}
		catch
		{
			Clear();
			throw;
		}
		finally
		{
			NotifyStatus();
		}
	}

	private static IEnumerable<IUndoAction> GetActions(Stack<ITransactionItem> stack)
	{
		foreach (ITransactionItem item in stack)
		{
			yield return item;
		}
	}

	/// <summary>
	/// Redoes a previously undone action.
	/// </summary>
	public void Redo()
	{
		if (!CanRedo)
		{
			throw new InvalidOperationException("Cannot Redo: redo stack is empty");
		}
		if (_transactionStack.Count != 0)
		{
			throw new InvalidOperationException("Cannot Redo while transaction is running");
		}
		ITransactionItem transactionItem = _redoStack.Pop();
		try
		{
			transactionItem.Do();
			_undoStack.Push(transactionItem);
			OnUndoStackChanged(EventArgs.Empty);
		}
		catch
		{
			Clear();
			throw;
		}
		finally
		{
			NotifyStatus();
		}
	}

	/// <summary>
	/// Clears saved actions (both undo and redo stack).
	/// </summary>
	public void Clear()
	{
		_undoStack.Clear();
		_redoStack.Clear();
		OnUndoStackChanged(EventArgs.Empty);
		NotifyStatus();
	}

	~UndoService()
	{
		Dispose(dispose: false);
	}

	public void Dispose()
	{
		Dispose(dispose: true);
	}

	private void Dispose(bool dispose)
	{
		if (!_disposed)
		{
			if (dispose)
			{
				Clear();
				_transactionStack.Clear();
			}
			this.RemoveEvents();
			_disposed = true;
		}
	}
}
