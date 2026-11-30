using System.ComponentModel;
using System.Windows;

namespace SunEyeVision.SourceCommon.Controls.PropertyGrid;

public class IsPropertyBrowsableArgs : RoutedEventArgs
{
	public bool? IsBrowsable { get; set; }

	public PropertyDescriptor PropertyDescriptor { get; private set; }

	public IsPropertyBrowsableArgs(PropertyDescriptor pd)
	{
		PropertyDescriptor = pd;
	}
}
