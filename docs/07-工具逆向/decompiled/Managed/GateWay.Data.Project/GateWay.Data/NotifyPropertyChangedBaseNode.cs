using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using GateWay.Base.Xml;
using GatwWay.Interface;

namespace GateWay.Data;

public class NotifyPropertyChangedBaseNode : BaseNode, INotifyPropertyChanged, IPropertyChanged
{
	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	protected void SetProperty<T>(ref T prop, T value, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(prop, value))
		{
			prop = value;
			OnPropertyChanged(propertyName);
		}
	}
}
