using System;
using SunEyeVision.Framework.Container.Lifetime;

namespace SunEyeVision.Framework.Container.Events;

public class RegisterEventArgs : NamedEventArgs
{
	public Type TypeFrom { get; }

	public Type TypeTo { get; }

	public LifetimeManager LifetimeManager { get; }

	public RegisterEventArgs(Type typeFrom, Type typeTo, string name, LifetimeManager lifetimeManager)
		: base(name)
	{
		TypeFrom = typeFrom;
		TypeTo = typeTo;
		LifetimeManager = lifetimeManager;
	}
}
