using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.Data;

public static class PropertyManager
{
	private static Hashtable __RegisterParam = new Hashtable();

	public static event Action<string> UpdataParams;

	public static event Action<string, string> UpdateDisplayStatus;

	public static void Register(string name)
	{
		if (!__RegisterParam.ContainsKey(name))
		{
			__RegisterParam.Add(name, null);
		}
	}

	public static void UnRegister(string name)
	{
		if (__RegisterParam.ContainsKey(name))
		{
			__RegisterParam.Remove(name);
		}
	}

	public static void Execute(string name)
	{
		if (__RegisterParam.ContainsKey(name))
		{
			UpdataParams?.Invoke(name);
		}
	}

	public static void DisplayExecute(string name, string value)
	{
		if (__RegisterParam.ContainsKey(name))
		{
			UpdateDisplayStatus?.Invoke(name, value);
		}
	}
}
