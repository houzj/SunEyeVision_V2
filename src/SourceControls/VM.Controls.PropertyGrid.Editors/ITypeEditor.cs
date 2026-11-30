using System.Windows;

namespace SunEyeVision.SourceCommon.Controls.PropertyGrid.Editors;

public interface ITypeEditor
{
	FrameworkElement ResolveEditor(PropertyItem propertyItem);
}
