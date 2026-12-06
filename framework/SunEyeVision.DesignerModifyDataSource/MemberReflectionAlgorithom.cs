using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.DesignerModifyDataSource;

internal class MemberReflectionAlgorithom : IReflectionAlgorithom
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
			object instanceObj = t.BaseType.GetProperty("Instance")?.GetValue(null);
			string name = t.Name;
			return getClassReflection(t, showInDesignerAsDataSourceAttribute.DisplayNameA, instanceObj, name, showInDesignerAsDataSourceAttribute.DisplayNameA);
		}
		return null;
	}

	private ClassReflection getClassReflection(Type t, string strDisplayName, object instanceObj, string strParentDataPath, string strParentDisplayName)
	{
		if (t == null)
		{
			return null;
		}
		ClassReflection classReflection = new ClassReflection(t, instanceObj, strDisplayName);
		List<PropInfo> list = new List<PropInfo>();
		List<ClassReflection> list2 = new List<ClassReflection>();
		List<ClassReflection> list3 = new List<ClassReflection>();
		PropertyInfo[] properties = t.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (!(propertyInfo.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) is ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute))
			{
				continue;
			}
			string text = strParentDataPath + "." + propertyInfo.Name;
			string text2 = strParentDisplayName + "." + showInDesignerAsDataSourceAttribute.DisplayNameA;
			if (propertyInfo.PropertyType.IsClass && propertyInfo.PropertyType.FullName != "System.String")
			{
				object value = propertyInfo.GetValue(instanceObj, null);
				if (value is IList list4)
				{
					PropInfo propInfo = addPropToCR(classReflection, text, instanceObj, propertyInfo, text2, ReflectionResultDicA);
					if (propInfo != null)
					{
						propInfo.SelfCR = getClassReflection(getListObjType(value.GetType()), "", value, text, text2);
					}
					ClassReflection classReflection2 = new ClassReflection(propertyInfo.PropertyType, instanceObj, showInDesignerAsDataSourceAttribute.DisplayNameA);
					for (int j = 0; j < list4.Count; j++)
					{
						string text3 = $"[{j}]";
						object obj = list4[j];
						Type type = obj.GetType();
						if (type.IsClass && type.FullName != "System.String")
						{
							if (list4[j] is IDesignDataSourceDisplayName designDataSourceDisplayName)
							{
								classReflection2.ClassMemberA.Add(getClassReflection(type, designDataSourceDisplayName.DisplayNameA, list4[j], text + text3, text2 + text3));
							}
							else
							{
								classReflection2.ClassMemberA.Add(getClassReflection(type, j.ToString(), list4[j], text + text3, text2 + text3));
							}
						}
					}
					list3.Add(classReflection2);
				}
				else
				{
					list2.Add(getClassReflection(propertyInfo.PropertyType, showInDesignerAsDataSourceAttribute.DisplayNameA, value, text, text2));
				}
			}
			if ((!propertyInfo.PropertyType.IsValueType || propertyInfo.PropertyType.IsEnum || propertyInfo.PropertyType.IsPrimitive) && (propertyInfo.PropertyType.IsValueType || propertyInfo.PropertyType.FullName == "System.String"))
			{
				addPropToCR(classReflection, text, instanceObj, propertyInfo, text2, ReflectionResultDicA);
			}
		}
		classReflection.ClassMemberA = list2;
		classReflection.ListMemberA = list3;
		return classReflection;
	}

	private PropInfo addPropToCR(ClassReflection cr, string strDataPath, object instanceObj, PropertyInfo p, string displayName, ConcurrentDictionary<string, IReflectionResult> propInfoPathDic)
	{
		if (cr == null)
		{
			return null;
		}
		PropInfo propInfo = null;
		if (!(p.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) is ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute))
		{
			return null;
		}
		propInfo = new PropInfo(instanceObj, p, showInDesignerAsDataSourceAttribute.DisplayNameA, strDataPath, displayName);
		if (propInfoPathDic != null && propInfoPathDic.ContainsKey(strDataPath))
		{
			propInfoPathDic[strDataPath] = propInfo;
		}
		else
		{
			propInfoPathDic?.TryAdd(strDataPath, propInfo);
		}
		cr.PropsLstA.Add(propInfo);
		return propInfo;
	}

	private Type getListObjType(Type t)
	{
		if (t == null)
		{
			return null;
		}
		if (t.GenericTypeArguments.Length != 0)
		{
			return t.GenericTypeArguments[0];
		}
		return null;
	}
}
