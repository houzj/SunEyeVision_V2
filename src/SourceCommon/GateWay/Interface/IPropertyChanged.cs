using System.ComponentModel;

namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface IPropertyChanged : INotifyPropertyChanged
{
	void OnPropertyChanged(string name);
}
