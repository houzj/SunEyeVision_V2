using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.SourceCommon.Localization;

namespace SunEyeVision.SourceModel.Model;

public class VmIOCollection : ObservableCollection<VmIO>
{
	internal Dictionary<int, VmIO> allIos = new Dictionary<int, VmIO>();

	internal Dictionary<int, VmIO> leafIOsWithoutTimeStamp = new Dictionary<int, VmIO>();

	internal Dictionary<int, VmIO> leafIOs = new Dictionary<int, VmIO>();

	public object Parent { get; internal set; }

	public bool IsReady => !this.Any((VmIO p) => !p.IsReady);

	public VmIO this[string name] => GetIO(name);

	public VmIOCollection()
	{
		Dictionary<int, VmIO>.ValueCollection values = leafIOsWithoutTimeStamp.Values;
	}

	public VmIOCollection(IEnumerable<VmIO> collection)
		: base(collection)
	{
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			foreach (VmIO item in e.NewItems.OfType<VmIO>())
			{
				item.OnAddCollection(this);
				if (item.IsLeafNode)
				{
					AddLeafIO(item);
				}
				AddAllIO(item);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			foreach (VmIO item2 in e.OldItems.OfType<VmIO>())
			{
				item2.OnRemoveCollection();
				RemoveLeafIO(item2);
				RemoveAllIO(item2);
			}
			break;
		}
		default:
			throw new Exception("未实现");
		}
	}

	public VmIO GetIO(string name)
	{
		if (name != null && name != "NULL")
		{
			VmIO value = null;
			if (allIos.TryGetValue(name.GetHashCode(), out value))
			{
				return value;
			}
			string text = string.Empty;
			if (allIos.Count > 0)
			{
				text = AppLocalizationService.UnDoTranslate(name);
				if (allIos.TryGetValue(text.GetHashCode(), out value))
				{
					return value;
				}
			}
			return CheckIosTrans(name, text);
		}
		return null;
	}

	private VmIO CheckIosTrans(string name, string str)
	{
		for (int i = 0; i <= Count - 1; i++)
		{
			if (base[i].Name == name || base[i].Name == str || AppLocalizationService.GetLang(base[i].Name) == name)
			{
				return base[i];
			}
			VmIO vmIO = base[i].Childs.CheckIosTrans(name, str);
			if (vmIO != null)
			{
				return vmIO;
			}
		}
		return null;
	}

	public void SetParent(object parent)
	{
		using IEnumerator<VmIO> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			VmIO current = enumerator.Current;
			current.Parent = parent;
			current.Childs.SetParent(current);
		}
	}

	public void SetRoot(VmModule root)
	{
		using IEnumerator<VmIO> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			VmIO current = enumerator.Current;
			current.Root = root;
			current.Childs.SetRoot(root);
		}
	}

	public void SetExecuteCount(uint executeTime)
	{
		foreach (VmIO value in allIos.Values)
		{
			value._ExecuteCount = executeTime;
		}
	}

	/// <summary>
	/// 获得叶子节点
	/// </summary>
	/// <param name="name">名称</param>
	/// <returns></returns>
	public VmIO GetLeafIO(string name)
	{
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (current.IsLeafNode)
				{
					if (current.Name == name)
					{
						return current;
					}
					continue;
				}
				VmIO leafIO = current.Childs.GetLeafIO(name);
				if (leafIO == null)
				{
					continue;
				}
				return leafIO;
			}
		}
		return null;
	}

	/// <summary>
	/// 获取非叶子节点IO
	/// </summary>
	/// <param name="ios"></param>
	/// <returns></returns>
	public List<VmIO> GetAllTrunkIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (!current.IsLeafNode)
				{
					ios.Add(current);
					current.Childs.GetAllTrunkIO(ios);
				}
			}
		}
		return ios;
	}

	/// <summary>
	/// 获取所有节点IO
	/// </summary>
	/// <param name="ios"></param>
	/// <returns></returns>
	public List<VmIO> GetAllIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				ios.Add(current);
				current.Childs.GetAllIO(ios);
			}
		}
		return ios;
	}

	public List<VmIO> GetAllLeafIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (current.IsLeafNode)
				{
					ios.Add(current);
				}
				else
				{
					current.Childs.GetAllLeafIO(ios);
				}
			}
		}
		return ios;
	}

	/// <summary>
	/// 获取所有组合IO
	/// </summary>
	/// <param name="ios"></param>
	/// <returns></returns>
	public List<VmIO> GetCombinationIO(List<VmIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<VmIO>();
		}
		using (IEnumerator<VmIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				VmIO current = enumerator.Current;
				if (!current.IsLeafNode)
				{
					ios.Add(current);
					current.Childs.GetCombinationIO(ios);
				}
			}
		}
		return ios;
	}

	internal void AddAllIO(VmIO allIO)
	{
		allIos.Add(allIO.Name.GetHashCode(), allIO);
		allIO.PropertyChanged += AllIO_PropertyChanged;
		if (Parent is VmIO vmIO)
		{
			vmIO.CollectionParent.AddAllIO(allIO);
		}
		else if (Parent is VmModule vmModule)
		{
			vmModule.AddAllIO(allIO);
		}
	}

	private void AllIO_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			KeyValuePair<int, VmIO> keyValuePair = allIos.First((KeyValuePair<int, VmIO> p) => p.Value == sender);
			int key = keyValuePair.Key;
			string name = keyValuePair.Value.Name;
			int hashCode = name.GetHashCode();
			allIos.Remove(key);
			allIos.Add(hashCode, keyValuePair.Value);
			if (leafIOsWithoutTimeStamp.TryGetValue(key, out var _))
			{
				leafIOsWithoutTimeStamp.Remove(key);
				leafIOsWithoutTimeStamp.Add(hashCode, keyValuePair.Value);
			}
			if (leafIOs.TryGetValue(key, out var _))
			{
				leafIOs.Remove(key);
				leafIOs.Add(hashCode, keyValuePair.Value);
			}
		}
	}

	internal void RemoveAllIO(VmIO allIO)
	{
		allIos.Remove(allIO.Name.GetHashCode());
		allIO.PropertyChanged -= AllIO_PropertyChanged;
		if (Parent is VmIO vmIO)
		{
			vmIO.CollectionParent.RemoveAllIO(allIO);
		}
		else if (Parent is VmModule vmModule)
		{
			vmModule.RemoveAllIO(allIO);
		}
	}

	internal void AddLeafIO(VmIO leafIO)
	{
		if (!leafIOs.ContainsKey(leafIO.Name.GetHashCode()))
		{
			leafIOs.Add(leafIO.Name.GetHashCode(), leafIO);
			if (!VmModule.fTimeStamp.Contains(leafIO.Name))
			{
				leafIOsWithoutTimeStamp.Add(leafIO.Name.GetHashCode(), leafIO);
			}
			if (Parent is VmIO vmIO)
			{
				vmIO.CollectionParent.AddLeafIO(leafIO);
				vmIO.CollectionParent.RemoveLeafIO(vmIO);
			}
			else if (Parent is VmModule vmModule)
			{
				vmModule.AddLeafIO(leafIO);
			}
		}
	}

	internal void RemoveLeafIO(VmIO leafIO)
	{
		leafIOs.Remove(leafIO.Name.GetHashCode());
		if (!VmModule.fTimeStamp.Contains(leafIO.Name))
		{
			leafIOsWithoutTimeStamp.Remove(leafIO.Name.GetHashCode());
		}
		if (Parent is VmIO vmIO)
		{
			vmIO.CollectionParent.RemoveLeafIO(leafIO);
			if (vmIO.IsLeafNode)
			{
				vmIO.CollectionParent.AddLeafIO(vmIO);
			}
		}
		else if (Parent is VmModule vmModule)
		{
			vmModule.RemoveLeafIO(leafIO);
		}
	}
}
