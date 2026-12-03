using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using SunEyeVision.SourceCommon.Interface;

namespace SunEyeVision.SourceCommon.UIHelper;

public class ObjectCollection : ObservableCollection<object>
{
	public object Parent { get; set; }

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (IObjectCollection item in e.NewItems.OfType<IObjectCollection>())
			{
				item.OnAddCollection(this);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (IObjectCollection item2 in e.OldItems.OfType<IObjectCollection>())
			{
				item2.OnRemoveCollection();
			}
			break;
		}
		default:
			throw new Exception("未实现");
		}
	}
}
