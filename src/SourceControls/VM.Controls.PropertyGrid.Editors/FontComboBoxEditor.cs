using System.Collections;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using SunEyeVision.SourceCommon.Controls.Core.Utilities;

namespace SunEyeVision.SourceCommon.Controls.PropertyGrid.Editors;

public class FontComboBoxEditor : ComboBoxEditor
{
	protected override IEnumerable CreateItemsSource(PropertyItem propertyItem)
	{
		if (propertyItem.PropertyType == typeof(FontFamily))
		{
			return FontUtilities.Families.OrderBy((FontFamily x) => x.Source);
		}
		if (propertyItem.PropertyType == typeof(FontWeight))
		{
			return FontUtilities.Weights;
		}
		if (propertyItem.PropertyType == typeof(FontStyle))
		{
			return FontUtilities.Styles;
		}
		if (propertyItem.PropertyType == typeof(FontStretch))
		{
			return FontUtilities.Stretches;
		}
		return null;
	}
}
