using System.Collections.Concurrent;
using System.Reflection;

namespace Script.Support;

public class AssemblyManager
{
	private const int MaxCacheNum = 500;

	private static ConcurrentDictionary<int, Assembly> dictCompileAssembly = new ConcurrentDictionary<int, Assembly>();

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
		if (!(assembly == null) && dictCompileAssembly.Count < 500)
		{
			int hashCode = sourceCode.GetHashCode();
			if (!dictCompileAssembly.ContainsKey(hashCode))
			{
				dictCompileAssembly.TryAdd(hashCode, assembly);
			}
		}
	}

	public static void ClearAeembly()
	{
		dictCompileAssembly.Clear();
	}
}
