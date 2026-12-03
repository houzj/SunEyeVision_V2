using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface IValve : IName, IOwner
{
	event TrrigerEvent tr;

	void Trigger(int k = 0);

	void Do(object pipe, int k = 0);
}
