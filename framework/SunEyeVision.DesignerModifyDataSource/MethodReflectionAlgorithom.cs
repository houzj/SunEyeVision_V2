using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.DesignerModifyDataSource;

internal class MethodReflectionAlgorithom : IReflectionAlgorithom
{
	public ConcurrentDictionary<string, IReflectionResult> ReflectionResultDicA { get; set; } = new ConcurrentDictionary<string, IReflectionResult>();

	public bool IsWantToReflect(Type t, DesignerDataSourceHelper.IsWantToReflectFunc isWantToReflectFunc = null)
	{
		return t.IsClass && t.BaseType.Name == "SingletonBase`1" && t.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) != null;
	}

	public ClassReflection GetClassReflection(Type t)
	{
		if (t.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) is ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute)
		{
			PropertyInfo property = t.BaseType.GetProperty("Instance");
			if (null == property)
			{
				return null;
			}
			object value = property.GetValue(null);
			string name = t.Name;
			return getClassReflection(t, showInDesignerAsDataSourceAttribute.DisplayNameA, value, name, showInDesignerAsDataSourceAttribute.DisplayNameA);
		}
		return null;
	}

	private ClassReflection getClassReflection(Type t, string strDisplayName, object instanceObj, string strParentDataPath, string strParentDisplayName)
	{
		ClassReflection classReflection = new ClassReflection(t, instanceObj, strDisplayName);
		List<FuncInfo> list = new List<FuncInfo>();
		MethodInfo[] methods = t.GetMethods();
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) is ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute)
			{
				string text = strParentDataPath + "." + methodInfo.Name;
				string strValueDisplayName = strParentDisplayName + "." + showInDesignerAsDataSourceAttribute.DisplayNameA;
				FuncInfo funcInfo = new FuncInfo(instanceObj, methodInfo, showInDesignerAsDataSourceAttribute.DisplayNameA, text, strValueDisplayName);
				list.Add(funcInfo);
				ReflectionResultDicA[text] = funcInfo;
			}
		}
		classReflection.FuncsLstA = list;
		return classReflection;
	}

	private bool isParamsValid(ParameterInfo[] p)
	{
		if (p.Length > 1)
		{
			return false;
		}
		if (p.Length == 1)
		{
			string name = p[0].ParameterType.Name;
			return p[0].ParameterType.IsValueType || name == "String";
		}
		return true;
	}
}
