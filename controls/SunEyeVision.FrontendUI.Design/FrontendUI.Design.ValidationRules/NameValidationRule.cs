using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SunEyeVision.PropertyGrid.Tools.ValidateRule;
using ICSharpCode.WpfDesign;
using ICSharpCode.WpfDesign.Designer;

namespace SunEyeVision.FrontendUI.Design.ValidationRules;

public class NameValidationRule : CustomValidationRuleBase
{
	public override ValidationResult Validate(object value, CultureInfo cultureInfo)
	{
		bool flag = true;
		if (string.IsNullOrEmpty(value?.ToString()))
		{
			return new ValidationResult(isValid: false, "名称不能为空");
		}
		if (PropertyItemA?.DataSourceObj is FrameworkElement fe)
		{
			DesignContext val = FrontendWindowInstanceHelper.GetParentFrontendWindow(fe)?.GetDesignContext();
			if (val != null)
			{
				IEnumerable<string> source = ModelTools.GetAllDesignItems(val)?.Select((DesignItem x) => (x.Component as FrameworkElement)?.Name);
				if (source.Contains(value.ToString()))
				{
					return new ValidationResult(isValid: false, $"已经存在一个名为:{value.ToString()}的控件了，请重新取名称");
				}
			}
		}
		return new ValidationResult(isValid: true, null);
	}
}
