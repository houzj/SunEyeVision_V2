using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace SunEyeVision.Core;

public class SevCommentCollection<T> : ObservableCollection<T>
{
	public SevCommentCollection()
	{
	}

	public SevCommentCollection(List<T> list)
		: base(list)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		switch (e.Action)
		{
		}
	}
}
