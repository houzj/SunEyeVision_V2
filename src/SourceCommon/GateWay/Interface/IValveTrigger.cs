using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface IValveTrigger : IName
{
	event TrrigerEvent tr;

	void Trigger(int k);
}
