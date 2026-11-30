using System.ComponentModel;

namespace Apps.Interface;

public interface IPropertyChanged : INotifyPropertyChanged
{
	void OnPropertyChanged(string name);
}
