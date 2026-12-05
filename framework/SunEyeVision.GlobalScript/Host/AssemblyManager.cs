using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.GlobalScript.Support;

public class AssemblyManager
{
	private const int MaxCacheNum = 5;

	private static Dictionary<int, Assembly> dictCompileAssembly = new Dictionary<int, Assembly>();

	public static Assembly GetExitAssembly(string sourceCode)
	{
		int hashCode = sourceCode.GetHashCode();
		if (dictCompileAssembly.ContainsKey(hashCode))
		{
			return dictCompileAssembly[hashCode];
		}
		return null;
	}

	public static void AddAssembly(string sourceCode, Assembly assembly)
	{
		int hashCode = sourceCode.GetHashCode();
		if (!dictCompileAssembly.ContainsKey(hashCode))
		{
			dictCompileAssembly.Add(hashCode, assembly);
		}
	}

	public static void ClearAeembly()
	{
		dictCompileAssembly.Clear();
	}
}
