namespace SunEyeVision.Frontend.Interface;

public interface IValve : IName, IOwner
{
	event TrrigerEvent tr;

	event CollectDataEvent CollectionDataEvent;

	void CollectionData(RenderData renderData, int k = 0);

	void Do(object pipe, int k = 0);

	void DoCollectionData(object pipe, RenderData renderData, int k = 0);

	void Trigger(int k = 0);
}
