using System.ComponentModel;

namespace SunEyeVision.GateWay.Data;

public class NotifyPropertyChangedBase : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
