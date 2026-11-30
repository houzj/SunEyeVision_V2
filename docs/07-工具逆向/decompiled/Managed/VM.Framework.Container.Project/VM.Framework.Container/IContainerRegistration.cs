using System;
using VM.Framework.Container.Lifetime;

namespace VM.Framework.Container;

public interface IContainerRegistration
{
	Type RegisteredType { get; }

	string Name { get; }

	Type MappedToType { get; }

	LifetimeManager LifetimeManager { get; }
}
