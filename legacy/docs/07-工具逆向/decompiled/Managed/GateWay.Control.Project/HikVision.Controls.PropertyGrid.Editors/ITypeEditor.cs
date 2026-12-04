using System.Windows;

namespace HikVision.Controls.PropertyGrid.Editors;

public interface ITypeEditor
{
	FrameworkElement ResolveEditor(PropertyItem propertyItem);
}
