using System.Collections.Generic;
using SunEyeVision.GateWay.Server;

namespace GateWayFramework;

public class SendText : SendEventDataItem
{
	public override void SetModifyConfigRule(bool isInput)
	{
		if (!isInput)
		{
			return;
		}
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
	}
}
