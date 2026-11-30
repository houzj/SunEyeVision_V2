using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.Localization;
using SunEyeVision.Plugin.Wpf.Native.Input.GateWay.XmlParser.ParamTab;
using SunEyeVision.SourceCommon.GateWay.Server;
using SunEyeVision.SourceCommon.Controls;


namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ReceiveByte : ReceiveEventDataItem
{
	private GateWay.XmlParser.ParamTab.Boolean isAsciiToHex;

	public int LogicIndex;

	public override Integer CompareLen
	{
		get
		{
			Integer integer = base.CompareLen;
			integer.DisplayNameA = AppLocalizationService.GetLang("Lang_ByteLength");
			integer.DescriptionA = integer.DisplayNameA;
			return integer;
		}
	}

	public override GateWay.XmlParser.ParamTab.Boolean IsCompareLen
	{
		get
		{
			GateWay.XmlParser.ParamTab.Boolean boolean = base.IsCompareLen;
			boolean.DisplayNameA = AppLocalizationService.GetLang("Lang_ByteCompare");
			boolean.DescriptionA = boolean.DisplayNameA;
			return boolean;
		}
	}

	public virtual GateWay.XmlParser.ParamTab.Boolean IsAsciiToHex
	{
		get
		{
			if (isAsciiToHex == null)
			{
				isAsciiToHex = new GateWay.XmlParser.ParamTab.Boolean
				{
					CurValueA = false
				};
				isAsciiToHex.OnCurValueChanged += IsACiiToHex_OnCurValueChanged;
			}
			isAsciiToHex.DisplayNameA = AppLocalizationService.GetLang("Lang_AciiToHex");
			isAsciiToHex.DescriptionA = AppLocalizationService.GetLang("Lang_AciiToHexDesption");
			return isAsciiToHex;
		}
	}

	public virtual string AnalyzeLogicType => AppLocalizationService.GetLang("Lang_RuleLogic");

	public virtual string AnalyzeLogicTypeToolTip => AppLocalizationService.GetLang("Lang_RuleLogicTips");

	public virtual List<string> SelectLogicTypes => new List<string>
	{
		AppLocalizationService.GetLang("RunParam_AND"),
		AppLocalizationService.GetLang("RunParam_OR")
	};

	public virtual int LogicIndexA
	{
		get
		{
			return LogicIndex;
		}
		set
		{
			if (value != LogicIndex && ChangeLogicType(value))
			{
				LogicIndex = value;
				OnPropertyChanged("LogicIndexA");
			}
		}
	}

	private void IsACiiToHex_OnCurValueChanged(object sender, EventArgs e)
	{
		if (sender != null)
		{
			GatewaySdkManager.Instance.GW_SetEventSingleParam(NodeID, "AsciiToHex", IsAsciiToHex.CurValueA ? "1" : "0");
		}
	}

	private bool ChangeLogicType(int type)
	{
		return GatewaySdkManager.Instance.GW_SetEventSingleParam(NodeID, "Logic", (type == 1) ? "1" : "0") == 0;
	}

	public override void AddCmdExecute(string str)
	{
		if (str == "input")
		{
			if (InputParams.Count >= 32)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 32, MessageButtons.Normal, MessageIcons.Warning);
				return;
			}
			ReceiveByteParamObject receiveByteParamObject = new ReceiveByteParamObject
			{
				index = Enumerable.Count(InputParams) + 1,
				NameA = RulerName(isInput: true),
				IsInput = true,
				ValueTypeA = "int"
			};
			receiveByteParamObject.StartInterMinMax.MinValue = 0;
			receiveByteParamObject.SetParentNode(this);
			InputParams.Add(receiveByteParamObject);
			SetModifyConfigRule(isInput: true);
		}
		else if (str == "output")
		{
			if (OutputParams.Count >= 32)
			{
				HikMessageBox.Show(AppLocalizationService.GetLang("最多添加") + " :" + 32, MessageButtons.Normal, MessageIcons.Warning);
				return;
			}
			ReceiveByteParamObject receiveByteParamObject2 = new ReceiveByteParamObject
			{
				index = Enumerable.Count(OutputParams) + 1,
				NameA = RulerName(isInput: false),
				IsInput = false,
				ValueTypeA = "int"
			};
			receiveByteParamObject2.StartInterMinMax.MinValue = 0;
			receiveByteParamObject2.SetParentNode(this);
			OutputParams.Add(receiveByteParamObject2);
			SetModifyConfigRule(isInput: false);
		}
	}

	public override void SetModifyConfigRule(bool isInput)
	{
		base.SetModifyConfigRule(isInput);
		if (isInput)
		{
			List<GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE> list = new List<GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE>();
			foreach (ReceiveByteParamObject inputParam in InputParams)
			{
				GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE item = new GatewaySdkDefine.RECV_EVENT_INPUT_BYTES_RULE
				{
					byParamName = CommonTool.GetBytes_UTF8(128u, inputParam.NameA),
					eFieldType = ValueTypeDict[inputParam.ValueTypeA],
					stCompareParam = 
					{
						eCompareType = CompareTypeDict[inputParam.CurrentCompareType]
					},
					eOrderType = (GatewaySdkDefine.GW_ORDER_TYPE)Enum.Parse(typeof(GatewaySdkDefine.GW_ORDER_TYPE), inputParam.OrderTypeA.ToString())
				};
				int[] byteMinMaxInt = inputParam.GetByteMinMaxInt();
				if (byteMinMaxInt != null && byteMinMaxInt.Length == 2)
				{
					item.nStartIndex = byteMinMaxInt[0];
					item.nEndIndex = byteMinMaxInt[1];
				}
				if (item.stCompareParam.eCompareType != GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE)
				{
					switch (inputParam.ValueTypeA)
					{
					case "int":
					{
						item.stCompareParam.uLimitValue = new byte[512];
						List<byte> list3 = new List<byte>();
						list3.AddRange(BitConverter.GetBytes(inputParam.GetMinMaxInt()[0]));
						list3.AddRange(BitConverter.GetBytes(inputParam.GetMinMaxInt()[1]));
						Array.Copy(list3.ToArray(), item.stCompareParam.uLimitValue, list3.Count);
						break;
					}
					case "float":
					{
						item.stCompareParam.uLimitValue = new byte[512];
						List<byte> list2 = new List<byte>();
						list2.AddRange(BitConverter.GetBytes(inputParam.GetMinMaxFloat()[0]));
						list2.AddRange(BitConverter.GetBytes(inputParam.GetMinMaxFloat()[1]));
						Array.Copy(list2.ToArray(), item.stCompareParam.uLimitValue, list2.Count);
						break;
					}
					case "string":
					case "byte":
						item.stCompareParam.uLimitValue = new byte[512];
						item.stCompareParam.uLimitValue = CommonTool.GetBytes_UTF8(512u, inputParam.GetMinMaxString());
						break;
					}
				}
				list.Add(item);
			}
			GatewaySdkManager.Instance.GW_SetRecvInputByteRule(NodeID, list.ToArray());
			return;
		}
		List<GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE> list4 = new List<GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE>();
		foreach (ParamObject outputParam in OutputParams)
		{
			GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE item2 = new GatewaySdkDefine.RECV_EVENT_OUTPUT_TEXT_RULE
			{
				byParamName = CommonTool.GetBytes_UTF8(128u, outputParam.NameA),
				eFieldType = ValueTypeDict[outputParam.ValueTypeA]
			};
			string subString = outputParam.RelationSelectorA.CurValueA;
			if (InputParams.FirstOrDefault((ParamObject x) => x.NameA == subString) != null)
			{
				item2.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB;
				item2.pOutputValue = CommonTool.GetBytes_UTF8(512u, subString);
			}
			else if (string.IsNullOrEmpty(subString))
			{
				item2.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INVALID;
			}
			else
			{
				item2.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT;
				if (outputParam.ValueTypeA == "byte")
				{
					item2.pOutputValue = new byte[512];
					byte[] array = CommonTool.HexStrToByte(subString);
					Array.Copy(array, item2.pOutputValue, array.Length);
					item2.nValueLen = array.Length;
				}
				else
				{
					item2.pOutputValue = CommonTool.GetBytes_UTF8(512u, subString);
					item2.nValueLen = item2.pOutputValue.Length;
				}
			}
			list4.Add(item2);
		}
		GatewaySdkManager.Instance.GW_SetRecvOutputRule(NodeID, list4.ToArray());
	}
}
