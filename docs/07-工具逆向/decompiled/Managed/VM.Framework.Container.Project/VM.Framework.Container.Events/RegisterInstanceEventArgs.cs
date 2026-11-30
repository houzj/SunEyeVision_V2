using System;
using VM.Framework.Container.Lifetime;

namespace VM.Framework.Container.Events;

public class RegisterInstanceEventArgs : NamedEventArgs
{
	public Type RegisteredType { get; }

	public object Instance { get; }

	public LifetimeManager LifetimeManager { get; }

	public RegisterInstanceEventArgs()
	{
	}

	public RegisterInstanceEventArgs(Type registeredType, object instance, string name, LifetimeManager lifetimeManager)
		: base(name)
	{
		RegisteredType = registeredType;
		Instance = instance;
		LifetimeManager = lifetimeManager;
	}
}
