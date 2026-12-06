using System;
using SunEyeVision.Localization;

namespace SunEyeVision.DesignerModifyDataSource;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property, AllowMultiple = false)]
public sealed class ShowInDesignerAsDataSourceAttribute : Attribute
{
	public string DisplayNameA { get; set; }

	public string CategoryNameA { get; set; }

	public bool IsCustomPermissionA { get; set; }

	public int IndexGroup { get; set; }

	public bool BTranslations { get; set; }

	public ShowInDesignerAsDataSourceAttribute(string strDisplayName)
		: this(strDisplayName, false, "", 0, false)
	{
	}

	public ShowInDesignerAsDataSourceAttribute(string strDisplayName, bool bCustomPermission)
		: this(strDisplayName, bCustomPermission, "", 0, false)
	{
	}

	public ShowInDesignerAsDataSourceAttribute(string strDisplayName, string strCategoryName)
		: this(strDisplayName, bCustomPermission: false, strCategoryName)
	{
	}

	public ShowInDesignerAsDataSourceAttribute(string strDisplayName, bool bCustomPermission = false, string strCategoryName = "", int indexGroup = 0, bool bTranslations = false)
	{
		if (bTranslations)
		{
			DisplayNameA = AppLocalizationService.GetLang(strDisplayName);
		}
		else
		{
			DisplayNameA = strDisplayName;
		}
		CategoryNameA = strCategoryName;
		IsCustomPermissionA = bCustomPermission;
		IndexGroup = indexGroup;
	}
}
