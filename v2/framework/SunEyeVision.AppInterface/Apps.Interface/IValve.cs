using SunEyeVision.Xml;

namespace SunEyeVision.AppInterface;

public interface IValve : IName, IOwner
{
	event TrrigerEvent tr;

	event TrrigerEvent CollectionDataEvent;

	void Trigger(int k = 0);

	void CollectionData(int k = 0);

	void Do(object pipe, int k = 0);

	void DoCollectionData(object pipe, int k = 0);
}
