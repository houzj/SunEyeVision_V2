using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class Enumeration : NameValueItem
{
	public delegate void SelectChangedHandler();

	public ObservableCollection<object> EnumEntrys;

	public int CurValue;

	public int DefaultValue;

	public string EnumName;

	private DelegateCommand _SelectedChangedCommand;

	public virtual ObservableCollection<object> EnumEntrysA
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

	public virtual int CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			if (CurValue != value)
			{
				CurValue = value;
				if (Name == "Communicationmode" && OldValue != null)
				{
					SelectedChangedCmdExecute();
				}
				OnPropertyChanged("CurValueA");
				OnSelectChanged?.Invoke();
			}
		}
	}

	public int DefaultValueA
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
			return CurValueA.ToString();
		}
		set
		{
			if (!string.IsNullOrWhiteSpace(value))
			{
				CurValueA = int.Parse(value);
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
		set
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected Obj, but got Unknown
			_SelectedChangedCommand = (DelegateCommand)value;
		}
	}

	public event SelectChangedHandler OnSelectChanged;

	public void SelectedChangedCmdExecute()
	{
		if (!IsUnConnect() && OldValue != Value && SetParamUnit() >= 0)
		{
			OldValue = Value;
		}
	}

	public override void GetParamValue()
	{
		MyItemState = ItemState.Normal;
		try
		{
			if (!string.IsNullOrEmpty(EnumName))
			{
				EnumEntrys = (ObservableCollection<object>)Operation.GetPropertyValueByName(EnumName);
			}
			CurValue = (int)Operation.GetPropertyValueByName(Name);
		}
		catch (Exception ex)
		{
			MyItemState = ItemState.GetParamErro;
			OnGetValueCompleted(success: false);
			string lang = AppLocalizationService.GetLang("Lang_ParamGet");
			if (IsGetShowError)
			{
				HikMessageBox.Show(lang + ex.Message, MessageIcons.Error);
			}
		}
	}
}
