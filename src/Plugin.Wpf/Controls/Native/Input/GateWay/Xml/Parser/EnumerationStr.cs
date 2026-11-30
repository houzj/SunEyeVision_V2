using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class EnumerationStr : NameValueItem
{
	public delegate void SelectedChangedHandler(object sender, EventArgs e);

	public ObservableCollection<object> EnumEntrys;

	public string CurValue;

	public string DefaultValue;

	private DelegateCommand _SelectedChangedCommand;

	public override string DisplayType
	{
		get
		{
			return "Enumeration";
		}
		set
		{
		}
	}

	public ObservableCollection<object> EnumEntrysA
	{
		get
		{
			return EnumEntrys;
		}
		set
		{
			if (EnumEntrys != value)
			{
				EnumEntrys = value;
				OnPropertyChanged("EnumEntrysA");
			}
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
			if (CurValue != value)
			{
				if (value == null)
				{
					CurValue = "";
				}
				else
				{
					CurValue = value;
				}
				OnPropertyChanged("CurValueA");
			}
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

	public new string AlgorithmIndexA
	{
		get
		{
			return AlgorithmIndex;
		}
		set
		{
			AlgorithmIndex = value;
			OnPropertyChanged("AlgorithmIndexA");
		}
	}

	public override string Value
	{
		get
		{
			return CurValueA?.ToString();
		}
		set
		{
			if (!string.IsNullOrWhiteSpace(value))
			{
				CurValueA = value;
			}
		}
	}

	public ICommand SelectedChangedCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_SelectedChangedCommand == null)
			{
				_SelectedChangedCommand = new DelegateCommand((Action)SelectedChangedCmdExecute);
			}
			return (ICommand)_SelectedChangedCommand;
		}
	}

	public event SelectedChangedHandler OnSelectedChanged;

	public void SelectedChangedCmdExecute()
	{
		if (!IsUnConnect())
		{
			if (OldValue != Value)
			{
				SetParamUnit();
				OldValue = Value;
			}
			if (OnSelectedChanged != null)
			{
				EventArgs e = new EventArgs();
				OnSelectedChanged(this, e);
			}
		}
	}
}
