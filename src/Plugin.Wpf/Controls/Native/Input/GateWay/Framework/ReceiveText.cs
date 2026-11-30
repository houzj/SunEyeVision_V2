using System.Collections.Generic;
using SunEyeVision.SourceCommon.GateWay.Server;

namespace SunEyeVision.Plugin.Wpf.Native.Input.GateWay.Framework;

public class ReceiveText : ReceiveEventDataItem
{
	public override void SetModifyConfigRule(bool isInput)
	{
		base.SetModifyConfigRule(isInput);
		if (isInput)
		{
			return;
		}
		List<GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE> list = new List<GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE>();
		foreach (ParamObject outputParam in OutputParams)
		{
			GatewaySdkDefine.RECV_EVENT_INPUT_TEXT_RULE item = default;
			item.byParamName = CommonTool.GetBytes_UTF8(128u, outputParam.NameA);
			item.eFieldType = ValueTypeDict[outputParam.ValueTypeA];
			item.stCompareParam = default;
			item.stCompareParam.eCompareType = GatewaySdkDefine.GW_PF_eCOMPARE_TYPE.COMPARE_TYPE_INVALID;
			list.Add(item);
		}
		GatewaySdkManager.Instance.GW_SetRecvInputRule(NodeID, list.ToArray());
	}
}
