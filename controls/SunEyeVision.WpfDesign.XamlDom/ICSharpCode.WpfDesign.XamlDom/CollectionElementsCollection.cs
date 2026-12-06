using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace ICSharpCode.WpfDesign.XamlDom;

/// <summary>
/// The collection used by XamlProperty.CollectionElements
/// </summary>
internal sealed class CollectionElementsCollection : Collection<XamlPropertyValue>, INotifyCollectionChanged
{
	private XamlProperty property;

	private bool isClearing = false;

	public event NotifyCollectionChangedEventHandler CollectionChanged;

	internal CollectionElementsCollection(XamlProperty property)
	{
		this.property = property;
	}

	/// <summary>
	/// Used by parser to construct the collection without changing the XmlDocument.
	/// </summary>
	internal void AddInternal(XamlPropertyValue value)
	{
		base.InsertItem(Count, value);
	}

	protected override void ClearItems()
	{
		isClearing = true;
		try
		{
			while (Count > 0)
			{
				RemoveAt(Count - 1);
			}
		}
		finally
		{
			isClearing = false;
		}
		if (CollectionChanged != null)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}
	}

	protected override void RemoveItem(int index)
	{
		XamlPropertyInfo propertyInfo = property.propertyInfo;
		object value = propertyInfo.GetValue(property.ParentObject.Instance);
		if (!CollectionSupport.RemoveItemAt(propertyInfo.ReturnType, value, index))
		{
			XamlPropertyValue xamlPropertyValue = base[index];
			CollectionSupport.RemoveItem(propertyInfo.ReturnType, value, xamlPropertyValue.GetValueFor(propertyInfo), xamlPropertyValue);
		}
		XamlPropertyValue xamlPropertyValue2 = base[index];
		xamlPropertyValue2.RemoveNodeFromParent();
		xamlPropertyValue2.ParentProperty = null;
		base.RemoveItem(index);
		if (CollectionChanged != null && !isClearing)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, xamlPropertyValue2, index));
		}
	}

	protected override void InsertItem(int index, XamlPropertyValue item)
	{
		XamlPropertyInfo propertyInfo = property.propertyInfo;
		object value = propertyInfo.GetValue(property.ParentObject.Instance);
		if (!CollectionSupport.TryInsert(propertyInfo.ReturnType, value, item, index))
		{
			CollectionSupport.AddToCollection(propertyInfo.ReturnType, value, item);
		}
		item.ParentProperty = property;
		property.InsertNodeInCollection(item.GetNodeForCollection(), index);
		base.InsertItem(index, item);
		if (CollectionChanged != null)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index));
		}
	}

	protected override void SetItem(int index, XamlPropertyValue item)
	{
		XamlPropertyValue oldItem = base[index];
		RemoveItem(index);
		InsertItem(index, item);
		if (CollectionChanged != null)
		{
			CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, item, oldItem, index));
		}
	}
}
