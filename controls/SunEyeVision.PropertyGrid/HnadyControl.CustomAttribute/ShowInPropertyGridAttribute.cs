using System;

namespace SunEyeVision.PropertyGrid.CustomAttribute;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = true)]
public sealed class ShowInPropertyGridAttribute : Attribute
{
	public string PropertyNameA { get; set; }

	public string DisplayNameA { get; set; }

	public string CategoryNameA { get; set; }

	public string GroupA { get; set; }

	public bool IsReadOnlyA { get; set; }

	public bool IsShowPropertyNameA { get; set; } = true;

	public bool IsShowProperty { get; set; } = true;

	public int CategorySortNumberA { get; set; }

	public int SortNumberA { get; set; }

	public ShowInPropertyGridAttribute(string strDisplayName, string strCategoryName, bool bIsReadOnly = false, bool bIsShowPropertyName = true, string strGroupName = null, int nCategorySortNumber = 99, int nSortNumber = 99, bool bIsShowProperty = true)
	{
		DisplayNameA = strDisplayName;
		CategoryNameA = strCategoryName;
		GroupA = strGroupName;
		IsReadOnlyA = bIsReadOnly;
		IsShowPropertyNameA = bIsShowPropertyName;
		CategorySortNumberA = nCategorySortNumber;
		SortNumberA = nSortNumber;
		IsShowProperty = bIsShowProperty;
	}

	public ShowInPropertyGridAttribute()
	{
	}
}
