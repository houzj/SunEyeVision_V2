using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class HeartBeatMgr : GwModule
{
	public static ObservableCollection<string> BindDeviceItems;

	private static readonly HeartBeatMgr instance;

	public ObservableCollection<HeartParams> Items = new ObservableCollection<HeartParams>();

	private DelegateCommand<ScrollViewer> _AddCommand;

	public static HeartBeatMgr Instance => instance;

	public ObservableCollection<HeartParams> ItemsA
	{
		get
		{
			return Items;
		}
		set
		{
			Items = value;
			OnPropertyChanged("ItemsA");
		}
	}

	public ICommand AddCommand
	{
		get
		{
			if (_AddCommand == null)
			{
				_AddCommand = new DelegateCommand<ScrollViewer>((Action<ScrollViewer>)AddCmdExecute);
			}
			return (ICommand)_AddCommand;
		}
	}

	static HeartBeatMgr()
	{
		BindDeviceItems = new ObservableCollection<string>();
		instance = null;
		instance = new HeartBeatMgr();
	}

	private void AddCmdExecute(ScrollViewer scrollViewer)
	{
		if (Items.Count >= CommunicationDeviceMgr.Instance.MaxDevCount)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + CommunicationDeviceMgr.Instance.MaxDevCount, MessageButtons.Normal, MessageIcons.Warning);
			return;
		}
		try
		{
			int nHeartId = -1;
			int num = NativeMethods.GW_PF_AddHeart(ref nHeartId);
			if (num == 0)
			{
				HeartParams heartParams = new HeartParams
				{
					HeartID = nHeartId,
					IndexA = ItemsA.Count + 1,
					HeartTypeA = AppLocalizationService.GetLang("SingleData"),
					IsSingleData = true,
					IsDoubleData = false,
					IsEnable = false
				};
				heartParams.DeviceSelectorA.CurValueA = "";
				ItemsA.Add(heartParams);
				heartParams.SetHeartInfo();
			}
			else
			{
				HikMessageBox.Show("添加心跳失败,ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("添加心跳失败,异常信息:" + ex.ToString());
		}
		finally
		{
			scrollViewer?.ScrollToEnd();
		}
	}

	public void ChangeBindDevice(string deviceName, bool isDelete, string changeName = null, bool hasAddress = false)
	{
		if (BindDeviceItems.Contains(deviceName))
		{
			HeartParams heartParams = ItemsA?.FirstOrDefault((HeartParams p) => p.DeviceSelectorA.CurValueA == deviceName);
			if (heartParams != null)
			{
				heartParams.DeleteRelation(deviceName);
				if (isDelete)
				{
					heartParams.CurDeviceID = -1;
					heartParams.CurAddressId = -1;
					heartParams.DeviceSelectorA.CurValueA = "";
					heartParams.IsEnable = false;
				}
				else
				{
					heartParams.DeviceSelectorA.CurValueA = changeName;
				}
			}
		}
		else
		{
			if (!hasAddress)
			{
				return;
			}
			List<string> tempList = new List<string>();
			foreach (string bindDeviceItem in BindDeviceItems)
			{
				if (bindDeviceItem.Contains(deviceName))
				{
					tempList.Add(bindDeviceItem);
				}
			}
			int i = 0;
			while (i < tempList.Count)
			{
				HeartParams heartParams2 = ItemsA?.FirstOrDefault((HeartParams p) => p.DeviceSelectorA.CurValueA == tempList[i]);
				if (heartParams2 != null)
				{
					heartParams2.DeleteRelation(tempList[i]);
					if (isDelete)
					{
						heartParams2.CurDeviceID = -1;
						heartParams2.CurAddressId = -1;
						heartParams2.DeviceSelectorA.CurValueA = "";
						heartParams2.IsEnable = false;
					}
					else
					{
						int length = deviceName.Length;
						string text = heartParams2.DeviceSelectorA.CurValueA.Substring(length + 1, heartParams2.DeviceSelectorA.CurValueA.Length - length - 1);
						heartParams2.DeviceSelectorA.CurValueA = changeName + "-" + text;
					}
				}
				int num = i + 1;
				i = num;
			}
		}
	}

	public void ChangeBindAddress(string deviceName, string addressName, bool isDelete, string changeName = null)
	{
		string DisplayNameA = deviceName + "-" + addressName;
		if (!BindDeviceItems.Contains(DisplayNameA) || !(DisplayNameA != deviceName + "-" + changeName))
		{
			return;
		}
		HeartParams heartParams = ItemsA?.FirstOrDefault((HeartParams p) => p.DeviceSelectorA.CurValueA == DisplayNameA);
		if (heartParams != null)
		{
			heartParams.DeleteRelation(DisplayNameA);
			if (isDelete)
			{
				heartParams.CurAddressId = -1;
				heartParams.CurDeviceID = -1;
				heartParams.DeviceSelectorA.CurValueA = "";
				heartParams.IsEnable = false;
			}
			else
			{
				heartParams.DeviceSelectorA.CurValueA = deviceName + "-" + changeName;
			}
		}
	}

	public void AddHeartItem(Dictionary<int, Dictionary<string, string>> HeartInfoList)
	{
		if (HeartInfoList.Count <= 0)
		{
			return;
		}
		int num = 1;
		foreach (int key in HeartInfoList.Keys)
		{
			bool flag = false;
			HeartParams heartObject = new HeartParams();
			heartObject.HeartID = key;
			heartObject.IndexA = num;
			num++;
			int tempId = -1;
			int.TryParse(HeartInfoList[key]["SelectDeviceID"], out tempId);
			object obj = CommunicationDeviceMgr.Instance.ItemsA.FirstOrDefault((object p) => (p as CommunicationDevice).nNodeID == tempId);
			if (tempId > 0 && obj != null)
			{
				heartObject.CurDeviceID = tempId;
				int tempAddressId = -1;
				if (int.TryParse(HeartInfoList[key]["SelectAddressID"], out tempAddressId) && tempAddressId > 0)
				{
					heartObject.CurAddressId = tempAddressId;
					CommunicationAddress communicationAddress = (obj as CommunicationDevice).EnumEntrysA.FirstOrDefault((CommunicationAddress p) => p.nNodeID == tempAddressId);
					heartObject.DeviceSelectorA.CurValueA = communicationAddress.DisplayNameB;
				}
				else
				{
					heartObject.DeviceSelectorA.CurValueA = (obj as CommunicationDevice).DisplayNameA;
				}
				if (OnlyInt((obj as CommunicationDevice).ModuleName))
				{
					flag = true;
				}
			}
			else
			{
				heartObject.DeviceSelectorA.CurValueA = "";
			}
			if (flag)
			{
				heartObject.HeartStrValue.CurValueA = HeartInfoList[key]["Int0"];
				heartObject.HeartStrValue.OldValue = HeartInfoList[key]["Int0"];
				heartObject.HeartStrValueA.CurValueA = HeartInfoList[key]["Int0"];
				heartObject.HeartStrValueA.OldValue = HeartInfoList[key]["Int0"];
			}
			else
			{
				heartObject.HeartStrValue.CurValueA = HeartInfoList[key]["String0"];
				heartObject.HeartStrValueA.CurValueA = HeartInfoList[key]["String0"];
			}
			if (HeartInfoList[key]["HeartType"] == "1")
			{
				heartObject.HeartTypeA = AppLocalizationService.GetLang("SingleData");
				heartObject.IsSingleData = true;
				heartObject.IsDoubleData = false;
			}
			else if (HeartInfoList[key]["HeartType"] == "2")
			{
				heartObject.HeartTypeA = AppLocalizationService.GetLang("MultiData");
				heartObject.IsDoubleData = true;
				heartObject.IsSingleData = false;
				if (flag)
				{
					heartObject.HeartStrValueB.CurValueA = HeartInfoList[key]["Int1"];
					heartObject.HeartStrValueB.OldValue = HeartInfoList[key]["Int1"];
				}
				else
				{
					heartObject.HeartStrValueB.CurValueA = HeartInfoList[key]["String1"];
				}
			}
			int result = -1;
			if (int.TryParse(HeartInfoList[key]["Interval"], out result) && result >= 0)
			{
				heartObject.TimeInterval.CurValueA = result;
			}
			heartObject.IsEnable = !(HeartInfoList[key]["Enable"] == "0");
			CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
			{
				Instance.Items.Add(heartObject);
			});
		}
	}

	public void LangChanged(string langName)
	{
		foreach (HeartParams item in ItemsA)
		{
			bool num = item.HeartTypeA == "单数据" || item.HeartTypeA == "Single Data";
			string curValueA = "";
			string curValueA2 = "";
			string curValueA3 = "";
			if (num)
			{
				curValueA = item.HeartStrValue.CurValueA;
			}
			else
			{
				curValueA2 = item.HeartStrValueA.CurValueA;
				curValueA3 = item.HeartStrValueB.CurValueA;
			}
			item.SelectHeartTypes = new List<string>
			{
				AppLocalizationService.GetLang("SingleData"),
				AppLocalizationService.GetLang("MultiData")
			};
			if (item.CurDeviceID < 0)
			{
				item.DeviceSelectorA.CurValueA = "";
			}
			if (num)
			{
				item.HeartTypeA = AppLocalizationService.GetLang("SingleData");
				item.HeartStrValue.CurValueA = curValueA;
			}
			else
			{
				item.HeartTypeA = AppLocalizationService.GetLang("MultiData");
				item.HeartStrValueA.CurValueA = curValueA2;
				item.HeartStrValueB.CurValueA = curValueA3;
			}
		}
	}

	public bool OnlyInt(string moduleName)
	{
		string path = CommunicationDeviceMgr.Instance.strDllName + "\\Module\\" + moduleName + "\\" + moduleName + "AddressParam.xml";
		string path2 = CommunicationDeviceMgr.Instance.strDllName + "\\GateWay\\Module\\" + moduleName + "\\" + moduleName + "AddressParam.xml";
		if (!File.Exists(path))
		{
			return File.Exists(path2);
		}
		return true;
	}
}
