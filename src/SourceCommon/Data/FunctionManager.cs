using System;
using System.Collections;

namespace SunEyeVision.SourceCommon.Data;

public static class FunctionManager
{
	private static Hashtable _RegisterFunction = new Hashtable();

	public static void Register(string key, Action act)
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

	public static void Register<T>(string key, Action<T> act)
	{
		if (!_RegisterFunction.ContainsKey(key))
		{
			_RegisterFunction.Add(key, act);
		}
	}

	public static void Execute(string key)
	{
		if (!_RegisterFunction.ContainsKey(key))
		{
			throw new Exception("没有注册此键！");
		}
		(_RegisterFunction[key] as Action)();
	}
}
