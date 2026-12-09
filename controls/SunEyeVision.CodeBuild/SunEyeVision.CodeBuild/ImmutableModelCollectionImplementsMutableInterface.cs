using System;
using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.CodeBuild;

internal class ImmutableModelCollectionImplementsMutableInterface<T> : ImmutableModelCollection<T>, IMutableModelCollection<T>, IModelCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable, ICollection<T>
{
	public ImmutableModelCollectionImplementsMutableInterface(IEnumerable<T> items)
		: base(items)
	{
	}

	void IMutableModelCollection<T>.AddRange(IEnumerable<T> items)
	{
		throw new NotSupportedException();
	}

	int IMutableModelCollection<T>.RemoveAll(Predicate<T> predicate)
	{
		throw new NotSupportedException();
	}

	IDisposable IMutableModelCollection<T>.BatchUpdate()
	{
		return null;
	}
}
