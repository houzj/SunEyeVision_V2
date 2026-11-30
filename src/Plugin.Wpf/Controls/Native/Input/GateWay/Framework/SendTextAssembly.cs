using System.Collections.Generic;
using System.Linq;
using SunEyeVision.SourceCommon.GateWay.Server;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class SendTextAssembly : SendEventDataItem
{
	public override void SetModifyConfigRule(bool isInput)
	{
		if (isInput)
		{
			List<GatewaySdkDefine.SEND_EVENT_INPUT_RULE> list = new List<GatewaySdkDefine.SEND_EVENT_INPUT_RULE>();
			foreach (ParamObject inputParam in InputParams)
			{
				list.Add(new GatewaySdkDefine.SEND_EVENT_INPUT_RULE
				{
					strParamName = CommonTool.GetBytes_UTF8(128u, inputParam.NameA),
					eFieldType = ValueTypeDict[inputParam.ValueTypeA]
				});
			}
			GatewaySdkManager.Instance.GW_SetSendInputRule(NodeID, list.ToArray());
			return;
		}
		List<GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE> list2 = new List<GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE>();
		foreach (ParamObject outputParam in OutputParams)
		{
			GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE item = new GatewaySdkDefine.SEND_EVENT_OUTPUT_TEXT_RULE
			{
				byParamName = CommonTool.GetBytes_UTF8(128u, outputParam.NameA),
				eFieldType = ValueTypeDict[outputParam.ValueTypeA]
			};
			string subString = outputParam.RelationSelectorA.CurValueA;
			if (InputParams.FirstOrDefault((ParamObject x) => x.NameA == subString) != null)
			{
				item.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_SUB;
			}
			else if (string.IsNullOrEmpty(subString))
			{
				item.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INVALID;
			}
			else
			{
				item.eDataSource = GatewaySdkDefine.GW_PF_eDATA_SOURCE.DATA_SOURCE_INPUT;
			}
			item.pOutputValue = CommonTool.GetBytes_UTF8(512u, subString);
			list2.Add(item);
		}
		GatewaySdkManager.Instance.GW_SetSendOutputRule(NodeID, list2.ToArray());
	}
}
