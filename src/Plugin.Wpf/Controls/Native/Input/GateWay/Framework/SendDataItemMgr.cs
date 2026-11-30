using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class SendDataItemMgr : EventDataItemMgr
{
	private static readonly SendDataItemMgr instance;

	public static SendDataItemMgr Instance => instance;

	static SendDataItemMgr()
	{
		instance = new SendDataItemMgr();
	}

	public void AddSendEvent(Dictionary<int, Dictionary<string, string>> SendEventInfoList)
	{
		if (0 >= SendEventInfoList.Count)
		{
			return;
		}
		foreach (int key in SendEventInfoList.Keys)
		{
			int result = 0;
			int.TryParse(SendEventInfoList[key]["EventType"], out result);
			EventDataItem eventDataItem = null;
			ProcessType eventHandleWay = ProcessType.String;
			ProcessMethod eventType = ProcessMethod.ProtocolPrase;
			string text = SendEventInfoList[key]["HandleType"];
			if (!(text == "1"))
			{
				if (text == "2")
				{
					eventHandleWay = ProcessType.Script;
					eventType = ProcessMethod.AssemblyOutput;
					eventDataItem = new SendScript();
				}
			}
			else
			{
				eventHandleWay = ProcessType.String;
				switch (result)
				{
				case 1:
					eventDataItem = new SendText();
					eventType = ProcessMethod.DirectOutput;
					break;
				case 2:
					eventDataItem = new SendTextAssembly();
					eventType = ProcessMethod.AssemblyOutput;
					break;
				}
			}
			if (eventDataItem == null)
			{
				continue;
			}
			eventDataItem.NameA = SendEventInfoList[key]["EventName"];
			eventDataItem.NodeID = key;
			eventDataItem.IsSendType = true;
			eventDataItem.EventHandleWay = eventHandleWay;
			eventDataItem.EventType = eventType;
			eventDataItem.BindDevice.CurValueA = int.Parse(SendEventInfoList[key]["SelectDeviceID"]);
			eventDataItem.BindAddress.CurValueA = int.Parse(SendEventInfoList[key]["SelectAddressID"]);
			eventDataItem.IsGetEventList = true;
			if (SendEventInfoList[key]["HandleType"] == "1")
			{
				switch (result)
				{
				case 1:
					(eventDataItem as SendText).Delimiter.CurValueA = SendEventInfoList[key]["Separator"];
					break;
				case 2:
					(eventDataItem as SendTextAssembly).Delimiter.CurValueA = SendEventInfoList[key]["Separator"];
					break;
				}
			}
			else
			{
				(eventDataItem as SendScript).ShellFileDialog.CurValueA = SendEventInfoList[key]["SrciptPath"];
			}
			CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
			{
				Instance.IsSendVisiable = true;
				Instance.ItemsA.Add(eventDataItem);
			});
		}
		if (Instance.ItemsA.Count > 0)
		{
			SelectChangedExecute(Instance.ItemsA[0]);
		}
	}

	public void AddSendStr(EventDataItem eventDataItem)
	{
		GatewaySdkDefine.SEND_EVENT_INPUT_RULE[] InputRuleList = null;
		string pDirectOutputSeparator = "";
		int num = GatewaySdkManager.Instance.GW_GetSendEventInputRule(eventDataItem.NodeID, ref pDirectOutputSeparator, ref InputRuleList);
		if (eventDataItem.InputParams.Count > 0)
		{
			eventDataItem.InputParams.Clear();
		}
		if (num == 0 && InputRuleList != null && InputRuleList.Length != 0)
		{
			if (eventDataItem.SendEventWayDict[eventDataItem.EventType] == GatewaySdkDefine.SEND_EVENT_TYPE.EVENT_TYPETYPE_ONE)
			{
				(eventDataItem as SendText).Delimiter.CurValueA = pDirectOutputSeparator;
			}
			int i = 0;
			while (i < InputRuleList.Length)
			{
				ParamObject paramObject = new ParamObject();
				paramObject.index = i + 1;
				paramObject.IsInput = true;
				paramObject.NameA = StringUtil.UTF8GetString(InputRuleList[i].strParamName);
				KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> keyValuePair = eventDataItem.ValueTypeDict.FirstOrDefault((KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> q) => q.Value == InputRuleList[i].eFieldType);
				if (keyValuePair.Key != null)
				{
					string valueTypeA = keyValuePair.Key.ToString();
					paramObject.ValueTypeA = valueTypeA;
					paramObject.SetParentNode(eventDataItem);
					eventDataItem.InputParams.Add(paramObject);
				}
				int num2 = i + 1;
				i = num2;
			}
		}
		if (eventDataItem.EventType != ProcessMethod.DirectOutput)
		{
			GetSendOutputRule(eventDataItem);
		}
	}

	public void AddSendScript(EventDataItem eventDataItem)
	{
		string pReplySeparator = "";
		GatewaySdkManager.Instance.GW_GetSendEventSrciptPath(eventDataItem.NodeID, ref pReplySeparator);
		if (!string.IsNullOrEmpty(pReplySeparator))
		{
			if (CommunicationDeviceMgr.IsRemoteMode || File.Exists(pReplySeparator))
			{
				(eventDataItem as SendScript).ShellFileDialog.CurValueA = pReplySeparator;
			}
			else
			{
				HikMessageBox.Show("脚本路径不存在！" + pReplySeparator);
			}
		}
	}

	public void GetSendOutputRule(EventDataItem eventDataItem)
	{
		GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE[] OutputRuleList = null;
		string separator = "";
		if (GatewaySdkManager.Instance.GW_GetSendEventOutputRule(eventDataItem.NodeID, ref separator, ref OutputRuleList) != 0 || OutputRuleList == null)
		{
			return;
		}
		int i = 0;
		while (i < OutputRuleList.Length)
		{
			ParamObject paramObject = new ParamObject();
			paramObject.index = i + 1;
			paramObject.IsInput = false;
			paramObject.NameA = StringUtil.UTF8GetString(OutputRuleList[i].byParamName);
			KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> keyValuePair = eventDataItem.ValueTypeDict.FirstOrDefault((KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> q) => q.Value == OutputRuleList[i].eFieldType);
			if (keyValuePair.Key != null)
			{
				paramObject.ValueTypeA = keyValuePair.Key.ToString();
				paramObject.RelationSelectorA.CurValueA = StringUtil.UTF8GetString(OutputRuleList[i].pOutputValue);
				eventDataItem.AddRelation(paramObject.NameA, paramObject.RelationSelectorA.CurValueA);
				if (eventDataItem.SendEventWayDict[eventDataItem.EventType] == GatewaySdkDefine.SEND_EVENT_TYPE.EVENT_TYPETYPE_TWO)
				{
					(eventDataItem as SendTextAssembly).Delimiter.CurValueA = separator;
				}
				else
				{
					(eventDataItem as SendText).Delimiter.CurValueA = separator;
				}
				paramObject.SetParentNode(eventDataItem);
				eventDataItem.OutputParams.Add(paramObject);
			}
			int num = i + 1;
			i = num;
		}
	}
}
