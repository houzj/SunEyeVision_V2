using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.Frontend.Data;

public class FWFilterManager
{
	private static volatile object syncObj = new object();

	private static volatile FWFilterManager instance = null;

	public static FWFilterManager Instance => GetInstance();

	public List<IFilter> ConstomFilters { get; set; } = new List<IFilter>();

	private FWFilterManager()
	{
	}

	private static FWFilterManager GetInstance()
	{
		if (instance == null)
		{
			lock (syncObj)
			{
				if (instance == null)
				{
					instance = new FWFilterManager();
				}
			}
		}
		return instance;
	}

	public object GetFilterByName(string name)
	{
		return ConstomFilters.FirstOrDefault((IFilter p) => ((p is IGetDataPath getDataPath) ? getDataPath.GetDataPath() : null) == name);
	}

	public void AddFilter(IFilter filter)
	{
		ConstomFilters.Add(filter);
	}

	public void RemoveFilter(IFilter filter)
	{
		if (ConstomFilters.Contains(filter))
		{
			ConstomFilters.Remove(filter);
		}
	}

	public void ClearFilter()
	{
		ConstomFilters.Clear();
	}
}
