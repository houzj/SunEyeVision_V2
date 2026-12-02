using System;
using SunEyeVision.Framework.Container.Policy;

namespace SunEyeVision.Framework.Container.Resolution;

public interface IResolveContext : IPolicyList
{
	IUnityContainer Container { get; }

	Type Type { get; }

	string Name { get; }

	object Resolve(Type type, string name);
}
