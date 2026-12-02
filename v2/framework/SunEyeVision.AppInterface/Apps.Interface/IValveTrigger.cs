using SunEyeVision.Xml;

namespace SunEyeVision.AppInterface;

public interface IValveTrigger : IName
{
	event TrrigerEvent tr;

	void Trigger(int k);
}
