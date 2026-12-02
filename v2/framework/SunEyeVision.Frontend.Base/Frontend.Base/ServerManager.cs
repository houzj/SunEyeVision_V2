using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Frontend.Base.Interface;
using SunEyeVision.Frontend.Base.Utility;
using SunEyeVision.Core;

namespace SunEyeVision.Frontend.Base;

public class ServerManager
{
	private List<ToolFunctionSourceModle> _toolFunctionSources = new List<ToolFunctionSourceModle>();

	private Func<List<ToolFunctionSourceModle>> _getToolFunctionSourcesFunc;

	private readonly object _toolFuncLock = new object();

	private static ServerManager _instance;

	public bool Refresh { get; set; }

	public static ServerManager Instance => _instance ?? (_instance = new ServerManager());

	private ServerManager()
	{
	}

	public void InitiSources()
	{
		if (_getToolFunctionSourcesFunc != null)
		{
			_toolFunctionSources = _getToolFunctionSourcesFunc();
		}
		DataSourceHelper.ClearCache();
	}

	public void InitServer(Func<List<ToolFunctionSourceModle>> tfunc = null)
	{
		if (_getToolFunctionSourcesFunc == null && tfunc != null)
		{
			_getToolFunctionSourcesFunc = tfunc;
		}
		InitiSources();
	}

	public IDataSourceHost[] GetDataSources()
	{
		return null;
	}

	public ToolFunctionSourceModle[] GetToolFunctionSources()
	{
		lock (_toolFuncLock)
		{
			return _toolFunctionSources.ToArray();
		}
	}

	public List<SevModule> GetAllModules()
	{
		List<SevModule> list = new List<SevModule>();
		foreach (SevProcedure item in SevSolution.Instance.Modules.OfType<SevProcedure>())
		{
			List<SevModule> list2 = new List<SevModule>();
			item.GetAllModule(list2);
			list.AddRange(list2);
		}
		return list;
	}

	public List<ModuleTagInfoProxy> GetAllModulesForAccess()
	{
		List<SevModule> allModules = GetAllModules();
		return (from p in allModules
			orderby p.ID
			select new ModuleTagInfoProxy(p)
			{
				Group = FindProcessName(p)
			}).ToList();
	}

	public string FindProcessName(SevModule m)
	{
		object parent = m.Parent;
		return (parent == null) ? string.Empty : (parent as SevModule).FullName;
	}
}
