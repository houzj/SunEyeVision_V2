using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using SunEyeVision.SourceCommon.Xml;

namespace SunEyeVision.SourceCommon.Data;

public class MenueItemData : BaseNode, INotifyPropertyChanged
{
	public string name;

	public bool isEnabled;

	public bool isShowSeparator;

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

	public bool IsShowSeparator
	{
		get
		{
			return isShowSeparator;
		}
		set
		{
			if (isShowSeparator != value)
			{
				isShowSeparator = value;
				OnPropertyChanged("IsShowSeparator");
			}
		}
	}

	public IList MenuItems
	{
		get
		{
			if (menuItems == null)
			{
				return menuItems;
			}
			List<MenueItemData> list = new List<MenueItemData>();
			foreach (MenueItemData menuItem in menuItems)
			{
				list.Add(menuItem);
				if (menuItem.isShowSeparator)
				{
					list.Add(new MenueItemData());
				}
			}
			return list;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}
}
