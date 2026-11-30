using System;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

using System.IO.Ports;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class EnumEntryAdr : NameValueItem
{
	public delegate void ValueChangedHandler(int value, int oldValue, BaseNode node);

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
			if (string.IsNullOrEmpty(OldValue))
			{
				OldValue = CurValue.ToString();
			}
			return CurValue;
		}
		set
		{
			if (CurValue != value)
			{
				CurValue = value;
				OnPropertyChanged("CurValueA");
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

	public event ValueChangedHandler OnValueChanged;

	public new void OnPropertyChanged(string proName)
	{
		base.OnPropertyChanged(proName);
	}

	public void SelectedChangedCmdExecute()
	{
		if (!IsUnConnect())
		{
			int oldValue = 0;
			if (OldValue != null)
			{
				oldValue = int.Parse(OldValue);
			}
			if (OldValue != Value && SetParamUnit() >= 0)
			{
				OnValueChanged?.Invoke(CurValueA, oldValue, GetParentNode() as BaseNode);
				OldValue = Value;
			}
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

	public ObservableCollection<object> GetAllCOM()
	{
		try
		{
			string[] portNames = SerialPort.GetPortNames();
			int num = portNames.Count();
			ObservableCollection<object> observableCollection = new ObservableCollection<object>();
			EnumEntry item = new EnumEntry
			{
				DisplayName = AppLocalizationService.GetLang("Lang_PlzChoose"),
				Value = 0
			};
			observableCollection.Add(item);
			for (int i = 0; i < num; i++)
			{
				if (portNames[i].ToUpper().Contains("COM"))
				{
					EnumEntry item2 = new EnumEntry
					{
						DisplayName = portNames[i],
						Value = Convert.ToInt32(portNames[i].Remove(0, 3))
					};
					observableCollection.Add(item2);
				}
			}
			return observableCollection;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Debug(ex.Message);
			throw new Exception(ex.Message);
		}
	}
}
