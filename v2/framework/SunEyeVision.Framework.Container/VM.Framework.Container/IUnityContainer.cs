using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container;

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
