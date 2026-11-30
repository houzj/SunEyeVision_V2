using SunEyeVision.SourceCommon.Xml;

namespace SunEyeVision.SourceCommon.Interface;

public interface IValveTrigger : IName
{
	event TrrigerEvent tr;

	void Trigger(int k);
}
