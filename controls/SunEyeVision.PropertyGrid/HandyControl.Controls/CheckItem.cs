using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SunEyeVision.PropertyGrid.Controls;

public class CheckItem : INotifyPropertyChanged
{
	private string _value;

	private bool _bIsSelected;

	public string ValueA
	{
		get
		{
			return _value;
		}
		set
		{
			SetFieldCallerMember(ref _value, value, "ValueA");
		}
	}

	public bool IsSelectedA
	{
		get
		{
			return _bIsSelected;
		}
		set
		{
			SetFieldCallerMember(ref _bIsSelected, value, "IsSelectedA");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string propName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
	}

	public bool SetFieldCallerMember<T>(ref T field, T value, [CallerMemberName] string propName = "")
	{
		bool result = false;
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			OnPropertyChanged(propName);
			result = true;
		}
		return result;
	}

	public CheckItem(string value, bool bIsSelected)
	{
		ValueA = value;
		IsSelectedA = bIsSelected;
	}

	public override string ToString()
	{
		return ValueA;
	}
}
