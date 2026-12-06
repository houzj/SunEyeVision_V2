using System;
using System.Collections.Concurrent;
using System.Reflection;

namespace SunEyeVision.DesignerModifyDataSource;

internal class CustomControlReflectionAlgorithom : IReflectionAlgorithom
{
	private const string _strUserControlType = "System.Windows.Controls.UserControl";

	public ConcurrentDictionary<string, IReflectionResult> ReflectionResultDicA { get; set; } = new ConcurrentDictionary<string, IReflectionResult>();

	public bool IsWantToReflect(Type t, DesignerDataSourceHelper.IsWantToReflectFunc isWantToReflectFunc = null)
	{
		return t.IsClass && t.BaseType.FullName == "System.Windows.Controls.UserControl" && t.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) != null;
	}

	public ClassReflection GetClassReflection(Type t)
	{
		if (t.GetCustomAttribute(typeof(ShowInDesignerAsDataSourceAttribute)) is ShowInDesignerAsDataSourceAttribute showInDesignerAsDataSourceAttribute)
		{
			string fullName = t.FullName;
			return getClassReflection(t, showInDesignerAsDataSourceAttribute.DisplayNameA, fullName, showInDesignerAsDataSourceAttribute.DisplayNameA, showInDesignerAsDataSourceAttribute.CategoryNameA, showInDesignerAsDataSourceAttribute.IsCustomPermissionA);
		}
		return null;
	}

	private ClassReflection getClassReflection(Type t, string strDisplayName, string strDataPath, string strParentDisplayName, string strCategory, bool bIsCustomPermission)
	{
		ClassReflection classReflection = new ClassReflection(t, null, strDisplayName, "", strCategory, bIsCustomPermission);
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
