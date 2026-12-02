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

	public List<VmModule> GetAllModules()
	{
		List<VmModule> list = new List<VmModule>();
		foreach (VmProcedure item in VmSolution.Instance.Modules.OfType<VmProcedure>())
		{
			List<VmModule> list2 = new List<VmModule>();
			item.GetAllModule(list2);
			list.AddRange(list2);
		}
		return list;
	}

	public List<ModuleTagInfoProxy> GetAllModulesForAccess()
	{
		List<VmModule> allModules = GetAllModules();
		return (from p in allModules
			orderby p.ID
			select new ModuleTagInfoProxy(p)
			{
				Group = FindProcessName(p)
			}).ToList();
	}

	public string FindProcessName(VmModule m)
	{
		object parent = m.Parent;
		return (parent == null) ? string.Empty : (parent as VmModule).FullName;
	}
}
