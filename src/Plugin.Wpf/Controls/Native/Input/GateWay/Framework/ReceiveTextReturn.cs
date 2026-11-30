using System;
using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.Server;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ReceiveTextReturn : ReceiveEventDataItem
{
	private void Params_OnCurValueChanged(object sender, EventArgs e)
	{
		SetModifyConfigRule(isInput: false);
	}

	public override void SetModifyConfigRule(bool isInput)
	{
		base.SetModifyConfigRule(isInput);
		if (isInput)
		{
			List<GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE> list = new List<GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE>();
			foreach (ParamObject inputParam in InputParams)
			{
				GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE item = default;
				item.byParamName = CommonTool.GetBytes_UTF8(128u, inputParam.NameA);
				item.eFieldType = ValueTypeDict[inputParam.ValueTypeA];
				item.stCompareParam = default;
				item.stCompareParam.eCompareType = CompareTypeDict[inputParam.CurrentCompareType];
				if (item.stCompareParam.eCompareType != GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_NO_COMPARE)
				{
					item.stCompareParam.uLimitValue = new byte[512];
					if (inputParam.ValueTypeA == "float")
					{
						List<byte> list2 = new List<byte>();
						float[] minMaxFloat = inputParam.GetMinMaxFloat();
						if (minMaxFloat != null && minMaxFloat.Length == 2)
						{
							list2.AddRange(BitConverter.GetBytes(minMaxFloat[0]));
							list2.AddRange(BitConverter.GetBytes(minMaxFloat[1]));
							Array.Copy(list2.ToArray(), item.stCompareParam.uLimitValue, list2.Count);
						}
					}
					else if (inputParam.ValueTypeA == "string")
					{
						string minMaxString = inputParam.GetMinMaxString();
						item.stCompareParam.uLimitValue = CommonTool.GetBytes_UTF8(512u, minMaxString);
					}
					else if (inputParam.ValueTypeA == "int")
					{
						List<byte> list3 = new List<byte>();
						int[] minMaxInt = inputParam.GetMinMaxInt();
						if (minMaxInt != null && minMaxInt.Length == 2)
						{
							list3.AddRange(BitConverter.GetBytes(minMaxInt[0]));
							list3.AddRange(BitConverter.GetBytes(minMaxInt[1]));
							Array.Copy(list3.ToArray(), item.stCompareParam.uLimitValue, list3.Count);
						}
					}
				}
				list.Add(item);
			}
			GatewaySdkManager.Instance.GW_SetRecvInputRule(NodeID, list.ToArray());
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
			}
			else if (string.IsNullOrEmpty(subString))
			{
				item2.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INVALID;
			}
			else
			{
				item2.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT;
			}
			item2.pOutputValue = CommonTool.GetBytes_UTF8(512u, subString);
			list4.Add(item2);
		}
		GatewaySdkManager.Instance.GW_SetRecvOutputRule(NodeID, list4.ToArray());
	}
}
