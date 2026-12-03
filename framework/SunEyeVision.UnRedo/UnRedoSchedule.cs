using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using System.Windows.Media;
using SunEyeVision.Controls.Interface;
using SunEyeVision.Utility;

namespace SunEyeVision.UnRedo;

/// <summary>
/// 撤销/重做调度与栈实现。
///
/// 来源：原厂 myLibs\VM.UnRedo.dll（35KB，仓内此前无源码树，按二进制反编译接入）。
/// 原程序集 VM.UnRedo，命名空间 VM.UnRedo → SunEyeVision.UnRedo；
/// 依赖改名：VMControls.Interface→SunEyeVision.Controls.Interface、VM.Utility→SunEyeVision.Utility。
/// 移植范围：PoolStack / SafeObservableCollection / LeftMarginMultiplierConverter /
/// TreeViewItemExtensions / UnRedoSchedule / RootUnRedoOperation / UnRedoParams / UnRedoService，
/// 方法体与原件一致（异常静默、栈上限 UnRedoStackCount 默认 15 等行为保持原样）。
/// 撤销记录视图（原 redesign/unredodispaly.xaml 编译为 BAML，无法直接导出）按原件
/// 代码后置引用的元素（ScrollViewer + 撤销/重做按钮 + 树）在 UnRedoView.cs 中重建。
/// </summary>

public class PoolStack<T> : IEnumerable<T>, IEnumerable, INotifyPropertyChanged
{
	private ObservableCollection<T> sl;

	private uint length = 15u;

	public int Count => sl.Count;

	public ObservableCollection<T> EnumEntrysA
	{
		get
		{
			return sl;
		}
		set
		{
			if (sl != value)
			{
				sl = value;
				OnPropertyChanged("EnumEntrysA");
			}
		}
	}

	public string DisplayNameA { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public PoolStack()
	{
		sl = new ObservableCollection<T>();
	}

	public void Clear()
	{
		sl.Clear();
	}

	public void Push(T item)
	{
		sl.Insert(0, item);
		if (Count > length)
		{
			sl.RemoveAt(Count - 1);
		}
		OnPropertyChanged("EnumEntrysA");
	}

	public List<T> ToList()
	{
		return sl.ToList();
	}

	public bool TryPush(T item, out object removeItem)
	{
		sl.Insert(0, item);
		bool result = false;
		if (Count > length)
		{
			removeItem = sl[Count - 1];
			sl.RemoveAt(Count - 1);
			result = true;
		}
		else
		{
			removeItem = null;
		}
		OnPropertyChanged("EnumEntrysA");
		return result;
	}

	public T TryRemoveLast()
	{
		T result = sl[Count - 1];
		sl.RemoveAt(Count - 1);
		return result;
	}

	public T Pop()
	{
		if (Count == 0)
		{
			throw new IndexOutOfRangeException();
		}
		T result = sl[0];
		sl.RemoveAt(0);
		OnPropertyChanged("EnumEntrysA");
		return result;
	}

	public bool Contains(T item)
	{
		return sl.Contains(item);
	}

	public T Peek()
	{
		if (Count == 0)
		{
			throw new IndexOutOfRangeException();
		}
		return sl[0];
	}

	public void SetLenght(uint len)
	{
		length = len;
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return sl.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return sl.GetEnumerator();
	}
}
public class SafeObservableCollection<T> : ObservableCollection<T>
{
	private readonly ReaderWriterLockSlim lockSlim = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);

	public override event NotifyCollectionChangedEventHandler CollectionChanged;

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		NotifyCollectionChangedEventHandler notifyCollectionChangedEventHandler = CollectionChanged;
		if (notifyCollectionChangedEventHandler == null)
		{
			return;
		}
		Delegate[] invocationList = notifyCollectionChangedEventHandler.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			NotifyCollectionChangedEventHandler handler = (NotifyCollectionChangedEventHandler)invocationList[i];
			if (handler.Target is DispatcherObject { Dispatcher: { } dispatcher } && !dispatcher.CheckAccess())
			{
				dispatcher.BeginInvoke((Action)(() =>
				{
					handler(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
				}), DispatcherPriority.DataBind);
			}
			else
			{
				handler(this, e);
			}
		}
	}

	protected override void SetItem(int index, T item)
	{
		lockSlim.EnterWriteLock();
		try
		{
			base.SetItem(index, item);
		}
		finally
		{
			lockSlim.ExitWriteLock();
		}
	}

	protected override void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		lockSlim.EnterUpgradeableReadLock();
		try
		{
			lockSlim.EnterWriteLock();
			try
			{
				base.OnPropertyChanged(e);
			}
			finally
			{
				lockSlim.ExitWriteLock();
			}
		}
		finally
		{
			lockSlim.ExitUpgradeableReadLock();
		}
	}

	protected override void InsertItem(int index, T item)
	{
		lockSlim.EnterWriteLock();
		try
		{
			base.InsertItem(index, item);
		}
		finally
		{
			lockSlim.ExitWriteLock();
		}
	}

	protected override void RemoveItem(int index)
	{
		lockSlim.EnterWriteLock();
		try
		{
			base.RemoveItem(index);
		}
		finally
		{
			lockSlim.ExitWriteLock();
		}
	}

	protected override void MoveItem(int oldIndex, int newIndex)
	{
		lockSlim.EnterWriteLock();
		try
		{
			base.MoveItem(oldIndex, newIndex);
		}
		finally
		{
			lockSlim.ExitWriteLock();
		}
	}

	protected override void ClearItems()
	{
		lockSlim.EnterWriteLock();
		try
		{
			base.ClearItems();
		}
		finally
		{
			lockSlim.ExitWriteLock();
		}
	}

	public override bool Equals(object obj)
	{
		if (!lockSlim.IsWriteLockHeld)
		{
			lockSlim.EnterReadLock();
		}
		try
		{
			return base.Equals(obj);
		}
		finally
		{
			if (!lockSlim.IsWriteLockHeld)
			{
				lockSlim.ExitReadLock();
			}
		}
	}

	public override int GetHashCode()
	{
		if (!lockSlim.IsWriteLockHeld)
		{
			lockSlim.EnterReadLock();
		}
		try
		{
			return base.GetHashCode();
		}
		finally
		{
			if (!lockSlim.IsWriteLockHeld)
			{
				lockSlim.ExitReadLock();
			}
		}
	}
}
public class LeftMarginMultiplierConverter : IValueConverter
{
	public double Length { get; set; }

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (!(value is TreeViewItem item))
		{
			return new Thickness(0.0);
		}
		return new Thickness(Length * (double)item.GetDepth(), 0.0, 0.0, 0.0);
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
public static class TreeViewItemExtensions
{
	public static int GetDepth(this TreeViewItem item)
	{
		TreeViewItem parent;
		if ((parent = GetParent(item)) != null)
		{
			return parent.GetDepth() + 1;
		}
		return 0;
	}

	private static TreeViewItem GetParent(TreeViewItem item)
	{
		DependencyObject parent = VisualTreeHelper.GetParent(item);
		while (!(parent is TreeViewItem) && !(parent is TreeView))
		{
			parent = VisualTreeHelper.GetParent(parent);
		}
		return parent as TreeViewItem;
	}
}
public class UnRedoSchedule : IUnRedoSchedule, INotifyPropertyChanged
{
	private PoolStack<IUnRedoOperation> _undoStack;

	private PoolStack<IUnRedoOperation> _redoStack;

	private bool _lockAreaStatus = false;

	private int _nLaziLoading = 0;

	private bool isRunning;

	private int _unRedoing = 0;

	public bool IsOpenParam { get; set; } = false;

	public string MaskMessage { get; set; } = "";

	public bool isCopy { get; set; } = false;

	public bool IsRunning
	{
		get
		{
			return isRunning;
		}
		set
		{
			if (isRunning != value)
			{
				isRunning = value;
				OnPropertyChanged("IsRunning");
			}
		}
	}

	public bool CanUndo => _undoStack.Count > 0;

	public bool CanRedo => _redoStack.Count > 0;

	public bool LockAreaStatus
	{
		get
		{
			return _lockAreaStatus;
		}
		set
		{
			if (_lockAreaStatus != value)
			{
				_lockAreaStatus = value;
				OnPropertyChanged("LockAreaStatus");
			}
		}
	}

	public IList EnumEntrysA => _undoStack.Reverse().Union(_redoStack).ToList();

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public UnRedoSchedule()
	{
		ClearTemporaryFiles();
		_undoStack = new PoolStack<IUnRedoOperation>();
		_redoStack = new PoolStack<IUnRedoOperation>();
		string config = ConfigurationHelper.GetConfig("UnRedoStackCount");
		uint result = 15u;
		if (!uint.TryParse(config, out result))
		{
			result = 15u;
		}
		_undoStack.SetLenght(result);
		_redoStack.SetLenght(result);
	}

	public void SetForbidRecord(bool isForbid)
	{
		if (_undoStack.Count != 0)
		{
			IRootParam rootParam = _undoStack.Peek() as IRootParam;
			rootParam.ForbidBuild = isForbid;
		}
	}

	private void RedoStackClear(IDisposeTempFile compareObject)
	{
		if (_redoStack.Count != 0)
		{
			Enumerable.ToList(_redoStack).ForEach((IUnRedoOperation x) =>
			{
				DisposeFileForBuilder(x as IBuilder, compareObject);
				x.Dispose();
			});
			_redoStack.Clear();
		}
	}

	private void DisposeFileForBuilder(IBuilder builder, IDisposeTempFile compareObject)
	{
		builder.Actions.Where((IUnRedoActionOperation x) => x is IDisposeTempFile)?.ToList().ForEach((IUnRedoActionOperation x) =>
		{
			(x as IDisposeTempFile)?.DeleteFile(compareObject);
		});
	}

	private void RedoStackClear()
	{
		if (_redoStack.Count != 0)
		{
			Enumerable.ToList(_redoStack).ForEach((IUnRedoOperation x) =>
			{
				x.Dispose();
			});
			_redoStack.Clear();
		}
	}

	private void NotifyProperty()
	{
		OnPropertyChanged("CanUndo");
		OnPropertyChanged("CanRedo");
		OnPropertyChanged("EnumEntrysA");
	}

	public void Register(IUnRedoOperation unRedoOperation, string displayStr, Expression<Func<IBuilder, IUnRedoOperation, bool>> CanRegister = null)
	{
		if (_unRedoing <= 0 && _nLaziLoading <= 0 && (CanRegister == null || _undoStack.Count != 0) && (!unRedoOperation.IsPart || _undoStack.Count != 0) && (!unRedoOperation.IsPart || !(_undoStack.Peek() as IRootParam).ForbidBuild) && (CanRegister == null || CanRegister.Compile()(_undoStack.Peek() as IBuilder, unRedoOperation)))
		{
			if (unRedoOperation.IsPart)
			{
				BuildPart(unRedoOperation as IUnRedoActionOperation, displayStr);
			}
			else
			{
				BuildRoot(displayStr, unRedoOperation as IRootParam);
			}
			NotifyProperty();
		}
	}

	public void Undo(object dispatcher)
	{
		try
		{
			Interlocked.Increment(ref _unRedoing);
			if (_undoStack.Count != 0)
			{
				UpdateActionData();
				IUnRedoOperation unRedoOperation = _undoStack.Pop();
				_redoStack.Push(unRedoOperation);
				(unRedoOperation as IBuilder).BuildParams(dispatcher, () => RecoverStack(_redoStack, _undoStack));
				(unRedoOperation as IBuilder).BuildInStack(isUndoStack: false);
				unRedoOperation.Undo();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Interlocked.Decrement(ref _unRedoing);
			NotifyProperty();
		}
	}

	public void Redo(object dispatcher)
	{
		try
		{
			Interlocked.Increment(ref _unRedoing);
			if (_redoStack.Count != 0)
			{
				IUnRedoOperation unRedoOperation = _redoStack.Pop();
				_undoStack.Push(unRedoOperation);
				(unRedoOperation as IBuilder).BuildParams(dispatcher, () => RecoverStack(_undoStack, _redoStack));
				(unRedoOperation as IBuilder).BuildInStack(isUndoStack: true);
				unRedoOperation.Redo();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			Interlocked.Decrement(ref _unRedoing);
			NotifyProperty();
		}
	}

	public void UpdateUnRedoStep(double size)
	{
		uint num = uint.Parse(size.ToString());
		bool flag = ((_undoStack.Count + _redoStack.Count > num) ? true : false);
		_undoStack.SetLenght(num);
		_redoStack.SetLenght(num);
		if (flag)
		{
			RedoStackClear();
			while (_undoStack.Count > num)
			{
				IDisposable disposable = _undoStack.TryRemoveLast();
				disposable.Dispose();
			}
			NotifyProperty();
		}
	}

	private void RecoverStack(PoolStack<IUnRedoOperation> source, PoolStack<IUnRedoOperation> target)
	{
		IUnRedoOperation item = source.Pop();
		target.Push(item);
	}

	public void SetIsLaziLoading(bool isLaziLoading)
	{
		_nLaziLoading = (isLaziLoading ? Interlocked.Increment(ref _nLaziLoading) : Interlocked.Decrement(ref _nLaziLoading));
	}

	public void SetRunningStatus(bool isRunning)
	{
		IsRunning = isRunning;
	}

	public void SetLockStatus(bool isLock)
	{
		LockAreaStatus = isLock;
	}

	public void ModifyDisplayInfo(string displayStr)
	{
		if (_unRedoing <= 0 && _nLaziLoading <= 0 && _undoStack.Count != 0)
		{
			IUnRedoOperation unRedoOperation = _undoStack.Peek();
			if (unRedoOperation != null && unRedoOperation is DisplayNotify displayNotify)
			{
				displayNotify.DisplayNameA += $": {displayStr}";
			}
		}
	}

	public void RemoveEmptyOperation()
	{
		if (_undoStack.Count != 0)
		{
			IUnRedoOperation unRedoOperation = _undoStack.Peek();
			if ((unRedoOperation as IBuilder).Actions.Count == 0)
			{
				_undoStack.Pop();
				NotifyProperty();
			}
		}
	}

	private void ClearTemporaryFiles()
	{
		string path = $"{AppDomain.CurrentDomain.BaseDirectory}\\TempFiles";
		if (Directory.Exists(path))
		{
			Directory.Delete(path, recursive: true);
		}
	}

	public bool IsNeedExport()
	{
		if (_unRedoing > 0 || _nLaziLoading > 0)
		{
			return false;
		}
		if (_undoStack.Count == 0)
		{
			return false;
		}
		if (_undoStack.Count != 0 && (_undoStack.Peek() as IRootParam).ForbidBuild)
		{
			return false;
		}
		return true;
	}

	public bool IsNeedCache()
	{
		if (_unRedoing > 0 || _nLaziLoading > 0)
		{
			return false;
		}
		if (_undoStack.Count == 0)
		{
			return false;
		}
		return true;
	}

	public bool ValiteType(string typeName)
	{
		if (_unRedoing > 0)
		{
			return false;
		}
		if (_nLaziLoading > 0)
		{
			return false;
		}
		if (_undoStack.Count == 0)
		{
			return false;
		}
		IRootParam rootParam = _undoStack.Peek() as IRootParam;
		if (rootParam.RootOperType != typeName)
		{
			return false;
		}
		return true;
	}

	public void DeleteLastOperation()
	{
		if (_unRedoing <= 0 && _nLaziLoading <= 0 && _undoStack.Count != 0)
		{
			IUnRedoOperation unRedoOperation = _undoStack.Pop();
			unRedoOperation.Dispose();
			NotifyProperty();
		}
	}

	private void BuildRoot(string displayName, IRootParam param)
	{
		IBuilder builder = new RootUnRedoOperation();
		builder.Actions = new SafeObservableCollection<IUnRedoActionOperation>();
		builder.BuildDispalyName(displayName);
		builder.BuildInStack(isUndoStack: true);
		builder.BuildOperType(param);
		if (_undoStack.TryPush(builder as IUnRedoOperation, out var removeItem))
		{
			(removeItem as IDisposable).Dispose();
		}
	}

	private void BuildPart(IUnRedoActionOperation unRedoOperation, string displayStr)
	{
		if (_undoStack.Count != 0)
		{
			if (unRedoOperation is IDisposeTempFile compareObject)
			{
				RedoStackClear(compareObject);
			}
			else
			{
				RedoStackClear();
			}
			IBuilder builder = (unRedoOperation.ParentNode = _undoStack.Peek() as IBuilder);
			(unRedoOperation as DisplayNotify).DisplayNameA = displayStr;
			(unRedoOperation as DisplayNotify).IsUndoStack = true;
			builder.BuildPart(unRedoOperation);
		}
	}

	private void UpdateActionData()
	{
		IBuilder builder = _undoStack.Peek() as IBuilder;
		builder.Actions?.Where((IUnRedoActionOperation x) => !x.IsDataComplete).ToList().ForEach((IUnRedoActionOperation x) =>
		{
			x.IsDataComplete = true;
			x.Update();
		});
	}

	public bool GetIsInUnRedo()
	{
		return _unRedoing > 0;
	}
}
internal class RootUnRedoOperation : DisplayNotify, IUnRedoOperation, IDisposable, IBuilder, IRootParam
{
	public bool IsPart { get; set; }

	public ObservableCollection<IUnRedoActionOperation> Actions { get; set; }

	public ObservableCollection<IUnRedoActionOperation> EnumEntrysA
	{
		get
		{
			return Actions;
		}
		set
		{
			if (Actions != value)
			{
				Actions = value;
				OnPropertyChanged("EnumEntrysA");
			}
		}
	}

	public bool ForbidBuild { get; set; }

	public string RootOperType { get; set; }

	public void Redo()
	{
		if (RootOperType == "CopyModule")
		{
			Actions.Where((IUnRedoActionOperation x) => x.ExecutePriority != ExecutePriority.Lower).ToList().ForEach((IUnRedoActionOperation x) =>
			{
				x.Redo();
			});
			Actions.Where((IUnRedoActionOperation x) => x.ExecutePriority == ExecutePriority.Lower).ToList().ForEach((IUnRedoActionOperation x) =>
			{
				x.Redo();
			});
		}
		else
		{
			Actions.Where((IUnRedoActionOperation x) => x.ExecutePriority == ExecutePriority.Heigher).ToList().ForEach((IUnRedoActionOperation x) =>
			{
				x.Redo();
			});
			Actions.Where((IUnRedoActionOperation x) => x.ExecutePriority != ExecutePriority.Heigher).ToList().ForEach((IUnRedoActionOperation x) =>
			{
				x.Redo();
			});
		}
	}

	public void Undo()
	{
		if (RootOperType == "CopyModule")
		{
			Actions.Reverse().ToList().ForEach((IUnRedoActionOperation x) =>
			{
				x.Undo();
			});
			return;
		}
		Actions.Where((IUnRedoActionOperation x) => x.ExecutePriority == ExecutePriority.Heigher).Reverse().ToList()
			.ForEach((IUnRedoActionOperation x) =>
			{
				x.Undo();
			});
		Actions.Where((IUnRedoActionOperation x) => x.ExecutePriority != ExecutePriority.Heigher).Reverse().ToList()
			.ForEach((IUnRedoActionOperation x) =>
			{
				x.Undo();
			});
	}

	public void BuildPart(IUnRedoActionOperation unRedoOperation)
	{
		Actions.Add(unRedoOperation);
	}

	public void BuildParams(object dispatcher, Expression<Action> recover)
	{
		Actions.ToList().ForEach((IUnRedoActionOperation x) =>
		{
			x.Params = new UnRedoParams
			{
				Dispatcher = dispatcher,
				RecoverCallBack = recover
			};
		});
	}

	public void BuildDispalyName(string displayName)
	{
		DisplayNameA = displayName;
	}

	public void BuildInStack(bool isUndoStack)
	{
		IsUndoStack = isUndoStack;
		EnumEntrysA.ToList().ForEach((IUnRedoActionOperation x) =>
		{
			(x as DisplayNotify).IsUndoStack = isUndoStack;
		});
	}

	public void BuildOperType(IRootParam param)
	{
		RootOperType = param.RootOperType;
		ForbidBuild = param.ForbidBuild;
	}

	public void Dispose()
	{
		Actions.ToList().ForEach((IUnRedoActionOperation x) =>
		{
			x.Dispose();
		});
		Actions = null;
	}
}
public class UnRedoParams : IUnRedoParams
{
	public object Dispatcher { get; set; }

	public Expression<Action> RecoverCallBack { get; set; }
}
public class UnRedoService : IUnRedoService
{
	private IUnRedoSchedule _unRedoSchedule;

	public UnRedoService()
	{
		_unRedoSchedule = new UnRedoSchedule();
	}

	public void Redo(object dispatcher)
	{
		_unRedoSchedule.Redo(dispatcher);
	}

	public void Register(IUnRedoOperation unRedoOperation, string displayName, Expression<Func<IBuilder, IUnRedoOperation, bool>> CanRegister = null)
	{
		_unRedoSchedule.Register(unRedoOperation, displayName, CanRegister);
	}

	public void SetIsLaziLoading(bool isLaziLoading)
	{
		_unRedoSchedule.SetIsLaziLoading(isLaziLoading);
	}

	public void SetOpenParamValue(bool isOpen)
	{
		_unRedoSchedule.IsOpenParam = isOpen;
	}

	public void SetRunningStatus(bool isRunning)
	{
		_unRedoSchedule.SetRunningStatus(isRunning);
	}

	public void SetLockStatus(bool isLock)
	{
		_unRedoSchedule.SetLockStatus(isLock);
	}

	public void Undo(object dispatcher)
	{
		_unRedoSchedule.Undo(dispatcher);
	}

	public bool IsNeedExport()
	{
		return _unRedoSchedule.IsNeedExport();
	}

	public bool ValiteType(string typeName)
	{
		return _unRedoSchedule.ValiteType(typeName);
	}

	public void ModifyDisplayInfo(string displayStr)
	{
		_unRedoSchedule.ModifyDisplayInfo(displayStr);
	}

	public void RemoveEmptyOperation()
	{
		_unRedoSchedule.RemoveEmptyOperation();
	}

	public void DeleteLastOperation()
	{
		_unRedoSchedule.DeleteLastOperation();
	}

	public IUnRedoSchedule GetScheduleInstance()
	{
		return _unRedoSchedule;
	}

	public UserControl GetUnRedoView()
	{
		return new UnRedoView(_unRedoSchedule);
	}

	public void UpdateUnRedoStep(double size)
	{
		_unRedoSchedule.UpdateUnRedoStep(size);
	}

	public string GetExportMessage(string message = null)
	{
		if (message != null)
		{
			_unRedoSchedule.MaskMessage = message;
		}
		return _unRedoSchedule.MaskMessage;
	}

	public bool SetCopyStatus(string isCopy = null)
	{
		if (isCopy != null)
		{
			_unRedoSchedule.isCopy = bool.Parse(isCopy);
		}
		return _unRedoSchedule.isCopy;
	}

	public void SetForbidRecord(bool isForbid)
	{
		_unRedoSchedule.SetForbidRecord(isForbid);
	}

	public bool IsInUnRedo()
	{
		return _unRedoSchedule.GetIsInUnRedo();
	}

	public bool IsNeedCache()
	{
		return _unRedoSchedule.IsNeedCache();
	}
}
