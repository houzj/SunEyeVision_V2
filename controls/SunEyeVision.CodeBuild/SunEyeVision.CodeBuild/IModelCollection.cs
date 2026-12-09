using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public interface IModelCollection<out T> : IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	event ModelCollectionChangedEventHandler<T> CollectionChanged;

	IReadOnlyCollection<T> CreateSnapshot();
}
