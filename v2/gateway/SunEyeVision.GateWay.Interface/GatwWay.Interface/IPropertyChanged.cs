using System.ComponentModel;

namespace SunEyeVision.GateWay.Interface;

public interface IPropertyChanged : INotifyPropertyChanged
{
	void OnPropertyChanged(string name);
}
