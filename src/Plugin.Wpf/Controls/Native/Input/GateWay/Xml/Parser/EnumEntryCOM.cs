using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

using System.IO.Ports;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class EnumEntryCOM : NameValueItem
{
	public ObservableCollection<object> EnumEntrys;

	public int CurValue;

	public int DefaultValue;

	public string EnumName;

	private string[] strComNameList = new string[0];

	private DelegateCommand _DropDownOpenedCommand;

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
			if (CurValueA > -1 && CurValueA < strComNameList.Length)
			{
				return strComNameList[CurValueA];
			}
			return CurValueA.ToString();
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return;
			}
			if (strComNameList.Length == 0)
			{
				GetAllLinuxCOM();
			}
			for (int i = 0; i < strComNameList.Length; i++)
			{
				if (strComNameList[i] == value)
				{
					CurValueA = i;
					return;
				}
			}
			if (int.TryParse(value, out var result))
			{
				CurValueA = result;
			}
		}
	}

	public ICommand DropDownOpenedCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_DropDownOpenedCommand == null)
			{
				_DropDownOpenedCommand = new DelegateCommand((Action)DropDownOpenedCommandExecute);
			}
			return (ICommand)_DropDownOpenedCommand;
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

	public void DropDownOpenedCommandExecute()
	{
		string oldDisplayName = null;
		ObservableCollection<object> enumEntrysA = EnumEntrysA;
		if (enumEntrysA != null && enumEntrysA.Count > 0)
		{
			oldDisplayName = EnumEntrysA.Cast<EnumEntry>().FirstOrDefault((EnumEntry e) => e.Value == CurValueA)?.DisplayName;
		}
		IEnumerable<EnumEntry> enumerable = GetAllLinuxCOM().Cast<EnumEntry>();
		EnumEntry enumEntry = enumerable.FirstOrDefault((EnumEntry e) => e.DisplayName == oldDisplayName);
		EnumEntrysA = new ObservableCollection<object>(enumerable);
		if (enumEntry != null)
		{
			CurValueA = enumEntry.Value;
		}
		else
		{
			CurValueA = 0;
		}
		OnPropertyChanged("CurValueA");
	}

	public void SelectedChangedCmdExecute()
	{
		if (!IsUnConnect() && OldValue != Value)
		{
			SetParamUnit();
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

	public ObservableCollection<object> GetAllLinuxCOM()
	{
		try
		{
			string text = "";
			int num = -1;
			byte[] array = new byte[1024];
			int pDataLen = 0;
			num = GatewaySdkManager.GW_PF_GetSerialList(array, array.Length, ref pDataLen);
			if (num == 0)
			{
				text = Encoding.UTF8.GetString(array, 0, pDataLen);
			}
			List<string> list = new List<string>();
			ObservableCollection<object> observableCollection = new ObservableCollection<object>();
			EnumEntry item = new EnumEntry
			{
				DisplayName = AppLocalizationService.GetLang("Lang_PlzChoose"),
				Value = 0
			};
			observableCollection.Add(item);
			list.Add(AppLocalizationService.GetLang("Lang_PlzChoose"));
			if (num != 0 || string.IsNullOrEmpty(text))
			{
				strComNameList = list.ToArray();
				return observableCollection;
			}
			string[] array2 = text.Split('\t');
			for (int i = 0; i < array2.Length; i++)
			{
				if (!string.IsNullOrEmpty(array2[i]))
				{
					EnumEntry item2 = new EnumEntry
					{
						DisplayName = array2[i],
						Value = i + 1
					};
					list.Add(array2[i]);
					observableCollection.Add(item2);
				}
			}
			strComNameList = list.ToArray();
			return observableCollection;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Debug(ex.Message);
			throw new Exception(ex.Message);
		}
	}

	public ObservableCollection<object> GetAllWindowsCOM()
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

	public EnumEntryCOM()
	{
		DropDownOpenedCommandExecute();
		CurValueA = 0;
	}
}
