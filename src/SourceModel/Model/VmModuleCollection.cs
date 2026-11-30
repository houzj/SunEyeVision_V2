using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;

namespace SunEyeVision.SourceModel.Model;

public class VmModuleCollection<T> : ObservableCollection<T>
{
	public T this[string key]
	{
		get
		{
			T val = this.FirstOrDefault((T p) => (p as VmModule)?.ID.ToString() == key);
			if (val == null)
			{
				val = this.FirstOrDefault((T p) => (p as VmModule)?.Name == key);
			}
			return val;
		}
	}

	public VmModuleCollection()
	{
	}

	public VmModuleCollection(List<T> list)
		: base(list)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			VmModule vmModule;
			VmProcedure root;
			if ((vmModule = this.OfType<VmModule>().First()) != null && (root = vmModule.Root) != null)
			{
				root.canModuleSelfExecute = false;
			}
			if (!e.NewItems.OfType<VmModule>().Any((VmModule p) => this.OfType<VmModule>().Count((VmModule pt) => pt == p) > 1))
			{
			}
		}
	}
}
