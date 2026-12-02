using System;
using System.Collections;
using System.Collections.Generic;

namespace SunEyeVision.Framework.Container.Lifetime;

public interface ILifetimeContainer : IEnumerable<object>, IEnumerable, IDisposable
{
	IUnityContainer Container { get; }

	int Count { get; }

	void Add(object item);

	bool Contains(object item);

	void Remove(object item);
}
