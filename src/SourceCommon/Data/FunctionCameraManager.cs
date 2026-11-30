using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.Data;

public static class FunctionCameraManager
{
	public delegate void EventHandler(uint moduleID, string devicename);

	private static Hashtable _RegisterFunction = new Hashtable();

	public static event EventHandler GetCamerXmlEvent;

	public static void Register(string key, Action act)
	{
		if (!_RegisterFunction.ContainsKey(key))
		{
			_RegisterFunction.Add(key, act);
		}
		else
		{
			_RegisterFunction[key] = act;
		}
	}

	public static void Register<T>(string key, Action<T> act)
	{
		if (!_RegisterFunction.ContainsKey(key))
		{
			_RegisterFunction.Add(key, act);
		}
	}

	public static void UnRegister(string key)
	{
		if (_RegisterFunction.ContainsKey(key))
		{
			_RegisterFunction.Remove(key);
		}
	}

	public static void Execute(string key)
	{
		if (_RegisterFunction.ContainsKey(key))
		{
			(_RegisterFunction[key] as Action)();
		}
	}

	public static void GetCamerXml(uint moduleID, string devicename)
	{
		GetCamerXmlEvent?.Invoke(moduleID, devicename);
	}
}
