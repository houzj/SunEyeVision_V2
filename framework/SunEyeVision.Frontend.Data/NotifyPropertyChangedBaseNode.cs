using System.ComponentModel;
using SunEyeVision.Frontend.Interface;
using SunEyeVision.Xml;

namespace SunEyeVision.Frontend.Data;

public class NotifyPropertyChangedBaseNode : BaseNode, INotifyPropertyChanged, IPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
