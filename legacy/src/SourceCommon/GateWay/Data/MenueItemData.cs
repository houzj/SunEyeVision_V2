using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.SourceCommon.GateWay.Data;

public class MenueItemData : BaseNode, INotifyPropertyChanged
{
	public string name;

	public bool isEnabled;

	public List<MenueItemData> menuItems;

	public string Name => name;

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			if (isEnabled != value)
			{
				isEnabled = value;
				OnPropertyChanged("IsEnabled");
			}
		}
	}

	public IList MenuItems => menuItems;

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
