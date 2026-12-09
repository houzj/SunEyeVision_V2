using System;
using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

public interface IMutableModelCollection<T> : IModelCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ICollection<T>
{
	new int Count { get; }

	void AddRange(IEnumerable<T> items);

	int RemoveAll(Predicate<T> predicate);

	IDisposable BatchUpdate();
}
