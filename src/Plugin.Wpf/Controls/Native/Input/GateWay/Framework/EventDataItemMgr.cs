using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Windows.Input;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;
using SunEyeVision.SourceCommon.Mvvm.Commands;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class EventDataItemMgr : GwModule
{
	public ObservableCollection<object> Items;

	private object _selectedItem;

	private object CurEventItem;

	private bool isNull = true;

	private DelegateCommand _AddCommand;

	private bool _isReceiveVisiable;

	private bool _isSendVisiable;

	private int _selectedEventIndex = -1;

	private const int MaxItemCount = 990;

	private DelegateCommand<object> _selectedChangedCommand;

	private DelegateCommand _deleteDeviceCommand;

	private DelegateCommand _ModifyDeviceCommand;

	public ObservableCollection<object> ItemsA
	{
		get
		{
			if (Items == null)
			{
				Items = new ObservableCollection<object>();
				Items.CollectionChanged += Items_CollectionChanged;
			}
			return Items;
		}
		set
		{
			Items = value;
			OnPropertyChanged("ItemsA");
		}
	}

	public object SelectedItem
	{
		get
		{
			return _selectedItem;
		}
		set
		{
			if (value != _selectedItem)
			{
				_selectedItem = value;
				OnPropertyChanged("SelectedItem");
			}
		}
	}

	public object CurEventItemA
	{
		get
		{
			return CurEventItem;
		}
		set
		{
			CurEventItem = value;
			IsNull = CurEventItemA == null;
			OnPropertyChanged("CurEventItemA");
		}
	}

	public bool IsNull
	{
		get
		{
			return isNull;
		}
		set
		{
			isNull = value;
			OnPropertyChanged("IsNull");
		}
	}

	public int EventType { get; set; }

	public ICommand AddCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_AddCommand == null)
			{
				_AddCommand = new DelegateCommand((Action)AddCmdExecute);
			}
			return (ICommand)_AddCommand;
		}
	}

	public bool IsReceiveVisiable
	{
		get
		{
			return _isReceiveVisiable;
		}
		set
		{
			if (value != _isReceiveVisiable)
			{
				_isReceiveVisiable = value;
				OnPropertyChanged("IsReceiveVisiable");
			}
		}
	}

	public bool IsSendVisiable
	{
		get
		{
			return _isSendVisiable;
		}
		set
		{
			if (value != _isSendVisiable)
			{
				_isSendVisiable = value;
				OnPropertyChanged("IsSendVisiable");
			}
		}
	}

	public int SelectedEventIndex
	{
		get
		{
			return _selectedEventIndex;
		}
		set
		{
			if (_selectedEventIndex != value)
			{
				_selectedEventIndex = value;
				OnPropertyChanged("SelectedEventIndex");
			}
		}
	}

	public bool IsEmpty => ItemsA.Count <= 0;

	public ICommand SelectedChangedCommand
	{
		get
		{
			if (_selectedChangedCommand == null)
			{
				_selectedChangedCommand = new DelegateCommand<object>((Action<object>)SelectChangedExecute);
			}
			return (ICommand)_selectedChangedCommand;
		}
	}

	public ICommand DeleteDeviceCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_deleteDeviceCommand == null)
			{
				_deleteDeviceCommand = new DelegateCommand((Action)DeleteDeviceCmdExecute);
			}
			return (ICommand)_deleteDeviceCommand;
		}
	}

	public ICommand ModifyDeviceCommand
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected Obj, but got Unknown
			if (_ModifyDeviceCommand == null)
			{
				_ModifyDeviceCommand = new DelegateCommand((Action)ModifyDeviceCmdExecute);
			}
			return (ICommand)_ModifyDeviceCommand;
		}
	}

	public event UpdateEventParamDelegate EventParamChangeCallBack;

	static EventDataItemMgr()
	{
	}

	public EventDataItemMgr()
	{
		GatewaySdkManager.Instance.EventReceiveDataEvent -= Instance_EventReceiveDataEvent;
		GatewaySdkManager.Instance.EventReceiveDataEvent += Instance_EventReceiveDataEvent;
		GatewaySdkManager.Instance.EventReceiveDataAnalysis -= Instance_EventReceiveDataAnalysis;
		GatewaySdkManager.Instance.EventReceiveDataAnalysis += Instance_EventReceiveDataAnalysis;
		GatewaySdkManager.Instance.SendReceiveData -= Instance_SendReceiveData;
		GatewaySdkManager.Instance.SendReceiveData += Instance_SendReceiveData;
	}

	private static string AnalysisBuffer(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS item)
	{
		string result = "";
		if (item.eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT)
		{
			result = BitConverter.ToInt32(item.uOutPutValue, 0).ToString();
		}
		else if (item.eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT)
		{
			result = BitConverter.ToSingle(item.uOutPutValue, 0).ToString();
		}
		else if (item.eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING)
		{
			result = Encoding.UTF8.GetString(item.uOutPutValue).Replace("\0", "");
		}
		else if (item.eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE)
		{
			result = CommonTool.ByteToHexStr(item.uOutPutValue, item.nValueLen, " ");
		}
		return result;
	}

	private void Instance_SendReceiveData(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[] results)
	{
		if (results == null || results.Length == 0)
		{
			return;
		}
		foreach (IGrouping<int, GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS> itemGrounp in from r in results
			group r by r.nEventId)
		{
			List<string> list = new List<string>();
			EventDataItem eventDataItem = (EventDataItem)ItemsA.FirstOrDefault((object p) => p is EventDataItem && (p as EventDataItem).NodeID == itemGrounp.Key);
			foreach (GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS item in itemGrounp)
			{
				string text = AnalysisBuffer(item);
				list.Add(text);
				if (eventDataItem != null)
				{
					string parmName = CommonTool.GeStringByByte(item.byParamName);
					ParamObject paramObject = eventDataItem.InputParams.FirstOrDefault((ParamObject x) => x.NameA == parmName);
					if (paramObject != null)
					{
						paramObject.ParamResultA = text;
						paramObject.IsInputPass = item.nResult;
					}
				}
			}
			EventDataItem eventDataItem2 = (EventDataItem)ItemsA.FirstOrDefault((object p) => p is EventDataItem && (p as EventDataItem).NodeID == itemGrounp.Key);
			if (eventDataItem2 != null)
			{
				EventDataItem eventDataItem3 = eventDataItem2;
				eventDataItem3.RecvMsgRecord = eventDataItem3.RecvMsgRecord + "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "] " + string.Join(";", list) + "\r\n";
			}
		}
	}

	private void Instance_EventReceiveDataAnalysis(GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS[] results)
	{
		try
		{
			if (results == null || results.Length == 0)
			{
				return;
			}
			List<IGrouping<int, GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS>> list = (from r in results
				group r by r.nEventId).ToList();
			List<object> source = ItemsA.ToList();
			foreach (IGrouping<int, GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS> itemGrounp in list)
			{
				EventDataItem eventDataItem = (EventDataItem)source.FirstOrDefault((object p) => p is EventDataItem && (p as EventDataItem).NodeID == itemGrounp.Key);
				foreach (GatewaySdkDefine.GW_EVNET_SINGLE_ANALYSIS item in itemGrounp)
				{
					if (eventDataItem == null)
					{
						continue;
					}
					string parmName = CommonTool.GeStringByByte(item.byParamName);
					ParamObject paramObject = eventDataItem.InputParams.FirstOrDefault((ParamObject x) => x.NameA == parmName);
					if (paramObject != null)
					{
						paramObject.IsInputPass = item.nResult;
						if (paramObject.IsInputPass == 1)
						{
							string paramResultA = AnalysisBuffer(item);
							paramObject.ParamResultA = paramResultA;
						}
						else
						{
							paramObject.ParamResultA = "";
						}
					}
					ParamObject paramObject2 = eventDataItem.OutputParams.FirstOrDefault((ParamObject x) => x.NameA == parmName);
					if (paramObject2 != null)
					{
						paramObject2.IsInputPass = item.nResult;
						if (paramObject2.IsInputPass == 1)
						{
							string paramResultA2 = AnalysisBuffer(item);
							paramObject2.ParamResultA = paramResultA2;
						}
						else
						{
							paramObject2.ParamResultA = "";
						}
					}
				}
				if (eventDataItem?.InputParams?.Count > itemGrounp.Count())
				{
					for (int num = itemGrounp.Count(); num < eventDataItem.InputParams.Count; num++)
					{
						eventDataItem.InputParams[num].IsInputPass = 0;
						eventDataItem.InputParams[num].ParamResultA = "";
					}
				}
				if (eventDataItem?.OutputParams?.Count > itemGrounp.Count())
				{
					for (int num2 = itemGrounp.Count(); num2 < eventDataItem.OutputParams.Count; num2++)
					{
						eventDataItem.OutputParams[num2].IsInputPass = 0;
						eventDataItem.OutputParams[num2].ParamResultA = "";
					}
				}
			}
		}
		catch (Exception message)
		{
			LogHelper.objLog.Error(message);
		}
	}

	private void Instance_EventReceiveDataEvent(int nRecvEventId, string strEventName, int nEventType, GatewaySdkDefine.RECV_EVENT_OUTPUT_RESULT_SINGLE[] results)
	{
		if (results == null || results.Length == 0)
		{
			return;
		}
		EventDataItem eventDataItem = (EventDataItem)ItemsA.FirstOrDefault((object p) => p is EventDataItem && (p as EventDataItem).NodeID == nRecvEventId);
		if (eventDataItem == null)
		{
			return;
		}
		for (int num = 0; num < results.Length; num++)
		{
			string parmName = CommonTool.GeStringByByte(results[num].byParamName);
			ParamObject paramObject = eventDataItem.OutputParams.FirstOrDefault((ParamObject x) => x.NameA == parmName);
			ParamObject paramObject2 = null;
			if (paramObject == null)
			{
				paramObject2 = eventDataItem.InputParams.FirstOrDefault((ParamObject x) => x.NameA == parmName);
				if (paramObject2 == null)
				{
					continue;
				}
			}
			string paramResultA = "";
			if (results[num].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT)
			{
				paramResultA = BitConverter.ToInt32(results[num].uOutPutValue, 0).ToString();
			}
			else if (results[num].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT)
			{
				paramResultA = BitConverter.ToSingle(results[num].uOutPutValue, 0).ToString();
			}
			else if (results[num].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING)
			{
				paramResultA = Encoding.Default.GetString(results[num].uOutPutValue).Replace("\0", "");
			}
			else if (results[num].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE)
			{
				paramResultA = CommonTool.ByteToHexStr(results[num].uOutPutValue, results[num].nValueLen, " ");
			}
			if (paramObject != null)
			{
				paramObject.ParamResultA = paramResultA;
			}
			if (paramObject2 != null)
			{
				paramObject2.ParamResultA = paramResultA;
			}
		}
	}

	private void Items_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.OldItems != null)
		{
			foreach (object oldItem in e.OldItems)
			{
				(oldItem as EventDataItem).EventParamChangeCallBack -= Obj_EventParamChangeCallBack;
			}
		}
		if (e.NewItems == null)
		{
			return;
		}
		foreach (object newItem in e.NewItems)
		{
			(newItem as EventDataItem).EventParamChangeCallBack += Obj_EventParamChangeCallBack;
		}
	}

	private void AddCmdExecute()
	{
		AddEvent addEvent;
		if (EventType == 0)
		{
			addEvent = new AddReceiveEvent();
			addEvent.SendOrRec = EventSendOrRec.EventReceive;
		}
		else
		{
			addEvent = new AddSendEvent();
			addEvent.SendOrRec = EventSendOrRec.EventSend;
		}
		WindowManager.ShowDialog("AddEventDlg", addEvent);
	}

	public bool CheckItemNum()
	{
		if (ItemsA.Count >= 990)
		{
			HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 990, MessageButtons.Normal, MessageIcons.Warning);
			return false;
		}
		return true;
	}

	public void AddEventItem(EventDataItem obj)
	{
		if (obj != null)
		{
			if (EventType == 0)
			{
				obj.NameA = obj.NameA;
				obj.ItemIndex = Enumerable.Count(ItemsA);
				obj.IsReceiveType = true;
				IsReceiveVisiable = true;
			}
			else if (EventType == 1)
			{
				obj.NameA = obj.NameA;
				obj.ItemIndex = Enumerable.Count(ItemsA);
				obj.IsReceiveType = false;
				IsSendVisiable = true;
			}
			ItemsA.Add(obj);
			if (ItemsA.Count > 0)
			{
				CurEventItemA = ItemsA[ItemsA.Count - 1];
				(CurEventItemA as EventDataItem).IsSelected = true;
			}
			OnPropertyChanged("IsEmpty");
		}
	}

	private void Obj_EventParamChangeCallBack(OperateParams operateParams)
	{
		EventParamChangeCallBack?.Invoke(operateParams);
	}

	public void SelectChangedExecute(object obj)
	{
		if (obj == null)
		{
			return;
		}
		EventDataItem eventDataItem = null;
		if (CurEventItemA != null)
		{
			int index = (CurEventItemA as EventDataItem).ItemIndex;
			if ((CurEventItemA as EventDataItem).NodeID == (obj as EventDataItem).NodeID)
			{
				return;
			}
			eventDataItem = (EventDataItem)ItemsA.FirstOrDefault((object p) => p is EventDataItem && (p as EventDataItem).ItemIndex == index);
			if (eventDataItem != null)
			{
				eventDataItem.IsParseWayValuechange = true;
			}
		}
		CurEventItemA = obj;
		if (CurEventItemA != null)
		{
			(CurEventItemA as EventDataItem).IsSelected = true;
			EventDataItem item = CurEventItemA as EventDataItem;
			GetEventContent(item);
		}
		if (eventDataItem != null)
		{
			eventDataItem.IsParseWayValuechange = false;
		}
	}

	public void ChangeBindDeviceAddress(int deviceIndex, int addressIndex, CommDeviceOperate deviceOperate, string changeName = null)
	{
		if (ItemsA == null)
		{
			return;
		}
		foreach (object item in ItemsA)
		{
			(item as EventDataItem).ChangeBindAddress(deviceIndex, addressIndex, deviceOperate, changeName);
		}
	}

	private void DeleteDeviceCmdExecute()
	{
		if (CurEventItemA == null)
		{
			return;
		}
		if (CurEventItemA is EventDataItem eventDataItem)
		{
			int num = -1;
			num = ((!eventDataItem.IsReceiveType) ? GatewaySdkManager.Instance.GW_DeleteSendEvent(eventDataItem.NodeID) : GatewaySdkManager.Instance.GW_DeleteRecvEvent(eventDataItem.NodeID));
			if (num != 0)
			{
				HikMessageBox.Show("删除事件失败,ErrorCode:" + ErrorCodeInfo.GetErrorInfo(num), MessageButtons.Normal, MessageIcons.Error);
				return;
			}
			ItemsA.Remove(eventDataItem);
			EventParamChangeCallBack?.Invoke(new OperateParams
			{
				ObjectParam = eventDataItem,
				ParamOperate = EventParamOperate.DeleteEvent
			});
		}
		if (ItemsA.Count == 0)
		{
			CurEventItemA = null;
		}
		OnPropertyChanged("IsEmpty");
	}

	private void ModifyDeviceCmdExecute()
	{
		if (CurEventItemA != null)
		{
			ModifyEventName modifyEventName = new ModifyEventName(EventType == 0);
			string eventName = "";
			if (CurEventItemA is EventDataItem eventDataItem)
			{
				eventName = eventDataItem.NameA;
			}
			modifyEventName.EventName = eventName;
			WindowManager.ShowDialog("ModifyEventDlg", modifyEventName);
		}
	}

	public void GetEventContent(EventDataItem Item)
	{
		if (!Item.IsGetEventList || Item == null)
		{
			return;
		}
		if (Item.IsReceiveType)
		{
			if (Item.HandleWayDict[Item.EventHandleWay] == GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_STRING)
			{
				ReceiveDataItemMgr.Instance.AddRecvStr(Item);
			}
			else if (Item.HandleWayDict[Item.EventHandleWay] == GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_SCRIPT)
			{
				ReceiveDataItemMgr.Instance.AddRecvScript(Item);
			}
			else if (Item.HandleWayDict[Item.EventHandleWay] == GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_BYTES)
			{
				ReceiveDataItemMgr.Instance.AddRecvBytes(Item);
			}
		}
		else if (Item.IsSendType)
		{
			if (Item.HandleWayDict[Item.EventHandleWay] == GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_STRING)
			{
				SendDataItemMgr.Instance.AddSendStr(Item);
			}
			else if (Item.HandleWayDict[Item.EventHandleWay] == GatewaySdkDefine.GW_PF_HANDLE_TYPE.TYPE_SCRIPT)
			{
				SendDataItemMgr.Instance.AddSendScript(Item);
			}
		}
		Item.IsGetEventList = false;
	}

	public void VmGetAllEvent()
	{
		GatewaySdkDefine.EVENT_ID pstEventIdList = default;
		Dictionary<int, Dictionary<string, string>> RecvParamList = new Dictionary<int, Dictionary<string, string>>();
		GatewaySdkDefine.EVENT_ID pstEventIdList2 = default;
		Dictionary<int, Dictionary<string, string>> RecvParamList2 = new Dictionary<int, Dictionary<string, string>>();
		int eventId = GatewaySdkManager.Instance.GetEventId(2, ref pstEventIdList);
		if (eventId == 0)
		{
			if (pstEventIdList.nParamNum != 0)
			{
				GatewaySdkManager.Instance.GetEventParamType(pstEventIdList, 2, ref RecvParamList);
				ReceiveDataItemMgr.Instance.AddRecvEvent(RecvParamList);
			}
			eventId = GatewaySdkManager.Instance.GetEventId(3, ref pstEventIdList2);
		}
		if (eventId == 0 && pstEventIdList2.nParamNum != 0)
		{
			GatewaySdkManager.Instance.GetEventParamType(pstEventIdList2, 3, ref RecvParamList2);
			SendDataItemMgr.Instance.AddSendEvent(RecvParamList2);
		}
	}
}
