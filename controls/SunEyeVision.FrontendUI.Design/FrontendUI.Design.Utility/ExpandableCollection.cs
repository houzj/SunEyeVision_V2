using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using SunEyeVision.Frontend.Controls;

namespace SunEyeVision.FrontendUI.Design.Utility;

[Serializable]
[RefreshProperties(RefreshProperties.All)]
public class ExpandableCollection<T> : Collection<T>, INotifyCollectionChanged, ICustomTypeDescriptor, IDisposable, INotifyPropertyChanged, INotifyPropertyChanging where T : INotifyPropertyChanged, INotifyPropertyChanging
{
	[Serializable]
	private class SimpleMonitor : IDisposable
	{
		private int _busyCount;

		public bool Busy => _busyCount > 0;

		public void Enter()
		{
			_busyCount++;
		}

		public void Dispose()
		{
			_busyCount--;
		}
	}

	private const string CountString = "Count";

	private const string IndexerName = "Item[]";

	private readonly SimpleMonitor _monitor = new SimpleMonitor();

	private bool _dispose;

	[field: NonSerialized]
	public event NotifyCollectionChangedEventHandler CollectionChanged;

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	[field: NonSerialized]
	public event PropertyChangingEventHandler PropertyChanging;

	~ExpandableCollection()
	{
		Dispose(dispose: false);
	}

	private void Dispose(bool dispose)
	{
		if (_dispose)
		{
			return;
		}
		if (_monitor != null)
		{
			_monitor.Dispose();
		}
		for (int i = 0; i < Items.Count; i++)
		{
			if (Items[i] is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		this.RemoveEvents();
		_dispose = true;
	}

	public void Dispose()
	{
		Dispose(dispose: true);
		GC.SuppressFinalize(this);
	}

	protected override void ClearItems()
	{
		CheckReentrancy();
		base.ClearItems();
		OnCollectionReset();
	}

	protected override void RemoveItem(int index)
	{
		CheckReentrancy();
		OnPropertyChanging(new PropertyChangingEventArgs("Count"));
		OnPropertyChanging(new PropertyChangingEventArgs("Item[]"));
		T val = base[index];
		base.RemoveItem(index);
		OnPropertyChanged("Count");
		OnPropertyChanged("Item[]");
		OnCollectionChanged(NotifyCollectionChangedAction.Remove, val, index);
		val.RemoveEvents();
		if (val is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}

	protected override void InsertItem(int index, T item)
	{
		CheckReentrancy();
		OnPropertyChanging(new PropertyChangingEventArgs("Count"));
		OnPropertyChanging(new PropertyChangingEventArgs("Item[]"));
		base.InsertItem(index, item);
		OnPropertyChanged("Count");
		OnPropertyChanged("Item[]");
		OnCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
		INotifyPropertyChanged notifyPropertyChanged = item;
		INotifyPropertyChanging notifyPropertyChanging = item;
		notifyPropertyChanged.PropertyChanged -= OnPropertyChanged;
		notifyPropertyChanging.PropertyChanging -= OnPropertyChanging;
		notifyPropertyChanged.PropertyChanged += OnPropertyChanged;
		notifyPropertyChanging.PropertyChanging += OnPropertyChanging;
	}

	protected override void SetItem(int index, T item)
	{
		CheckReentrancy();
		OnPropertyChanging(new PropertyChangingEventArgs("Item[]"));
		T val = base[index];
		base.SetItem(index, item);
		OnPropertyChanged("Item[]");
		OnCollectionChanged(NotifyCollectionChangedAction.Replace, val, item, index);
	}

	protected virtual void MoveItem(int oldIndex, int newIndex)
	{
		CheckReentrancy();
		T val = base[oldIndex];
		OnPropertyChanging(new PropertyChangingEventArgs("Item[]"));
		base.RemoveItem(oldIndex);
		base.InsertItem(newIndex, val);
		OnPropertyChanged("Item[]");
		OnCollectionChanged(NotifyCollectionChangedAction.Move, val, newIndex, oldIndex);
	}

	private void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
	}

	private void OnPropertyChanging(object sender, PropertyChangingEventArgs e)
	{
		OnPropertyChanging(new PropertyChangingEventArgs("Item[]"));
	}

	protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "Count") && PropertyChanged != null)
		{
			PropertyChanged(this, e);
		}
	}

	protected virtual void OnPropertyChanging(PropertyChangingEventArgs e)
	{
		if (!(e.PropertyName == "Count") && PropertyChanging != null)
		{
			PropertyChanging(this, e);
		}
	}

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		if (CollectionChanged == null)
		{
			return;
		}
		using (BlockReentrancy())
		{
			if (CollectionChanged != null)
			{
				CollectionChanged(this, e);
			}
		}
	}

	protected IDisposable BlockReentrancy()
	{
		_monitor.Enter();
		return _monitor;
	}

	protected void CheckReentrancy()
	{
		if (_monitor.Busy && CollectionChanged != null && CollectionChanged.GetInvocationList().Length > 1)
		{
			throw new InvalidOperationException();
		}
	}

	private void OnPropertyChanged(string propertyName)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
	}

	private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index)
	{
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index));
	}

	private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index, int oldIndex)
	{
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index, oldIndex));
	}

	private void OnCollectionChanged(NotifyCollectionChangedAction action, object oldItem, object newItem, int index)
	{
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, newItem, oldItem, index));
	}

	private void OnCollectionReset()
	{
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	public string GetClassName()
	{
		return TypeDescriptor.GetClassName(this, noCustomTypeDesc: true);
	}

	public AttributeCollection GetAttributes()
	{
		return TypeDescriptor.GetAttributes(this, noCustomTypeDesc: true);
	}

	public string GetComponentName()
	{
		return TypeDescriptor.GetComponentName(this, noCustomTypeDesc: true);
	}

	public TypeConverter GetConverter()
	{
		return TypeDescriptor.GetConverter(this, noCustomTypeDesc: true);
	}

	public EventDescriptor GetDefaultEvent()
	{
		return TypeDescriptor.GetDefaultEvent(this, noCustomTypeDesc: true);
	}

	public PropertyDescriptor GetDefaultProperty()
	{
		return TypeDescriptor.GetDefaultProperty(this, noCustomTypeDesc: true);
	}

	public object GetEditor(Type editorBaseType)
	{
		return TypeDescriptor.GetEditor(this, editorBaseType, noCustomTypeDesc: true);
	}

	public EventDescriptorCollection GetEvents(Attribute[] attributes)
	{
		return TypeDescriptor.GetEvents(this, attributes, noCustomTypeDesc: true);
	}

	public EventDescriptorCollection GetEvents()
	{
		return TypeDescriptor.GetEvents(this, noCustomTypeDesc: true);
	}

	public object GetPropertyOwner(PropertyDescriptor pd)
	{
		return this;
	}

	public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
	{
		return GetProperties();
	}

	public PropertyDescriptorCollection GetProperties()
	{
		PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(null);
		for (int i = 0; i < Count; i++)
		{
			ExpandableCollectionPropertyDescriptor<T> value = new ExpandableCollectionPropertyDescriptor<T>(this, i);
			propertyDescriptorCollection.Add(value);
		}
		return propertyDescriptorCollection;
	}
}
