using System.Windows;
using SunEyeVision.PropertyGrid.Controls;

namespace SunEyeVision.PropertyGrid.CustomEditor;

public interface ICreateElement
{
	FrameworkElement CreateElement(PropertyItem propertyItem);

	void Dispose();
}
