using System;
using System.Collections.Generic;
using Script.Algorithm;

namespace Script.Methods;

public class ModuleBase
{
	private int moduleID = -1;

	public int ModuleID
	{
		get
		{
			return moduleID;
		}
		set
		{
			moduleID = value;
		}
	}

	public string NodeName { get; set; }

	public ModuleBase ParentNode { get; set; }

	public IAlgorithm objAlgorithm { get; set; }

	public ModuleBase(ModuleBase parentNode)
	{
		ParentNode = parentNode;
	}

	public ModuleBase()
	{
	}

	public virtual Array GetArrayValue(string param)
	{
		string paramKey = NodeName + "." + param;
		Array paramValue = null;
		int nType = -1;
		if (objAlgorithm.GetObjectArrayValueForModule(ModuleID, 1, paramKey, ref nType, ref paramValue) != 0 || paramValue == null || paramValue.Length == 0)
		{
			return null;
		}
		return paramValue;
	}

	public virtual object GetValue(string param)
	{
		string paramKey = NodeName + "." + param;
		Array paramValue = null;
		int nType = -1;
		if (objAlgorithm.GetObjectArrayValueForModule(ModuleID, 0, paramKey, ref nType, ref paramValue) != 0 || paramValue == null || paramValue.Length == 0)
		{
			return null;
		}
		return paramValue.GetValue(0);
	}

	public virtual int SetValue(string param, string paramValue)
	{
		string paramName = NodeName + "." + param;
		return objAlgorithm.SetObjectValueForModule(ModuleID, paramName, paramValue, 0);
	}

	public virtual int GetParamValue(string param, ref string paramValue)
	{
		string paramName = NodeName + "." + param;
		return objAlgorithm.GetModuleParamValue(ModuleID, paramName, ref paramValue);
	}

	private List<string> getModuleParamString()
	{
		ModuleBase parentNode = ParentNode;
		List<string> list = new List<string>();
		while (parentNode != null)
		{
			if (!string.IsNullOrEmpty(parentNode.NodeName))
			{
				list.Add(parentNode.NodeName);
			}
			parentNode = parentNode.ParentNode;
		}
		list.Reverse();
		list.Add(NodeName);
		return list;
	}
}
