using System.ComponentModel;

namespace GatwWay.Interface;

public interface IPropertyChanged : INotifyPropertyChanged
{
	void OnPropertyChanged(string name);
}
