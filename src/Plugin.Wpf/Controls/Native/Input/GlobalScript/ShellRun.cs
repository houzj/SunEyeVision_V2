using System.Collections.Generic;
using System.ComponentModel;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GlobalScript;

public class ShellRun : INotifyPropertyChanged
{
	private string targetValue;

	private bool isPasswordEnabled = false;

	private bool _isCsharp = false;

	public string TargetValue
	{
		get
		{
			return targetValue;
		}
		set
		{
			targetValue = value;
			OnPropertyChanged("TargetValue");
		}
	}

	public bool IsPasswordEnabled
	{
		get
		{
			return isPasswordEnabled;
		}
		set
		{
			isPasswordEnabled = value;
			OnPropertyChanged("IsPasswordEnabled");
			OnPropertyChanged("IsPasswordUnEnabled");
		}
	}

	public bool IsPasswordUnEnabled
	{
		get
		{
			return !isPasswordEnabled;
		}
		set
		{
			isPasswordEnabled = !value;
			OnPropertyChanged("IsPasswordUnEnabled");
			OnPropertyChanged("IsPasswordEnabled");
		}
	}

	public bool IsCsharp
	{
		get
		{
			return _isCsharp;
		}
		set
		{
			if (_isCsharp != value)
			{
				_isCsharp = value;
				OnPropertyChanged("IsCsharp");
				OnPropertyChanged("IsPython");
			}
		}
	}

	public bool IsPython => !IsCsharp;

	public string CodeFileName { get; set; }

	public string Password { get; set; }

	public bool IsShowPassword { get; set; }

	public List<ShellRefrences> RefrencesList { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public void Clear()
	{
		TargetValue = "";
		IsPasswordEnabled = false;
		CodeFileName = "";
		Password = "";
		IsShowPassword = false;
	}
}
