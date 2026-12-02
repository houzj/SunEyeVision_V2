using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;

internal class MethodSorter : IEnumerable<MethodInfo>, IEnumerable
{
	private readonly Dictionary<string, List<MethodInfo>> _methodsByName = new Dictionary<string, List<MethodInfo>>();

	private readonly Type _declaringType;

	public MethodSorter(Type declaringType, IEnumerable<MethodInfo> methodsToSort)
	{
		_declaringType = declaringType;
		GroupMethodsByName(methodsToSort);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public IEnumerator<MethodInfo> GetEnumerator()
	{
		foreach (KeyValuePair<string, List<MethodInfo>> item in _methodsByName)
		{
			if (item.Value.Count == 1)
			{
				yield return item.Value[0];
				continue;
			}
			foreach (MethodInfo item2 in RemoveHiddenOverloads(item.Value))
			{
				yield return item2;
			}
		}
	}

	private void GroupMethodsByName(IEnumerable<MethodInfo> methodsToSort)
	{
		foreach (MethodInfo item in methodsToSort)
		{
			if (!_methodsByName.ContainsKey(item.Name))
			{
				_methodsByName[item.Name] = new List<MethodInfo>();
			}
			_methodsByName[item.Name].Add(item);
		}
	}

	private IEnumerable<MethodInfo> RemoveHiddenOverloads(IEnumerable<MethodInfo> methods)
	{
		List<MethodInfo> list = new List<MethodInfo>(methods);
		list.Sort(CompareMethodInfosByParameterLists);
		List<List<MethodInfo>> list2 = new List<List<MethodInfo>>(GroupOverloadedMethods(list));
		foreach (List<MethodInfo> item in list2)
		{
			yield return SelectMostDerivedOverload(item);
		}
	}

	private static IEnumerable<List<MethodInfo>> GroupOverloadedMethods(IList<MethodInfo> sortedMethods)
	{
		int index = 0;
		while (index < sortedMethods.Count)
		{
			int index2 = index;
			List<MethodInfo> list = new List<MethodInfo>();
			list.Add(sortedMethods[index2]);
			int num = index + 1;
			index = num;
			while (index < sortedMethods.Count && CompareMethodInfosByParameterLists(sortedMethods[index2], sortedMethods[index]) == 0)
			{
				list.Add(sortedMethods[index++]);
			}
			yield return list;
		}
	}

	private MethodInfo SelectMostDerivedOverload(IList<MethodInfo> overloads)
	{
		if (overloads.Count == 1)
		{
			return overloads[0];
		}
		int num = int.MaxValue;
		MethodInfo result = null;
		foreach (MethodInfo overload in overloads)
		{
			int num2 = DeclarationDepth(overload);
			if (num2 < num)
			{
				num = num2;
				result = overload;
			}
		}
		return result;
	}

	private int DeclarationDepth(MethodInfo method)
	{
		int num = 0;
		Type type = _declaringType;
		while (type != null && method.DeclaringType != _declaringType)
		{
			num++;
			type = type.BaseType;
		}
		return num;
	}

	private static int CompareMethodInfosByParameterLists(MethodInfo left, MethodInfo right)
	{
		return CompareParameterLists(left.GetParameters(), right.GetParameters());
	}

	private static int CompareParameterLists(ParameterInfo[] left, ParameterInfo[] right)
	{
		if (left.Length != right.Length)
		{
			return left.Length - right.Length;
		}
		for (int i = 0; i < left.Length; i++)
		{
			int num = CompareParameterInfo(left[i], right[i]);
			if (num != 0)
			{
				return num;
			}
		}
		return 0;
	}

	private static int CompareParameterInfo(ParameterInfo left, ParameterInfo right)
	{
		if (left.ParameterType == right.ParameterType)
		{
			return 0;
		}
		return string.Compare(left.ParameterType.FullName, right.ParameterType.FullName, StringComparison.OrdinalIgnoreCase);
	}
}
