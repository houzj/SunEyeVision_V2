using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.Frontend.Data;

public class GlobalParamManager
{
	private static volatile object syncObj = new object();

	private static volatile GlobalParamManager instance = null;

	public static GlobalParamManager Instance => GetInstance();

	public List<GlobalParamFilter> CustomFilters { get; set; } = new List<GlobalParamFilter>();

	private GlobalParamManager()
	{
	}

	private static GlobalParamManager GetInstance()
	{
		if (instance == null)
		{
			lock (syncObj)
			{
				if (instance == null)
				{
					instance = new GlobalParamManager();
				}
			}
		}
		return instance;
	}

	public void AddFilter(GlobalParamFilter filter)
	{
		CustomFilters.Add(filter);
	}

	public object GetFilterByName(string name)
	{
		return CustomFilters.FirstOrDefault((GlobalParamFilter p) => ((IGetDataPath)p)?.GetDataPath() == name);
	}

	public void ClearFilters()
	{
		CustomFilters.Clear();
	}
}
