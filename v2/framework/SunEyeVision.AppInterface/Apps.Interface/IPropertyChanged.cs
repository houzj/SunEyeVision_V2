using System.ComponentModel;

namespace SunEyeVision.AppInterface;

public interface IPropertyChanged : INotifyPropertyChanged
{
	void OnPropertyChanged(string name);
}
