using System.ComponentModel;

namespace SunEyeVision.Frontend.Interface;

public interface IPropertyChanged : INotifyPropertyChanged
{
	void OnPropertyChanged(string name);
}
