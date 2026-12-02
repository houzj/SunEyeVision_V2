using SunEyeVision.GateWay.Base.Xml;

namespace SunEyeVision.GateWay.Interface;

public interface IValveTrigger : IName
{
	event TrrigerEvent tr;

	void Trigger(int k);
}
