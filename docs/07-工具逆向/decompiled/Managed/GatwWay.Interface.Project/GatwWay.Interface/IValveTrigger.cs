using GateWay.Base.Xml;

namespace GatwWay.Interface;

public interface IValveTrigger : IName
{
	event TrrigerEvent tr;

	void Trigger(int k);
}
