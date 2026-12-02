using System.Windows;

namespace SunEyeVision.Wpf.Controls.PropertyGrid.Editors;

public interface ITypeEditor
{
	FrameworkElement ResolveEditor(PropertyItem propertyItem);
}
