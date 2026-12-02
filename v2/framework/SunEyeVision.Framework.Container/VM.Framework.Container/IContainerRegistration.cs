using System;
using SunEyeVision.Framework.Container.Lifetime;

namespace SunEyeVision.Framework.Container;

public interface IContainerRegistration
{
	Type RegisteredType { get; }

	string Name { get; }

	Type MappedToType { get; }

	LifetimeManager LifetimeManager { get; }
}
