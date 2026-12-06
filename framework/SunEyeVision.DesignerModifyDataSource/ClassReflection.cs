using System;
using System.Collections.Generic;

namespace SunEyeVision.DesignerModifyDataSource;

public class ClassReflection : IComparable<ClassReflection>, IReflectionResult
{
	public object OwnerObjA { get; set; }

	public Type TypeA { get; set; }

	public string DisplayNameA { get; set; }

	public string ValueDisplayName { get; set; }

	public string CategoryNameA { get; set; }

	public bool IsCustomPermissionA { get; set; }

	public int IndexGroup { get; set; }

	public List<PropInfo> PropsLstA { get; set; } = new List<PropInfo>();

	public List<FuncInfo> FuncsLstA { get; set; } = new List<FuncInfo>();

	public List<ClassReflection> ClassMemberA { get; set; } = new List<ClassReflection>();

	public List<ClassReflection> ListMemberA { get; set; } = new List<ClassReflection>();

	public ClassReflection(Type t, object obj, string strDisplayName, string strValueDisplayName = "", string strCategoryName = "", bool bIsCustomPermission = false, int indexGroup = 0)
	{
		OwnerObjA = obj;
		TypeA = t;
		DisplayNameA = strDisplayName;
		ValueDisplayName = ((strValueDisplayName == "") ? DisplayNameA : strValueDisplayName);
		CategoryNameA = strCategoryName;
		IsCustomPermissionA = bIsCustomPermission;
		IndexGroup = indexGroup;
	}

	public int CompareTo(ClassReflection other)
	{
		return DisplayNameA.CompareTo(other.DisplayNameA);
	}

	public override string ToString()
	{
		return ValueDisplayName;
	}
}
