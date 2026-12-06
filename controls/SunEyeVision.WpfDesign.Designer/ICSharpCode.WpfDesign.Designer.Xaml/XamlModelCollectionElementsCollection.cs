using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using ICSharpCode.WpfDesign.Designer.Services;
using ICSharpCode.WpfDesign.Interfaces;
using ICSharpCode.WpfDesign.XamlDom;

namespace ICSharpCode.WpfDesign.Designer.Xaml;

internal sealed class XamlModelCollectionElementsCollection : IObservableList<DesignItem>, IList<DesignItem>, ICollection<DesignItem>, IEnumerable<DesignItem>, IEnumerable, INotifyCollectionChanged
{
	private sealed class InsertAction : ITransactionItem, IUndoAction
	{
		private readonly XamlModelCollectionElementsCollection collection;

		private readonly int index;

		private readonly XamlDesignItem item;

		public ICollection<DesignItem> AffectedElements => new DesignItem[1] { item };

		public string Title => "Insert into collection";

		public InsertAction(XamlModelCollectionElementsCollection collection, int index, XamlDesignItem item)
		{
			this.collection = collection;
			this.index = index;
			this.item = item;
		}

		public void Do()
		{
			collection.InsertInternal(index, item);
			collection.modelProperty.XamlDesignItem.NotifyPropertyChanged(collection.modelProperty);
		}

		public void Undo()
		{
			collection.RemoveInternal(index, item);
			collection.modelProperty.XamlDesignItem.NotifyPropertyChanged(collection.modelProperty);
		}

		public bool MergeWith(ITransactionItem other)
		{
			return false;
		}
	}

	private sealed class RemoveAtAction : ITransactionItem, IUndoAction
	{
		private readonly XamlModelCollectionElementsCollection collection;

		private readonly int index;

		private readonly XamlDesignItem item;

		public ICollection<DesignItem> AffectedElements => new DesignItem[1] { collection.modelProperty.DesignItem };

		public string Title => "Remove from collection";

		public RemoveAtAction(XamlModelCollectionElementsCollection collection, int index, XamlDesignItem item)
		{
			this.collection = collection;
			this.index = index;
			this.item = item;
		}

		public void Do()
		{
			collection.RemoveInternal(index, item);
			collection.modelProperty.XamlDesignItem.NotifyPropertyChanged(collection.modelProperty);
		}

		public void Undo()
		{
			collection.InsertInternal(index, item);
			collection.modelProperty.XamlDesignItem.NotifyPropertyChanged(collection.modelProperty);
		}

		public bool MergeWith(ITransactionItem other)
		{
			return false;
		}
	}

	private sealed class ResetAction : ITransactionItem, IUndoAction
	{
		private readonly XamlModelCollectionElementsCollection collection;

		private readonly XamlDesignItem[] items;

		public ICollection<DesignItem> AffectedElements => new DesignItem[1] { collection.modelProperty.DesignItem };

		public string Title => "Reset collection";

		public ResetAction(XamlModelCollectionElementsCollection collection)
		{
			this.collection = collection;
			items = new XamlDesignItem[collection.Count];
			for (int i = 0; i < collection.Count; i++)
			{
				items[i] = (XamlDesignItem)collection[i];
			}
		}

		public void Do()
		{
			for (int num = items.Length - 1; num >= 0; num--)
			{
				collection.RemoveInternal(num, items[num]);
			}
			collection.modelProperty.XamlDesignItem.NotifyPropertyChanged(collection.modelProperty);
		}

		public void Undo()
		{
			for (int i = 0; i < items.Length; i++)
			{
				collection.InsertInternal(i, items[i]);
			}
			collection.modelProperty.XamlDesignItem.NotifyPropertyChanged(collection.modelProperty);
		}

		public bool MergeWith(ITransactionItem other)
		{
			return false;
		}
	}

	private readonly XamlModelProperty modelProperty;

	private readonly XamlProperty property;

	private readonly XamlDesignContext context;

	public int Count => property.CollectionElements.Count;

	public bool IsReadOnly => false;

	public DesignItem this[int index]
	{
		get
		{
			return GetItem(property.CollectionElements[index]);
		}
		set
		{
			RemoveAt(index);
			Insert(index, value);
		}
	}

	public event NotifyCollectionChangedEventHandler CollectionChanged;

	public XamlModelCollectionElementsCollection(XamlModelProperty modelProperty, XamlProperty property)
	{
		this.modelProperty = modelProperty;
		this.property = property;
		context = (XamlDesignContext)modelProperty.DesignItem.Context;
	}

	public void Add(DesignItem item)
	{
		Insert(Count, item);
	}

	public void Clear()
	{
		while (Count > 0)
		{
			RemoveAt(Count - 1);
		}
		if (CollectionChanged != null)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}
	}

	public bool Contains(DesignItem item)
	{
		XamlDesignItem xamlDesignItem = CheckItemNoException(item);
		if (xamlDesignItem != null)
		{
			return property.CollectionElements.Contains(xamlDesignItem.XamlObject);
		}
		return false;
	}

	public int IndexOf(DesignItem item)
	{
		XamlDesignItem xamlDesignItem = CheckItemNoException(item);
		if (xamlDesignItem != null)
		{
			return property.CollectionElements.IndexOf(xamlDesignItem.XamlObject);
		}
		return -1;
	}

	public void CopyTo(DesignItem[] array, int arrayIndex)
	{
		for (int i = 0; i < Count; i++)
		{
			array[arrayIndex + i] = this[i];
		}
	}

	public bool Remove(DesignItem item)
	{
		int num = IndexOf(item);
		if (num < 0)
		{
			return false;
		}
		RemoveAt(num);
		return true;
	}

	public IEnumerator<DesignItem> GetEnumerator()
	{
		foreach (XamlPropertyValue val in property.CollectionElements)
		{
			DesignItem item = GetItem(val);
			if (item != null)
			{
				yield return item;
			}
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private DesignItem GetItem(XamlPropertyValue val)
	{
		if (val is XamlObject)
		{
			return context._componentService.GetDesignItem(((XamlObject)val).Instance);
		}
		return null;
	}

	private XamlDesignItem CheckItem(DesignItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.Context != modelProperty.DesignItem.Context)
		{
			throw new ArgumentException("The item must belong to the same context as this collection", "item");
		}
		return item as XamlDesignItem;
	}

	private XamlDesignItem CheckItemNoException(DesignItem item)
	{
		return item as XamlDesignItem;
	}

	public void Insert(int index, DesignItem item)
	{
		Execute(new InsertAction(this, index, CheckItem(item)));
	}

	public void RemoveAt(int index)
	{
		Execute(new RemoveAtAction(this, index, (XamlDesignItem)this[index]));
	}

	internal ITransactionItem CreateResetTransaction()
	{
		return new ResetAction(this);
	}

	private void Execute(ITransactionItem item)
	{
		UndoService service = context.Services.GetService<UndoService>();
		if (service != null)
		{
			service.Execute(item);
		}
		else
		{
			item.Do();
		}
	}

	private void RemoveInternal(int index, XamlDesignItem item)
	{
		RemoveFromNamescopeRecursive(item);
		property.CollectionElements.RemoveAt(index);
		if (CollectionChanged != null)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, index));
		}
	}

	private void InsertInternal(int index, XamlDesignItem item)
	{
		property.CollectionElements.Insert(index, item.XamlObject);
		if (CollectionChanged != null)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index));
		}
		AddToNamescopeRecursive(item);
	}

	private static void RemoveFromNamescopeRecursive(XamlDesignItem designItem)
	{
		NameScopeHelper.NameChanged(designItem.XamlObject, designItem.Name, null);
		foreach (DesignItemProperty property in designItem.Properties)
		{
			if (property.Value != null)
			{
				RemoveFromNamescopeRecursive((XamlDesignItem)property.Value);
			}
			else
			{
				if (!property.IsCollection || property.CollectionElements == null)
				{
					continue;
				}
				foreach (DesignItem collectionElement in property.CollectionElements)
				{
					RemoveFromNamescopeRecursive((XamlDesignItem)collectionElement);
				}
			}
		}
	}

	private static void AddToNamescopeRecursive(XamlDesignItem designItem)
	{
		NameScopeHelper.NameChanged(designItem.XamlObject, null, designItem.Name);
		foreach (DesignItemProperty property in designItem.Properties)
		{
			if (property.Value != null)
			{
				AddToNamescopeRecursive((XamlDesignItem)property.Value);
			}
			else
			{
				if (!property.IsCollection || property.CollectionElements == null)
				{
					continue;
				}
				foreach (DesignItem collectionElement in property.CollectionElements)
				{
					AddToNamescopeRecursive((XamlDesignItem)collectionElement);
				}
			}
		}
	}
}
