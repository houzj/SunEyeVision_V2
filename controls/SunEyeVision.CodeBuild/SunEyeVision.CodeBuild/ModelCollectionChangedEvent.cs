using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public class ModelCollectionChangedEvent<T>
{
	private List<ModelCollectionChangedEventHandler<T>> _handlers = new List<ModelCollectionChangedEventHandler<T>>();

	public void AddHandler(ModelCollectionChangedEventHandler<T> handler)
	{
		if (handler != null)
		{
			_handlers.Add(handler);
		}
	}

	public void RemoveHandler(ModelCollectionChangedEventHandler<T> handler)
	{
		_handlers.Remove(handler);
	}

	public void Fire(IReadOnlyCollection<T> removedItems, IReadOnlyCollection<T> addedItems)
	{
		ModelCollectionChangedEventHandler<T>[] array = _handlers.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			array[i](removedItems, addedItems);
		}
	}
}
