using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Lifetime;

namespace SunEyeVision.Framework.Container;

[CLSCompliant(true)]
public interface IUnityContainerAsync : IDisposable
{
	IEnumerable<IContainerRegistration> Registrations { get; }

	IUnityContainerAsync Parent { get; }

	Task RegisterType(IEnumerable<Type> interfaces, Type type, string name, ITypeLifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

	Task RegisterInstance(IEnumerable<Type> interfaces, string name, object instance, IInstanceLifetimeManager lifetimeManager);

	Task RegisterFactory(IEnumerable<Type> interfaces, string name, Func<IUnityContainer, Type, string, object> factory, IFactoryLifetimeManager lifetimeManager);

	bool IsRegistered(Type type, string name);

	IUnityContainerAsync CreateChildContainer();
}
