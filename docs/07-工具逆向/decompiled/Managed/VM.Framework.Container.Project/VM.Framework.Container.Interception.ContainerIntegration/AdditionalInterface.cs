using System;
using System.Globalization;
using VM.Framework.Container.Interception.Properties;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public class AdditionalInterface : InterceptionMember
{
	private readonly Type _additionalInterface;

	public AdditionalInterface(Type additionalInterface)
	{
		if (!(additionalInterface ?? throw new ArgumentNullException("additionalInterface")).IsInterface)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.ExceptionTypeIsNotInterface, new object[1] { additionalInterface.Name }), "additionalInterface");
		}
		_additionalInterface = additionalInterface;
	}

	public override void AddPolicies<TContext, TPolicySet>(Type registeredType, Type mappedToType, string name, ref TPolicySet policies)
	{
		AdditionalInterfacesPolicy.GetOrCreate(ref policies).AddAdditionalInterface(_additionalInterface);
	}
}
public class AdditionalInterface<T> : AdditionalInterface where T : class
{
	public AdditionalInterface()
		: base(typeof(T))
	{
	}
}
