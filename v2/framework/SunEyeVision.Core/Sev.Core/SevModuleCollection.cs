using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;

namespace SunEyeVision.Core;

public class SevModuleCollection<T> : ObservableCollection<T>
{
	public T this[string key]
	{
		get
		{
			T val = this.FirstOrDefault((T p) => (p as SevModule)?.ID.ToString() == key);
			if (val == null)
			{
				val = this.FirstOrDefault((T p) => (p as SevModule)?.Name == key);
			}
			return val;
		}
	}

	public SevModuleCollection()
	{
	}

	public SevModuleCollection(List<T> list)
		: base(list)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			SevModule sevModule;
			SevProcedure root;
			if ((sevModule = this.OfType<SevModule>().First()) != null && (root = sevModule.Root) != null)
			{
				root.canModuleSelfExecute = false;
			}
			if (!e.NewItems.OfType<SevModule>().Any((SevModule p) => this.OfType<SevModule>().Count((SevModule pt) => pt == p) > 1))
			{
			}
		}
	}
}
