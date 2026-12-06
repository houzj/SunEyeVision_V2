using SunEyeVision.PropertyGrid.Controls;
using SunEyeVision.PropertyGrid.EventArgs;

namespace SunEyeVision.PropertyGrid.Interface;

public interface IPropertyValueChanged
{
	event PropertyValueChangedEventHandler PropertyValueChanged;

	void NotifyPropertyChanged(PropertyValueChangedEventArgs e);
}
