using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SunEyeVision.CodeBuild;

public class ImmutableModelCollection<T> : ReadOnlyCollection<T>, IModelCollection<T>, IReadOnlyCollection<T>, IEnumerable<T>, IEnumerable
{
	private static ImmutableModelCollection<T> empty = new ImmutableModelCollection<T>(Enumerable.Empty<T>());

	public static ImmutableModelCollection<T> Empty => empty;

	event ModelCollectionChangedEventHandler<T> IModelCollection<T>.CollectionChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	public ImmutableModelCollection(IEnumerable<T> items)
		: base((IList<T>)items.ToList())
	{
	}

	IReadOnlyCollection<T> IModelCollection<T>.CreateSnapshot()
	{
		return this;
	}
}
