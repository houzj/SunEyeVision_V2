using Hik.Xml;

namespace Apps.Interface;

public interface IValveTrigger : IName
{
	event TrrigerEvent tr;

	void Trigger(int k);
}
