using System;
using VM.Framework.Container.Policy;

namespace VM.Framework.Container.Resolution;

public interface IResolveContext : IPolicyList
{
	IUnityContainer Container { get; }

	Type Type { get; }

	string Name { get; }

	object Resolve(Type type, string name);
}
