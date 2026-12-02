using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Policy;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class AdditionalInterfacesPolicy : IAdditionalInterfacesPolicy
{
	private readonly List<Type> _additionalInterfaces;

	public IEnumerable<Type> AdditionalInterfaces => _additionalInterfaces;

	public AdditionalInterfacesPolicy()
	{
		_additionalInterfaces = new List<Type>();
	}

	internal void AddAdditionalInterface(Type additionalInterface)
	{
		_additionalInterfaces.Add(additionalInterface);
	}

	internal static AdditionalInterfacesPolicy GetOrCreate<TPolicySet>(ref TPolicySet policies) where TPolicySet : IPolicySet
	{
		IAdditionalInterfacesPolicy additionalInterfacesPolicy = policies.Get<IAdditionalInterfacesPolicy>();
		if (!(additionalInterfacesPolicy is AdditionalInterfacesPolicy))
		{
			additionalInterfacesPolicy = new AdditionalInterfacesPolicy();
			policies.Set<IAdditionalInterfacesPolicy>(additionalInterfacesPolicy);
		}
		return (AdditionalInterfacesPolicy)additionalInterfacesPolicy;
	}
}
