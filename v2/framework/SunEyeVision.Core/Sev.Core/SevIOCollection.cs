using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using SunEyeVision.Localization;

namespace SunEyeVision.Core;

public class SevIOCollection : ObservableCollection<SevIO>
{
	internal Dictionary<int, SevIO> allIos = new Dictionary<int, SevIO>();

	internal Dictionary<int, SevIO> leafIOsWithoutTimeStamp = new Dictionary<int, SevIO>();

	internal Dictionary<int, SevIO> leafIOs = new Dictionary<int, SevIO>();

	public object Parent { get; internal set; }

	public bool IsReady => !this.Any((SevIO p) => !p.IsReady);

	public SevIO this[string name] => GetIO(name);

	public SevIOCollection()
	{
		Dictionary<int, SevIO>.ValueCollection values = leafIOsWithoutTimeStamp.Values;
	}

	public SevIOCollection(IEnumerable<SevIO> collection)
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
			foreach (SevIO item in e.NewItems.OfType<SevIO>())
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
			foreach (SevIO item2 in e.OldItems.OfType<SevIO>())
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

	public SevIO GetIO(string name)
	{
		if (name != null && name != "NULL")
		{
			SevIO value = null;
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

	private SevIO CheckIosTrans(string name, string str)
	{
		for (int i = 0; i <= Count - 1; i++)
		{
			if (base[i].Name == name || base[i].Name == str || AppLocalizationService.GetLang(base[i].Name) == name)
			{
				return base[i];
			}
			SevIO sevIO = base[i].Childs.CheckIosTrans(name, str);
			if (sevIO != null)
			{
				return sevIO;
			}
		}
		return null;
	}

	public void SetParent(object parent)
	{
		using IEnumerator<SevIO> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SevIO current = enumerator.Current;
			current.Parent = parent;
			current.Childs.SetParent(current);
		}
	}

	public void SetRoot(SevModule root)
	{
		using IEnumerator<SevIO> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SevIO current = enumerator.Current;
			current.Root = root;
			current.Childs.SetRoot(root);
		}
	}

	public void SetExecuteCount(uint executeTime)
	{
		foreach (SevIO value in allIos.Values)
		{
			value._ExecuteCount = executeTime;
		}
	}

	/// <summary>
	/// 获得叶子节点
	/// </summary>
	/// <param name="name">名称</param>
	/// <returns></returns>
	public SevIO GetLeafIO(string name)
	{
		using (IEnumerator<SevIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SevIO current = enumerator.Current;
				if (current.IsLeafNode)
				{
					if (current.Name == name)
					{
						return current;
					}
					continue;
				}
				SevIO leafIO = current.Childs.GetLeafIO(name);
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
	public List<SevIO> GetAllTrunkIO(List<SevIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<SevIO>();
		}
		using (IEnumerator<SevIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SevIO current = enumerator.Current;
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
	public List<SevIO> GetAllIO(List<SevIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<SevIO>();
		}
		using (IEnumerator<SevIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SevIO current = enumerator.Current;
				ios.Add(current);
				current.Childs.GetAllIO(ios);
			}
		}
		return ios;
	}

	public List<SevIO> GetAllLeafIO(List<SevIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<SevIO>();
		}
		using (IEnumerator<SevIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SevIO current = enumerator.Current;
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
	public List<SevIO> GetCombinationIO(List<SevIO> ios = null)
	{
		if (ios == null)
		{
			ios = new List<SevIO>();
		}
		using (IEnumerator<SevIO> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SevIO current = enumerator.Current;
				if (!current.IsLeafNode)
				{
					ios.Add(current);
					current.Childs.GetCombinationIO(ios);
				}
			}
		}
		return ios;
	}

	internal void AddAllIO(SevIO allIO)
	{
		allIos.Add(allIO.Name.GetHashCode(), allIO);
		allIO.PropertyChanged += AllIO_PropertyChanged;
		if (Parent is SevIO sevIO)
		{
			sevIO.CollectionParent.AddAllIO(allIO);
		}
		else if (Parent is SevModule sevModule)
		{
			sevModule.AddAllIO(allIO);
		}
	}

	private void AllIO_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			KeyValuePair<int, SevIO> keyValuePair = allIos.First((KeyValuePair<int, SevIO> p) => p.Value == sender);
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

	internal void RemoveAllIO(SevIO allIO)
	{
		allIos.Remove(allIO.Name.GetHashCode());
		allIO.PropertyChanged -= AllIO_PropertyChanged;
		if (Parent is SevIO sevIO)
		{
			sevIO.CollectionParent.RemoveAllIO(allIO);
		}
		else if (Parent is SevModule sevModule)
		{
			sevModule.RemoveAllIO(allIO);
		}
	}

	internal void AddLeafIO(SevIO leafIO)
	{
		if (!leafIOs.ContainsKey(leafIO.Name.GetHashCode()))
		{
			leafIOs.Add(leafIO.Name.GetHashCode(), leafIO);
			if (!SevModule.fTimeStamp.Contains(leafIO.Name))
			{
				leafIOsWithoutTimeStamp.Add(leafIO.Name.GetHashCode(), leafIO);
			}
			if (Parent is SevIO sevIO)
			{
				sevIO.CollectionParent.AddLeafIO(leafIO);
				sevIO.CollectionParent.RemoveLeafIO(sevIO);
			}
			else if (Parent is SevModule sevModule)
			{
				sevModule.AddLeafIO(leafIO);
			}
		}
	}

	internal void RemoveLeafIO(SevIO leafIO)
	{
		leafIOs.Remove(leafIO.Name.GetHashCode());
		if (!SevModule.fTimeStamp.Contains(leafIO.Name))
		{
			leafIOsWithoutTimeStamp.Remove(leafIO.Name.GetHashCode());
		}
		if (Parent is SevIO sevIO)
		{
			sevIO.CollectionParent.RemoveLeafIO(leafIO);
			if (sevIO.IsLeafNode)
			{
				sevIO.CollectionParent.AddLeafIO(sevIO);
			}
		}
		else if (Parent is SevModule sevModule)
		{
			sevModule.RemoveLeafIO(leafIO);
		}
	}
}
