using System.Windows;

namespace SunEyeVision.Controls.PropertyGrid.Editors;

public interface ITypeEditor
{
	FrameworkElement ResolveEditor(PropertyItem propertyItem);
}
