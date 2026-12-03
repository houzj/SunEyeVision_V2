using System.ComponentModel;
using SunEyeVision.Core;

namespace SunEyeVision.Frontend.Base;

public class ModuleTagInfoProxy : INotifyPropertyChanged
{
	private bool _configAvailable;

	public SevModule ModuleTagInfo;

	private string _display;

	private string _group;

	public bool IsGlobal { get; set; }

	public bool ConfigAvailable
	{
		get
		{
			return _configAvailable;
		}
		set
		{
			if (_configAvailable != value)
			{
				_configAvailable = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("ConfigAvailable"));
				}
			}
		}
	}

	public string DisplayName
	{
		get
		{
			return _display;
		}
		set
		{
			if (!(_display == value))
			{
				_display = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("DisplayName"));
				}
			}
		}
	}

	public string Group
	{
		get
		{
			return _group;
		}
		set
		{
			if (!(_group == value))
			{
				_group = value;
				if (PropertyChanged != null)
				{
					PropertyChanged(this, new PropertyChangedEventArgs("Group"));
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ModuleTagInfoProxy(SevModule module)
	{
		ModuleTagInfo = module;
		DisplayName = module.FullName;
		ConfigAvailable = module.ConfigAvailable;
	}
}
