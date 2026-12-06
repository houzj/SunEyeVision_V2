using System;
using System.Collections.Generic;

namespace ICSharpCode.WpfDesign.Designer.Services;

/// <summary>
/// Supports ChangeGroup transactions and undo behavior.
/// </summary>
internal sealed class UndoTransaction : ChangeGroup, ITransactionItem, IUndoAction
{
	public enum TransactionState
	{
		Open,
		Completed,
		Undone,
		Failed
	}

	private readonly ICollection<DesignItem> affectedElements;

	private TransactionState _state;

	private List<ITransactionItem> items = new List<ITransactionItem>();

	public ICollection<DesignItem> AffectedElements => affectedElements;

	public TransactionState State => _state;

	public event EventHandler Committed;

	public event EventHandler RolledBack;

	internal UndoTransaction(ICollection<DesignItem> affectedElements)
	{
		this.affectedElements = affectedElements;
	}

	public void Execute(ITransactionItem item)
	{
		AssertState(TransactionState.Open);
		item.Do();
		foreach (ITransactionItem item2 in items)
		{
			if (item2.MergeWith(item))
			{
				return;
			}
		}
		items.Add(item);
	}

	private void AssertState(TransactionState expectedState)
	{
		if (_state != expectedState)
		{
			throw new InvalidOperationException(string.Concat("Expected state ", expectedState, ", but state is ", _state));
		}
	}

	public override void Commit()
	{
		AssertState(TransactionState.Open);
		_state = TransactionState.Completed;
		if (Committed != null)
		{
			Committed(this, EventArgs.Empty);
		}
	}

	public override void Abort()
	{
		AssertState(TransactionState.Open);
		_state = TransactionState.Failed;
		InternalRollback();
		if (RolledBack != null)
		{
			RolledBack(this, EventArgs.Empty);
		}
	}

	public void Undo()
	{
		AssertState(TransactionState.Completed);
		_state = TransactionState.Undone;
		InternalRollback();
	}

	private void InternalRollback()
	{
		try
		{
			for (int num = items.Count - 1; num >= 0; num--)
			{
				items[num].Undo();
			}
		}
		catch
		{
			_state = TransactionState.Failed;
			throw;
		}
	}

	public void Redo()
	{
		AssertState(TransactionState.Undone);
		try
		{
			for (int i = 0; i < items.Count; i++)
			{
				items[i].Do();
			}
			_state = TransactionState.Completed;
		}
		catch
		{
			_state = TransactionState.Failed;
			try
			{
				InternalRollback();
			}
			catch (Exception)
			{
			}
			throw;
		}
	}

	void ITransactionItem.Do()
	{
		if (_state != TransactionState.Completed)
		{
			Redo();
		}
	}

	protected override void Dispose()
	{
		if (_state == TransactionState.Open)
		{
			try
			{
				Abort();
			}
			catch (Exception)
			{
			}
		}
	}

	bool ITransactionItem.MergeWith(ITransactionItem other)
	{
		return false;
	}
}
