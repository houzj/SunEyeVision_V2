using System;
using System.Collections.Concurrent;
using System.Reflection;
using System.Windows;

namespace SunEyeVision.DesignerModifyDataSource;

internal class BaseControlReflectionAlgorithom : IReflectionAlgorithom
{
	public ConcurrentDictionary<string, IReflectionResult> ReflectionResultDicA { get; set; } = new ConcurrentDictionary<string, IReflectionResult>();

	public bool IsWantToReflect(Type t, DesignerDataSourceHelper.IsWantToReflectFunc isWantToReflectFunc = null)
	{
		ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute = t.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) as ShowInDesignerAsDataSourceAttribute;
		return typeof(FrameworkElement).IsAssignableFrom(t) && showInDesignerAsDataSourceAttribute != null && !string.IsNullOrEmpty(showInDesignerAsDataSourceAttribute.DisplayNameA) && (showInDesignerAsDataSourceAttribute.CategoryNameA == "基础" || showInDesignerAsDataSourceAttribute.CategoryNameA == "Layout" || showInDesignerAsDataSourceAttribute.CategoryNameA == "其他" || showInDesignerAsDataSourceAttribute.CategoryNameA == "Chart");
	}

	public ClassReflection GetClassReflection(Type t)
	{
		if (t.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) is ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute)
		{
			string fullName = t.FullName;
			return getClassReflection(t, showInDesignerAsDataSourceAttribute.DisplayNameA, fullName, showInDesignerAsDataSourceAttribute.DisplayNameA, showInDesignerAsDataSourceAttribute.CategoryNameA, showInDesignerAsDataSourceAttribute.IsCustomPermissionA, showInDesignerAsDataSourceAttribute.IndexGroup);
		}
		return null;
	}

	private ClassReflection getClassReflection(Type t, string strDisplayName, string strDataPath, string strParentDisplayName, string strCategory, bool bIsCustomPermission, int indexGroup)
	{
		ClassReflection classReflection = new ClassReflection(t, null, strDisplayName, "", strCategory, bIsCustomPermission, indexGroup);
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
