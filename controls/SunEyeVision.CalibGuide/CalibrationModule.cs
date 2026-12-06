using System;
using System.Windows.Input;
using SunEyeVision.XmlParser.ParamTab;
using Mvvm.Commands;

namespace SunEyeVision.CalibGuide;

public class CalibrationModule : NameValueItem
{
	public delegate void ModuleChangedHandler(CalibrationModule calibrationModule, string operation);

	public int _Index = -1;

	public string _ModuleDir;

	public string _ModuleName;

	public int _ModuleId = -1;

	public bool _UpEnable;

	public bool _DownEnable;

	public string _ModuleDisplayName;

	private DelegateCommand _DeleteCommand = null;

	private DelegateCommand _OpenConfigWindowCommand = null;

	private DelegateCommand _MoveUpCommand = null;

	private DelegateCommand _MoveDownCommand = null;

	public int Index
	{
		get
		{
			return _Index;
		}
		set
		{
			if (_Index != value)
			{
				_Index = value;
				OnPropertyChanged("Index");
			}
		}
	}

	public string ModuleDir
	{
		get
		{
			return _ModuleDir;
		}
		set
		{
			if (_ModuleDir != value)
			{
				_ModuleDir = value;
				OnPropertyChanged("ModuleDir");
			}
		}
	}

	public string ModuleName
	{
		get
		{
			return _ModuleName;
		}
		set
		{
			if (_ModuleName != value)
			{
				_ModuleName = value;
				OnPropertyChanged("ModuleName");
			}
		}
	}

	public int ModuleId
	{
		get
		{
			return _ModuleId;
		}
		set
		{
			if (_ModuleId != value)
			{
				_ModuleId = value;
				OnPropertyChanged("ModuleId");
			}
		}
	}

	public bool UpEnable
	{
		get
		{
			return _UpEnable;
		}
		set
		{
			if (_UpEnable != value)
			{
				_UpEnable = value;
				OnPropertyChanged("UpEnable");
			}
		}
	}

	public bool DownEnable
	{
		get
		{
			return _DownEnable;
		}
		set
		{
			if (_DownEnable != value)
			{
				_DownEnable = value;
				OnPropertyChanged("DownEnable");
			}
		}
	}

	public string ModuleDisplayName
	{
		get
		{
			return _ModuleDisplayName;
		}
		set
		{
			if (_ModuleDisplayName != value)
			{
				_ModuleDisplayName = value;
				OnPropertyChanged("ModuleDisplayName");
			}
		}
	}

	public string ModuleLogo
	{
		get
		{
			if (string.IsNullOrEmpty(ModuleDir) || string.IsNullOrEmpty(ModuleName))
			{
				return null;
			}
			return $"{ModuleDir}\\{ModuleName}_NormalLogo.png";
		}
	}

	public ICommand DeleteCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_DeleteCommand == null)
			{
				_DeleteCommand = new DelegateCommand((Action)DeleteCommandExcute);
			}
			return (ICommand)_DeleteCommand;
		}
	}

	public ICommand OpenConfigWindowCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_OpenConfigWindowCommand == null)
			{
				_OpenConfigWindowCommand = new DelegateCommand((Action)OpenConfigWindow);
			}
			return (ICommand)_OpenConfigWindowCommand;
		}
	}

	public ICommand MoveUpCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_MoveUpCommand == null)
			{
				_MoveUpCommand = new DelegateCommand((Action)MoveUpCommandExcute);
			}
			return (ICommand)_MoveUpCommand;
		}
	}

	public ICommand MoveDownCommand
	{
		get
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			if (_MoveDownCommand == null)
			{
				_MoveDownCommand = new DelegateCommand((Action)MoveDownCommandExcute);
			}
			return (ICommand)_MoveDownCommand;
		}
	}

	public event ModuleChangedHandler ModuleChanged;

	private void DeleteCommandExcute()
	{
		ModuleChanged?.Invoke(this, "DeleteModule");
	}

	private void OpenConfigWindow()
	{
		ModuleChanged?.Invoke(this, "OpenConfigWindow");
	}

	private void MoveUpCommandExcute()
	{
		ModuleChanged?.Invoke(this, "MoveUp");
	}

	private void MoveDownCommandExcute()
	{
		ModuleChanged?.Invoke(this, "MoveDown");
	}
}
