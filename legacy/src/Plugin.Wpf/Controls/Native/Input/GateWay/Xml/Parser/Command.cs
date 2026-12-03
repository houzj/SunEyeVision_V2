using System;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class Command : NameValueItem
{
	public string CurValue;

	public string DefaultValue;

	public Setter CommandSetter;

	private DelegateCommand _ClickCommand;

	public Setter CommandSetterA
	{
		get
		{
			return CommandSetter;
		}
		set
		{
			CommandSetter = value;
			OnPropertyChanged("CommandSetterA");
		}
	}

	public string CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			CurValue = value;
			OnPropertyChanged("CurValueA");
		}
	}

	public string DefaultValueA
	{
		get
		{
			return DefaultValue;
		}
		set
		{
			DefaultValue = value;
			OnPropertyChanged("DefaultValueA");
		}
	}

	public override string Value
	{
		get
		{
			return CurValue;
		}
		set
		{
			CurValue = value;
		}
	}

	public override bool NeedInit => false;

	public virtual ICommand ClickCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_ClickCommand == null)
			{
				_ClickCommand = new DelegateCommand((Action)ClickCommandCmdExecute);
			}
			return (ICommand)_ClickCommand;
		}
	}

	private void ClickCommandCmdExecute()
	{
		if (CommandSetter != null)
		{
			if (CommandSetter.Operation == null)
			{
				CommandSetter.CreatOperateInstance();
			}
			if (CommandSetter.Operation != null)
			{
				CommandSetter.Operate(null);
			}
		}
		SetParamUnit();
	}

	public override int GetParamUnit()
	{
		return 0;
	}
}
