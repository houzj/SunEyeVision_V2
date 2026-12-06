using System;
using System.Collections.Concurrent;
using System.Linq;
using SunEyeVision.Frontend.Interface;

namespace SunEyeVision.DesignerModifyDataSource;

internal class ExpendViewBoxlReflectionAlgorithom : IReflectionAlgorithom
{
	private const string _strUserControlType = "VB.ViewBoxBase";

	public ConcurrentDictionary<string, IReflectionResult> ReflectionResultDicA { get; set; } = new ConcurrentDictionary<string, IReflectionResult>();

	public bool IsWantToReflect(Type t, DesignerDataSourceHelper.IsWantToReflectFunc isWantToReflectFunc = null)
	{
		return t.IsClass && t.BaseType.FullName == "VB.ViewBoxBase";
	}

	public ClassReflection GetClassReflection(Type t)
	{
		IViewLayoutData viewLayoutData = SingletonBase<ExpendChartViewBoxTypeHelper>.Instance.ViewLayoutTypelstA.FirstOrDefault((IViewLayoutData p) => p.ViewBoxClassFullName == t.FullName);
		if (viewLayoutData == null)
		{
			return null;
		}
		string fullName = t.FullName;
		return getClassReflection(t, viewLayoutData.DisplyTypeName, fullName, viewLayoutData.DisplyTypeName);
	}

	private ClassReflection getClassReflection(Type t, string strDisplayName, string strDataPath, string strParentDisplayName)
	{
		ClassReflection classReflection = new ClassReflection(t, null, strDisplayName);
		if (ReflectionResultDicA != null && ReflectionResultDicA.ContainsKey(strDataPath))
		{
			ReflectionResultDicA[strDataPath] = classReflection;
		}
		else
		{
			ReflectionResultDicA?.TryAdd(strDataPath, classReflection);
		}
		return classReflection;
	}
}
