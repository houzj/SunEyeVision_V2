using System;
using System.Collections.Generic;
using VM.Framework.Container.Injection;
using VM.Framework.Container.Lifetime;
using VM.Framework.Container.Resolution;

namespace VM.Framework.Container;

[CLSCompliant(true)]
public interface IUnityContainer : IDisposable
{
	IEnumerable<IContainerRegistration> Registrations { get; }

	IUnityContainer Parent { get; }

	IUnityContainer RegisterType(Type registeredType, Type mappedToType, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

	IUnityContainer RegisterInstance(Type type, string name, object instance, IInstanceLifetimeManager lifetimeManager);

	IUnityContainer RegisterFactory(Type type, string name, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager);

	bool IsRegistered(Type type, string name);

	object Resolve(Type type, string name, params ResolverOverride[] overrides);

	object BuildUp(Type type, object existing, string name, params ResolverOverride[] overrides);

	IUnityContainer CreateChildContainer();
}
