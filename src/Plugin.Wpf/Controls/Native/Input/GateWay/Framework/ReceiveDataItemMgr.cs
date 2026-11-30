using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.CommonLib;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ReceiveDataItemMgr : EventDataItemMgr
{
	private static readonly ReceiveDataItemMgr instance;

	public static ReceiveDataItemMgr Instance => instance;

	static ReceiveDataItemMgr()
	{
		instance = new ReceiveDataItemMgr();
	}

	public void AddRecvEvent(Dictionary<int, Dictionary<string, string>> RecvEventInfoList)
	{
		if (0 >= RecvEventInfoList.Count)
		{
			return;
		}
		foreach (int key in RecvEventInfoList.Keys)
		{
			int result = 0;
			int.TryParse(RecvEventInfoList[key]["EventType"], out result);
			EventDataItem eventDataItem = null;
			ProcessType eventHandleWay = ProcessType.String;
			ProcessMethod eventType = ProcessMethod.ProtocolPrase;
			switch (RecvEventInfoList[key]["HandleType"])
			{
			case "1":
				eventHandleWay = ProcessType.String;
				switch (result)
				{
				case 1:
					eventDataItem = new ReceiveText();
					eventType = ProcessMethod.ProtocolPrase;
					break;
				case 2:
					eventDataItem = new ReceiveTextAssembly();
					eventType = ProcessMethod.ProtocolAssembly;
					break;
				}
				break;
			case "2":
				eventHandleWay = ProcessType.Script;
				eventType = ProcessMethod.ProtocolPrase;
				eventDataItem = new ReceiveScript();
				break;
			case "3":
				eventHandleWay = ProcessType.Byte;
				eventType = ProcessMethod.ProtocolAssembly;
				eventDataItem = new ReceiveByte();
				break;
			}
			if (eventDataItem == null)
			{
				continue;
			}
			eventDataItem.NameA = RecvEventInfoList[key]["EventName"];
			eventDataItem.NodeID = key;
			eventDataItem.IsReceiveType = true;
			eventDataItem.EventHandleWay = eventHandleWay;
			eventDataItem.EventType = eventType;
			eventDataItem.IsGetEventList = true;
			if ("2" != RecvEventInfoList[key]["HandleType"])
			{
				(eventDataItem as ReceiveEventDataItem).IsCompareLen.CurValueA = !(RecvEventInfoList[key]["CompareSize"] == "0");
				(eventDataItem as ReceiveEventDataItem).CompareLen.CurValueA = int.Parse(RecvEventInfoList[key]["CompareSize"]);
				(eventDataItem as ReceiveEventDataItem).Delimiter.CurValueA = RecvEventInfoList[key]["AnalysisSeparator"];
				if (key != 1)
				{
					(eventDataItem as ReceiveEventDataItem).IsReply.CurValueA = !(RecvEventInfoList[key]["ReplyDevice"] == "0");
					(eventDataItem as ReceiveEventDataItem).ReturnDelimiter.CurValueA = RecvEventInfoList[key]["ReplySeparator"];
				}
				if (RecvEventInfoList[key]["HandleType"] == "3")
				{
					(eventDataItem as ReceiveByte).IsAsciiToHex.CurValueA = !(RecvEventInfoList[key]["AsciiToHex"] == "0");
					if (RecvEventInfoList[key].Keys.Contains("Logic"))
					{
						(eventDataItem as ReceiveByte).LogicIndexA = ((!(RecvEventInfoList[key]["Logic"] == "0")) ? 1 : 0);
					}
				}
			}
			else
			{
				(eventDataItem as ReceiveEventDataItem).IsReply.CurValueA = !(RecvEventInfoList[key]["ReplyDevice"] == "0");
				(eventDataItem as ReceiveEventDataItem).ReturnDelimiter.CurValueA = RecvEventInfoList[key]["ReplySeparator"];
				(eventDataItem as ReceiveScript).ShellFileDialog.CurValueA = RecvEventInfoList[key]["SrciptPath"];
			}
			eventDataItem.BindDevice.CurValueA = int.Parse(RecvEventInfoList[key]["SelectDeviceID"]);
			eventDataItem.BindAddress.CurValueA = int.Parse(RecvEventInfoList[key]["SelectAddressID"]);
			CurrentUIHelper.Instance.GetDispatcher.Invoke(() =>
			{
				Instance.IsReceiveVisiable = true;
				Instance.ItemsA.Add(eventDataItem);
			});
		}
		if (Instance.ItemsA.Count > 0)
		{
			SelectChangedExecute(Instance.ItemsA[0]);
		}
	}

	public void AddRecvStr(EventDataItem eventDataItem)
	{
		if (eventDataItem.RecvEventWayDict[eventDataItem.EventType] == GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE.RECV_TYPE_ANALYSIS)
		{
			GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] InputRuleList = null;
			int num = GatewaySdkManager.Instance.GW_GetRecvInputRule(eventDataItem.NodeID, ref InputRuleList);
			if (eventDataItem.OutputParams.Count > 0)
			{
				eventDataItem.OutputParams.Clear();
			}
			if (num != 0 || InputRuleList == null)
			{
				return;
			}
			int i = 0;
			while (i < InputRuleList.Length)
			{
				ParamObject paramObject = new ParamObject();
				paramObject.index = i + 1;
				paramObject.IsInput = false;
				paramObject.NameA = StringUtil.UTF8GetString(InputRuleList[i].byParamName);
				KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> keyValuePair = eventDataItem.ValueTypeDict.FirstOrDefault((KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> q) => q.Value == InputRuleList[i].eFieldType);
				if (keyValuePair.Key != null)
				{
					string valueTypeA = keyValuePair.Key.ToString();
					paramObject.ValueTypeA = valueTypeA;
					if (eventDataItem.RecvEventWayDict[eventDataItem.EventType] != GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE.RECV_TYPE_ANALYSIS)
					{
						CompareType key = eventDataItem.CompareTypeDict.FirstOrDefault((KeyValuePair<CompareType, GatewaySdkDefine.GW_PF_eCOMPARE_TYPE> q) => q.Value == InputRuleList[i].stCompareParam.eCompareType).Key;
						paramObject.CompareTypeA = (int)key;
						if (InputRuleList[i].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT)
						{
							int curValueA = BytesToInt(InputRuleList[i].stCompareParam.uLimitValue, 4, 0);
							int curValueA2 = BytesToInt(InputRuleList[i].stCompareParam.uLimitValue, 4, 4);
							(paramObject.CompareIntValue.IntegersA[0] as Integer).CurValueA = curValueA;
							(paramObject.CompareIntValue.IntegersA[1] as Integer).CurValueA = curValueA2;
						}
						else if (InputRuleList[i].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT)
						{
							float num2 = BitConverter.ToSingle(InputRuleList[i].stCompareParam.uLimitValue, 0);
							float num3 = BitConverter.ToSingle(InputRuleList[i].stCompareParam.uLimitValue, 4);
							(paramObject.CompareFloatValue.Floats[0] as Float).CurValueA = num2;
							(paramObject.CompareFloatValue.Floats[1] as Float).CurValueA = num3;
						}
						else if (InputRuleList[i].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING)
						{
							string curValueA3 = StringUtil.UTF8GetString(InputRuleList[i].stCompareParam.uLimitValue);
							paramObject.CompareStrValue.CurValueA = curValueA3;
						}
					}
					paramObject.SetParentNode(eventDataItem);
					eventDataItem.OutputParams.Add(paramObject);
				}
				int num4 = i + 1;
				i = num4;
			}
		}
		else
		{
			if (eventDataItem.RecvEventWayDict[eventDataItem.EventType] != GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE.RECV_TYPE_ASSEMBLE)
			{
				return;
			}
			GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE[] InputRuleList2 = null;
			int num5 = GatewaySdkManager.Instance.GW_GetRecvInputRule(eventDataItem.NodeID, ref InputRuleList2);
			if (eventDataItem.InputParams.Count > 0)
			{
				eventDataItem.InputParams.Clear();
			}
			if (num5 == 0 && InputRuleList2 != null)
			{
				int i2 = 0;
				while (i2 < InputRuleList2.Length)
				{
					ParamObject paramObject2 = new ParamObject();
					paramObject2.index = i2 + 1;
					paramObject2.IsInput = true;
					paramObject2.NameA = StringUtil.UTF8GetString(InputRuleList2[i2].byParamName);
					KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> keyValuePair2 = eventDataItem.ValueTypeDict.FirstOrDefault((KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> q) => q.Value == InputRuleList2[i2].eFieldType);
					if (keyValuePair2.Key != null)
					{
						string valueTypeA2 = keyValuePair2.Key.ToString();
						paramObject2.ValueTypeA = valueTypeA2;
						if (eventDataItem.RecvEventWayDict[eventDataItem.EventType] != GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE.RECV_TYPE_ANALYSIS)
						{
							CompareType key2 = eventDataItem.CompareTypeDict.FirstOrDefault((KeyValuePair<CompareType, GatewaySdkDefine.GW_PF_eCOMPARE_TYPE> q) => q.Value == InputRuleList2[i2].stCompareParam.eCompareType).Key;
							paramObject2.CompareTypeA = (int)key2;
							if (InputRuleList2[i2].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT)
							{
								int curValueA4 = BytesToInt(InputRuleList2[i2].stCompareParam.uLimitValue, 4, 0);
								int curValueA5 = BytesToInt(InputRuleList2[i2].stCompareParam.uLimitValue, 4, 4);
								(paramObject2.CompareIntValue.IntegersA[0] as Integer).CurValueA = curValueA4;
								(paramObject2.CompareIntValue.IntegersA[1] as Integer).CurValueA = curValueA5;
							}
							else if (InputRuleList2[i2].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT)
							{
								float num6 = BitConverter.ToSingle(InputRuleList2[i2].stCompareParam.uLimitValue, 0);
								float num7 = BitConverter.ToSingle(InputRuleList2[i2].stCompareParam.uLimitValue, 4);
								(paramObject2.CompareFloatValue.Floats[0] as Float).CurValueA = num6;
								(paramObject2.CompareFloatValue.Floats[1] as Float).CurValueA = num7;
							}
							else if (InputRuleList2[i2].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING)
							{
								string curValueA6 = StringUtil.UTF8GetString(InputRuleList2[i2].stCompareParam.uLimitValue);
								paramObject2.CompareStrValue.CurValueA = curValueA6;
							}
						}
						paramObject2.SetParentNode(eventDataItem);
						eventDataItem.InputParams.Add(paramObject2);
					}
					int num4 = i2 + 1;
					i2 = num4;
				}
			}
			GetRecvOutputRule(eventDataItem);
		}
	}

	public void AddRecvScript(EventDataItem eventDataItem)
	{
		string pReplySeparator = "";
		GatewaySdkManager.Instance.GW_GetRecvEventSrciptPath(eventDataItem.NodeID, ref pReplySeparator);
		if (!string.IsNullOrEmpty(pReplySeparator))
		{
			if (CommunicationDeviceMgr.IsRemoteMode || File.Exists(pReplySeparator))
			{
				(eventDataItem as ReceiveScript).ShellFileDialog.CurValueA = pReplySeparator;
			}
			else
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("Lang_ScriptPathError") + pReplySeparator);
			}
		}
	}

	public void AddRecvBytes(EventDataItem eventDataItem)
	{
		GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE[] InputBytesRuleList = null;
		if (GatewaySdkManager.Instance.GW_GetRecvEventInputBytesParam(eventDataItem.NodeID, ref InputBytesRuleList) == 0 && InputBytesRuleList != null)
		{
			int i = 0;
			while (i < InputBytesRuleList.Length)
			{
				ReceiveByteParamObject receiveByteParamObject = new ReceiveByteParamObject();
				receiveByteParamObject.IsInput = true;
				receiveByteParamObject.NameA = StringUtil.UTF8GetString(InputBytesRuleList[i].byParamName);
				CompareType compareType = (CompareType)(receiveByteParamObject.CompareTypeA = (int)eventDataItem.CompareTypeDict.FirstOrDefault((KeyValuePair<CompareType, GatewaySdkDefine.GW_PF_eCOMPARE_TYPE> q) => q.Value == InputBytesRuleList[i].stCompareParam.eCompareType).Key);
				receiveByteParamObject.OrderTypeA = (int)InputBytesRuleList[i].eOrderType;
				KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> keyValuePair = eventDataItem.ValueTypeDict.FirstOrDefault((KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> q) => q.Value == InputBytesRuleList[i].eFieldType);
				if (keyValuePair.Key != null)
				{
					receiveByteParamObject.ValueTypeA = keyValuePair.Key.ToString();
					int nStartIndex = InputBytesRuleList[i].nStartIndex;
					int nEndIndex = InputBytesRuleList[i].nEndIndex;
					(receiveByteParamObject.ByteStartEndValue.IntegersA[0] as Integer).CurValueA = nStartIndex;
					(receiveByteParamObject.ByteStartEndValue.IntegersA[1] as Integer).CurValueA = nEndIndex;
					if (InputBytesRuleList[i].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_INT)
					{
						int curValueA = BytesToInt(InputBytesRuleList[i].stCompareParam.uLimitValue, 4, 0);
						int curValueA2 = BytesToInt(InputBytesRuleList[i].stCompareParam.uLimitValue, 4, 4);
						if (compareType == CompareType.ChangeTo)
						{
							receiveByteParamObject.CompareIntChangeTo.CurValueA = curValueA;
						}
						else
						{
							(receiveByteParamObject.CompareIntValue.IntegersA[0] as Integer).CurValueA = curValueA;
							(receiveByteParamObject.CompareIntValue.IntegersA[1] as Integer).CurValueA = curValueA2;
						}
					}
					else if (InputBytesRuleList[i].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_FLOAT)
					{
						float num = BitConverter.ToSingle(InputBytesRuleList[i].stCompareParam.uLimitValue, 0);
						float num2 = BitConverter.ToSingle(InputBytesRuleList[i].stCompareParam.uLimitValue, 4);
						if (compareType == CompareType.ChangeTo)
						{
							receiveByteParamObject.CompareFloatChangeTo.CurValueA = num;
						}
						else
						{
							(receiveByteParamObject.CompareFloatValue.Floats[0] as Float).CurValueA = num;
							(receiveByteParamObject.CompareFloatValue.Floats[1] as Float).CurValueA = num2;
						}
					}
					else if (InputBytesRuleList[i].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_STRING || InputBytesRuleList[i].eFieldType == GatewaySdkDefine.GW_PF_eFIELD_TYPE.FIELD_TYPE_BYTE)
					{
						string curValueA3 = StringUtil.UTF8GetString(InputBytesRuleList[i].stCompareParam.uLimitValue);
						if (compareType == CompareType.ChangeTo)
						{
							receiveByteParamObject.CompareStringChangeTo.CurValueA = curValueA3;
						}
						else
						{
							receiveByteParamObject.CompareStrValue.CurValueA = curValueA3;
						}
					}
					receiveByteParamObject.IndexA = i + 1;
					receiveByteParamObject.SetParentNode(eventDataItem);
					eventDataItem.InputParams.Add(receiveByteParamObject);
				}
				int num3 = i + 1;
				i = num3;
			}
		}
		GetRecvOutputRule(eventDataItem);
	}

	public void GetRecvOutputRule(EventDataItem eventDataItem)
	{
		GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE[] OutputRuleList = null;
		string separator = "";
		if (GatewaySdkManager.Instance.GW_GetRecvEventOutputRule(eventDataItem.NodeID, ref separator, ref OutputRuleList) != 0 || OutputRuleList == null)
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
			string text = (paramObject.ValueTypeA = eventDataItem.ValueTypeDict.FirstOrDefault((KeyValuePair<string, GatewaySdkDefine.GW_PF_eFIELD_TYPE> q) => q.Value == OutputRuleList[i].eFieldType).Key.ToString());
			if (text == "byte" && OutputRuleList[i].eDataSource == GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT)
			{
				paramObject.RelationSelectorA.CurValueA = CommonTool.ByteToHexStr(OutputRuleList[i].pOutputValue, OutputRuleList[i].nValueLen, "", addBrackets: false);
			}
			else
			{
				paramObject.RelationSelectorA.CurValueA = StringUtil.UTF8GetString(OutputRuleList[i].pOutputValue);
			}
			eventDataItem.AddRelation(paramObject.NameA, paramObject.RelationSelectorA.CurValueA);
			if (eventDataItem.RecvEventWayDict[eventDataItem.EventType] == GatewaySdkDefine.GW_PF_RECV_EVENT_TYPE.RECV_TYPE_REPLY)
			{
				(eventDataItem as ReceiveTextReturn).ReturnDelimiter.CurValueA = separator;
			}
			paramObject.SetParentNode(eventDataItem);
			eventDataItem.OutputParams.Add(paramObject);
			int num = i + 1;
			i = num;
		}
	}

	public int BytesToInt(byte[] bytes, int len, int offset)
	{
		int num = bytes[offset] & 0xFF;
		for (int i = 1; i < len; i++)
		{
			num |= (bytes[offset + i] & 0xFF) << 8 * i;
		}
		return num;
	}
}
