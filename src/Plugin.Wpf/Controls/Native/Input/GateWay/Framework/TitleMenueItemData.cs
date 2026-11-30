using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Input;
using System.Xml;
using SunEyeVision.SourceCommon.GateWay.BaseXml;
using SunEyeVision.SourceCommon.GateWay.Data;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using Microsoft.Win32;
using SunEyeVision.SourceCommon.Mvvm.Commands;
using SunEyeVision.SourceCommon.Shell.Windows.Shell.Dialogs;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class TitleMenueItemData : MenueItemData
{
	public delegate void UpdateTitleBarDelegate();

	private static readonly TitleMenueItemData _Instance;

	private static bool isFirst;

	private static bool isNeedSave;

	private static string savePath;

	private static bool isLoad;

	private static bool isNew;

	private static bool isClose;

	public static bool IsGetParamComplete;

	public string methodName;

	private DelegateCommand itemClickCommand;

	private DelegateCommand _saveCommand;

	private static string langcur;

	public static TitleMenueItemData Instance => _Instance;

	public string MethodName => methodName;

	public ICommand ItemClickCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = itemClickCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)ItemClickCommandExecute);
				DelegateCommand val3 = val2;
				itemClickCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public ICommand SaveCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			DelegateCommand val = _saveCommand;
			if (val == null)
			{
				DelegateCommand val2 = new DelegateCommand((Action)SaveCmdExecute);
				DelegateCommand val3 = val2;
				_saveCommand = val2;
				val = val3;
			}
			return (ICommand)val;
		}
	}

	public event EventHandler LangPropertyChanged;

	public static event UpdateTitleBarDelegate UpdateTitleBarEvent;

	public override BaseNode Init(XmlNode node)
	{
		string text = BaseNode.defaultNameSpace;
		BaseNode.defaultNameSpace = "GateWayFramework";
		base.Init(node);
		BaseNode.defaultNameSpace = text;
		return this;
	}

	public TitleMenueItemData()
	{
		if (isFirst)
		{
			GatewaySdkManager.Instance.EventStatusEvent += EventStatusExecute;
			isFirst = false;
		}
	}

	static TitleMenueItemData()
	{
		isFirst = true;
		isNeedSave = false;
		isLoad = false;
		isNew = false;
		isClose = false;
		IsGetParamComplete = false;
		langcur = "";
		UpdateTitleBarEvent = null;
		_Instance = new TitleMenueItemData();
	}

	private void ItemClickCommandExecute()
	{
		if (IsEnabled)
		{
			Type type = GetType();
			try
			{
				type.GetMethod(MethodName).Invoke(this, null);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}
	}

	private void SaveCmdExecute()
	{
		SaveConfigure();
	}

	public bool NeedSave()
	{
		if (0 < CommunicationDeviceMgr.Instance.ItemsA.Count && GatewaySdkManager.Instance.ParamSeted)
		{
			return true;
		}
		return false;
	}

	public bool GWClose(ref bool isCancel)
	{
		if (0 < CommunicationDeviceMgr.Instance.ItemsA.Count && GatewaySdkManager.Instance.ParamSeted)
		{
			switch (HikMessageBox.Show("Lang_SolSave", "Lang_SolCurSave", MessageButtons.YesOrNoOrCancel, MessageIcons.Question))
			{
			case DialogResult.Yes:
				isClose = true;
				if (string.IsNullOrEmpty(savePath))
				{
					SaveAs();
				}
				else
				{
					SaveConfigure();
				}
				GatewaySdkManager.Instance.EventStatusEvent -= Instance.EventStatusExecute;
				CloseSolution();
				return true;
			case DialogResult.No:
				GatewaySdkManager.Instance.EventStatusEvent -= Instance.EventStatusExecute;
				CloseSolution();
				return true;
			default:
				isCancel = true;
				return false;
			}
		}
		GatewaySdkManager.Instance.EventStatusEvent -= Instance.EventStatusExecute;
		CloseSolution();
		return true;
	}

	public void NewConfigure()
	{
		if (0 < CommunicationDeviceMgr.Instance.ItemsA.Count && GatewaySdkManager.Instance.ParamSeted)
		{
			switch (HikMessageBox.Show("Lang_SolSave", "Lang_SolCurSave", MessageButtons.YesOrNoOrCancel, MessageIcons.Question))
			{
			case DialogResult.Yes:
				break;
			case DialogResult.No:
				CloseSolution();
				return;
			default:
				return;
			}
			if (string.IsNullOrEmpty(savePath))
			{
				SaveAs();
			}
			else
			{
				SaveConfigure();
			}
			CloseSolution();
			isNew = true;
		}
		CloseSolution();
		savePath = "";
	}

	public void SaveAs()
	{
		int num = 0;
		try
		{
			if (CommunicationDeviceMgr.Instance.ItemsA.Count == 0)
			{
				HikMessageBox.Show("Lang_SolSave", "Lang_Solnotspt", MessageIcons.Warning);
				return;
			}
			using FileSaveDialog fileSaveDialog = new FileSaveDialog
			{
				FileTypeFilters = new FileTypeFilterCollection
				{
					new FileTypeFilter("网关方案", ".gw")
				},
				RestoreDirectory = true,
				DefaultFileExtension = ".gw"
			};
			if (fileSaveDialog.Show() == FileDialogResult.Ok)
			{
				num = GatewaySdkManager.Instance.GW_AnotherSaveSolution(fileSaveDialog.ShellFile.Path);
				if (num != 0)
				{
					HikMessageBox.Show("保存配置失败! ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
					return;
				}
				savePath = fileSaveDialog.ShellFile.Path;
				GatewaySdkManager.Instance.ParamSeted = false;
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("SaveAs is exception," + ex.ToString());
			HikMessageBox.Show(ex.ToString());
		}
	}

	public void LoadConfigure()
	{
		if (0 < CommunicationDeviceMgr.Instance.ItemsA.Count && GatewaySdkManager.Instance.ParamSeted)
		{
			switch (HikMessageBox.Show("Lang_SolSave", "Lang_SolCurSave", MessageButtons.YesOrNoOrCancel, MessageIcons.Question))
			{
			case DialogResult.Yes:
				isLoad = true;
				if (string.IsNullOrEmpty(savePath))
				{
					SaveAs();
				}
				else
				{
					SaveConfigure();
				}
				isNeedSave = true;
				break;
			default:
				isNeedSave = true;
				break;
			case DialogResult.No:
				break;
			}
		}
		if (!isNeedSave)
		{
			OpenLoadFile();
		}
	}

	private int OpenLoadFile()
	{
		CloseSolution();
		int num = -1;
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "Solution Files (*.gw)|*.gw"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				string fileName = openFileDialog.FileName;
				num = GatewaySdkManager.Instance.GW_LoadSolution(fileName);
				if (num != 0)
				{
					LogHelper.objLog.Error(string.Format("LoadConfigure:SolutionPath:{0}", fileName, ErrorCodeInfo.GetErrorInfo(num)));
					HikMessageBox.Show("载入配置失败! ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
					return num;
				}
				savePath = fileName;
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("LoadConfigure is exception," + ex.ToString());
			HikMessageBox.Show(ex.ToString());
			return num;
		}
		return num;
	}

	public int CloseSolution()
	{
		int num = 0;
		try
		{
			num = GatewaySdkManager.Instance.GW_CloseSolution();
			if (num != 0)
			{
				return num;
			}
			CommunicationDeviceMgr.Instance.ItemsA.Clear();
			CommunicationDeviceMgr.Instance.CurCommDeviceA = null;
			ReceiveDataItemMgr.Instance.ItemsA.Clear();
			ReceiveDataItemMgr.Instance.CurEventItemA = null;
			SendDataItemMgr.Instance.ItemsA.Clear();
			SendDataItemMgr.Instance.CurEventItemA = null;
			HeartBeatMgr.Instance.ItemsA.Clear();
			HeartBeatMgr.BindDeviceItems.Clear();
		}
		catch (Exception ex)
		{
			num = -1;
			LogHelper.objLog.Error("LoadConfigure is exception," + ex.ToString());
			HikMessageBox.Show(ex.ToString());
		}
		return num;
	}

	public int CloseComm()
	{
		int result = 0;
		try
		{
			result = GatewaySdkManager.Instance.DeInitSDK();
			ClearAll();
			return result;
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("LoadConfigure is exception," + ex.ToString());
			return result;
		}
	}

	public void ClearAll()
	{
		IsGetParamComplete = false;
		CommunicationDeviceMgr.Instance.IsGetParamComplete = false;
		CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
		{
			CommunicationDeviceMgr.Instance.Dispose();
			CommunicationDeviceMgr.Instance.ItemsA?.Clear();
			CommunicationDeviceMgr.Instance.CurCommDeviceA = null;
			ReceiveDataItemMgr.Instance.ItemsA?.Clear();
			ReceiveDataItemMgr.Instance.CurEventItemA = null;
			SendDataItemMgr.Instance.ItemsA?.Clear();
			SendDataItemMgr.Instance.CurEventItemA = null;
			HeartBeatMgr.Instance.ItemsA?.Clear();
			HeartBeatMgr.BindDeviceItems?.Clear();
		});
	}

	public void SaveConfigure()
	{
		try
		{
			if (CommunicationDeviceMgr.Instance.ItemsA.Count == 0)
			{
				HikMessageBox.Show("Lang_SolSave", "Lang_Solnotspt", MessageIcons.Warning);
			}
			else if (!string.IsNullOrEmpty(savePath))
			{
				if (GatewaySdkManager.Instance.GW_SaveSolution(savePath) == 0)
				{
					GatewaySdkManager.Instance.ParamSeted = false;
				}
			}
			else
			{
				SaveAs();
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("SaveConfigure is exception," + ex.ToString());
			HikMessageBox.Show(ex.ToString());
		}
	}

	public int GetAllParams()
	{
		int num = -1;
		GatewaySdkDefine.GW_PF_MODULE_INFO[] ModuleInfoList = null;
		GatewaySdkDefine.EVENT_ID pstEventIdList = default;
		Dictionary<int, Dictionary<string, string>> RecvParamList = new Dictionary<int, Dictionary<string, string>>();
		GatewaySdkDefine.EVENT_ID pstEventIdList2 = default;
		Dictionary<int, Dictionary<string, string>> RecvParamList2 = new Dictionary<int, Dictionary<string, string>>();
		GatewaySdkDefine.EVENT_ID pstEventIdList3 = default;
		Dictionary<int, Dictionary<string, string>> HeartParamList = new Dictionary<int, Dictionary<string, string>>();
		num = GatewaySdkManager.Instance.GetAllModules(ref ModuleInfoList);
		if (num == 0)
		{
			if (ModuleInfoList != null)
			{
				CommunicationDeviceMgr.Instance.LoadModule(ModuleInfoList);
			}
			num = GatewaySdkManager.Instance.GetEventId(2, ref pstEventIdList);
		}
		if (num == 0)
		{
			if (pstEventIdList.nParamNum != 0)
			{
				GatewaySdkManager.Instance.GetEventParamType(pstEventIdList, 2, ref RecvParamList);
				ReceiveDataItemMgr.Instance.AddRecvEvent(RecvParamList);
			}
			num = GatewaySdkManager.Instance.GetEventId(3, ref pstEventIdList2);
		}
		if (num == 0)
		{
			if (pstEventIdList2.nParamNum != 0)
			{
				GatewaySdkManager.Instance.GetEventParamType(pstEventIdList2, 3, ref RecvParamList2);
				SendDataItemMgr.Instance.AddSendEvent(RecvParamList2);
			}
			num = GatewaySdkManager.Instance.GetEventId(4, ref pstEventIdList3);
		}
		if (num == 0 && pstEventIdList3.nParamNum != 0)
		{
			num = GatewaySdkManager.Instance.GetAllHeartParam(pstEventIdList3, ref HeartParamList);
			HeartBeatMgr.Instance.AddHeartItem(HeartParamList);
		}
		CommunicationDeviceMgr.Instance.AfterLoadOperation();
		IsGetParamComplete = true;
		CommunicationDeviceMgr.Instance.IsGetParamComplete = true;
		return num;
	}

	public void ResetParamFlag()
	{
		GatewaySdkManager.Instance.ParamSeted = false;
	}

	public void SetSystemParam()
	{
	}

	public void OnLangPropertyChanged()
	{
		if (LangPropertyChanged != null)
		{
			LangPropertyChanged(this, new EventArgs());
		}
	}

	public void ChSet()
	{
		if (!(langcur == "zh-cn"))
		{
			string text = "zh-cn";
			AppLocalizationService.CurLanguageDefine = CultureInfo.GetCultureInfo(text);
			AppLocalizationService.ChangeLanguage(text);
			(GetTopBaseNode() as TitleMenueItemData)?.OnLangPropertyChanged();
			ConfigurationHelper.SaveConfig("LangSet", text);
			langcur = "zh-cn";
			HeartBeatMgr.Instance.LangChanged(langcur);
		}
	}

	public void EnSet()
	{
		if (!(langcur == "en-us"))
		{
			string text = "en-us";
			AppLocalizationService.CurLanguageDefine = CultureInfo.GetCultureInfo(text);
			AppLocalizationService.ChangeLanguage(text);
			(GetTopBaseNode() as TitleMenueItemData)?.OnLangPropertyChanged();
			ConfigurationHelper.SaveConfig("LangSet", text);
			langcur = "en-us";
			HeartBeatMgr.Instance.LangChanged(langcur);
		}
	}

	public void UpdateTitleBar()
	{
		if (UpdateTitleBarEvent != null)
		{
			UpdateTitleBarEvent();
		}
	}

	public void SetMsgShow(bool isShowMsg)
	{
		CommunicationDeviceMgr.IsShowMsg = isShowMsg;
		if (!isShowMsg)
		{
			return;
		}
		foreach (object item in CommunicationDeviceMgr.Instance.ItemsA)
		{
			if (!(item is CommunicationDevice communicationDevice))
			{
				continue;
			}
			communicationDevice.UpdateShowText();
			if (communicationDevice.EnumEntrysA.Count <= 0)
			{
				continue;
			}
			foreach (CommunicationAddress item2 in communicationDevice.EnumEntrysA)
			{
				item2.UpdateShowText();
			}
		}
	}

	public void SelectVersion()
	{
	}

	private void EventStatusExecute(int nEventType, object eventParam)
	{
		try
		{
			if (nEventType <= 0 || eventParam == null)
			{
				return;
			}
			if (1 == nEventType || 2 == nEventType)
			{
				int nModuleId = ((GatewaySdkDefine.EVENT_STATUS)eventParam).nModuleId;
				if (nModuleId < 0)
				{
					return;
				}
				bool isConnect = ((1 == nEventType) ? true : false);
				CommunicationDeviceMgr.Instance.ExcuteConnect(nModuleId, isConnect);
			}
			if (3 == nEventType)
			{
				GatewaySdkManager.Instance.bLoadFinished = false;
			}
			if (4 == nEventType)
			{
				GatewaySdkManager.Instance.bLoadFinished = true;
				if (((GatewaySdkDefine.EVENT_STATUS)eventParam).stLoadParam.nErrCode == 0)
				{
					int num = -1;
					if (GetAllParams() == 0)
					{
						HikMessageBox.Show("加载成功！", MessageButtons.Normal, MessageIcons.Ok);
						GatewaySdkManager.Instance.ParamSeted = false;
					}
					else
					{
						HikMessageBox.Show("加载失败！", MessageButtons.Normal, MessageIcons.Error);
					}
				}
				else
				{
					HikMessageBox.Show("加载失败！ErrorCode:" + ((GatewaySdkDefine.EVENT_STATUS)eventParam).stLoadParam.nErrCode, MessageButtons.Normal, MessageIcons.Error);
				}
			}
			if (5 == nEventType)
			{
				GatewaySdkManager.Instance.bSaveFinished = false;
			}
			else if (6 == nEventType)
			{
				GatewaySdkManager.Instance.ParamSeted = false;
				GatewaySdkManager.Instance.bSaveFinished = true;
				if (!isClose)
				{
					if (((GatewaySdkDefine.EVENT_STATUS)eventParam).stSaveParam.nErrCode == 0)
					{
						HikMessageBox.Show("保存成功！", MessageButtons.Normal, MessageIcons.Ok);
						if (isLoad)
						{
							CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
							{
								OpenLoadFile();
							});
							isLoad = false;
							isNeedSave = false;
						}
						if (isNew)
						{
							CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
							{
								CloseSolution();
								savePath = "";
							});
							isNew = false;
						}
					}
					else
					{
						HikMessageBox.Show("保存失败！ErrorCode:" + ((GatewaySdkDefine.EVENT_STATUS)eventParam).stSaveParam.nErrCode, MessageButtons.Normal, MessageIcons.Error);
					}
				}
			}
			_ = 7;
			if (8 != nEventType && 15 == nEventType)
			{
				CommunicationDeviceMgr.Instance.UpdateClientStatus(eventParam);
			}
		}
		catch (Exception ex)
		{
			LogHelper.objLog.Error("EventStatusExecute is error," + ex.ToString());
		}
	}
}
