using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.DesignerModifyDataSource;

internal class ControlMethodRefectionAlgorithom : IReflectionAlgorithom
{
	private const string _strUserControlType = "System.Windows.Controls.UserControl";

	public ConcurrentDictionary<string, IReflectionResult> ReflectionResultDicA { get; set; } = new ConcurrentDictionary<string, IReflectionResult>();

	public bool IsWantToReflect(Type t, DesignerDataSourceHelper.IsWantToReflectFunc isWantToReflectFunc = null)
	{
		if (isWantToReflectFunc != null && isWantToReflectFunc(t))
		{
			return true;
		}
		bool flag = t.GetInterfaces().FirstOrDefault((Type i) => i == typeof(IDesignerBaseControl)) != null;
		return (t.IsClass && t.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) != null) || t.GetInterfaces().FirstOrDefault((Type i) => i == typeof(IDesignerBaseControl)) != null;
	}

	public ClassReflection GetClassReflection(Type t)
	{
		string fullName = t.FullName;
		return getClassReflection(t, null, null, fullName, "");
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
