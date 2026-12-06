using System;
using System.Collections.Generic;

namespace SunEyeVision.ModuleParamTool;

public class CommonData
{
	private static readonly CommonData instance;

	public List<Type> EnableTypes = new List<Type>();

	public static CommonData Instance => instance;

	static CommonData()
	{
		instance = null;
		instance = new CommonData();
		instance.EnableTypes.Add(typeof(string));
		instance.EnableTypes.Add(typeof(double));
		instance.EnableTypes.Add(typeof(float));
		instance.EnableTypes.Add(typeof(int));
	}
}
