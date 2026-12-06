using SunEyeVision.PropertyGrid.Tools.ValidateRule;

namespace SunEyeVision.PropertyGrid.Interface;

public class FilterProperty
{
	public string PropertyNameA { get; set; }

	public string DisplayNameA { get; set; }

	public string CategoryA { get; set; }

	public string GroupA { get; set; }

	public int CategorySortNumberA { get; set; }

	public int SortNumberA { get; set; }

	public CustomValidationRuleBase ValidationRuleA { get; set; }

	public FilterProperty(string strProperty, string strDisplayName, string strCategory, string strGroup = null, int nCategorySortNumberA = 99, int nSortNumberA = 99)
	{
		PropertyNameA = strProperty;
		DisplayNameA = strDisplayName;
		CategoryA = strCategory;
		GroupA = strGroup;
		CategorySortNumberA = nCategorySortNumberA;
		SortNumberA = nSortNumberA;
	}

	public FilterProperty(string strProperty, string strDisplayName, string strCategory, CustomValidationRuleBase validationRule)
		: this(strProperty, strDisplayName, strCategory)
	{
		ValidationRuleA = validationRule;
	}
}
