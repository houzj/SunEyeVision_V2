using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;

public class EnumEntryLight : NameValueItem
{
	public ObservableCollection<object> EnumEntrys;

	public int CurValue;

	public int DefaultValue;

	public string EnumName;

	private DelegateCommand<object> _RefreshOpenedCommand;

	private DelegateCommand _SelectedChangedCommand;

	private string[] strLightNameList = new string[0];

	public ObservableCollection<object> EnumEntrysA
	{
		get
		{
			return EnumEntrys;
		}
		set
		{
			SetProperty(ref EnumEntrys, value, "EnumEntrysA");
		}
	}

	public int CurValueA
	{
		get
		{
			return CurValue;
		}
		set
		{
			SetProperty(ref CurValue, value, "CurValueA");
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
			SetProperty(ref DefaultValue, value, "DefaultValueA");
		}
	}

	public DelegateCommand<object> RefreshCommand
	{
		get
		{
			if (_RefreshOpenedCommand == null)
			{
				_RefreshOpenedCommand = new DelegateCommand<object>((Action<object>)RefreshCommandExecute);
			}
			return _RefreshOpenedCommand;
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

	public override string Value
	{
		get
		{
			if (CurValueA > -1 && CurValueA < strLightNameList.Length)
			{
				return strLightNameList[CurValueA];
			}
			return CurValueA.ToString();
		}
		set
		{
			if (string.IsNullOrWhiteSpace(value))
			{
				return;
			}
			for (int i = 0; i < strLightNameList.Length; i++)
			{
				if (strLightNameList[i] == value)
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

	private void RefreshCommandExecute(object args)
	{
		bool bSync = bool.Parse(args.ToString());
		string oldDisplayName = null;
		ObservableCollection<object> enumEntrysA = EnumEntrysA;
		if (enumEntrysA != null && enumEntrysA.Count > 0)
		{
			oldDisplayName = EnumEntrysA.Cast<EnumEntry>().FirstOrDefault((EnumEntry e) => e.Value == CurValueA)?.DisplayName;
		}
		IEnumerable<EnumEntry> enumerable = GetAllLinuxLight(bSync).Cast<EnumEntry>();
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

	private ObservableCollection<object> GetAllLinuxLight(bool bSync = true)
	{
		try
		{
			string text = "";
			int num = -1;
			byte[] array = new byte[1024];
			int pDataLen = 0;
			num = GatewaySdkManager.GW_PF_GetGeneralLightList(bSync, array, array.Length, ref pDataLen);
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
				CurValueA = 0;
				strLightNameList = list.ToArray();
				return observableCollection;
			}
			string[] array2 = text.Split(';');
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
			strLightNameList = list.ToArray();
			return observableCollection;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error(ex.Message + "\r\n" + ex.Message);
		}
		return new ObservableCollection<object>();
	}

	public EnumEntryLight()
	{
		RefreshCommandExecute(false);
		CurValueA = 0;
	}
}
