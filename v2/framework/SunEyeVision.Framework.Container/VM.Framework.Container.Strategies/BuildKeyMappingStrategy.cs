using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Exceptions;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;

namespace SunEyeVision.Framework.Container.Strategies;

public class BuildKeyMappingStrategy : BuilderStrategy
{
	public override bool RequiredToBuildType(IUnityContainer container, Type type, InternalRegistration registration, params InjectionMember[] injectionMembers)
	{
		ContainerRegistration containerRegistration;
		if ((containerRegistration = registration as ContainerRegistration) == null)
		{
			return registration.Map != null;
		}
		if (null == containerRegistration.Type || type == containerRegistration.Type)
		{
			return false;
		}
		if (type.IsGenericTypeDefinition && containerRegistration.Type.IsGenericTypeDefinition && containerRegistration.Map == null)
		{
			containerRegistration.Map = (Type t) =>
			{
				if (t.IsGenericTypeDefinition)
				{
					return containerRegistration.Type;
				}
				if (t.GenericTypeArguments.Length != containerRegistration.Type.GetTypeInfo().GenericTypeParameters.Length)
				{
					throw new ArgumentException("Invalid number of generic arguments in types: {registration.MappedToType} and {t}");
				}
				try
				{
					return containerRegistration.Type.MakeGenericType(t.GenericTypeArguments);
				}
				catch (ArgumentException innerException)
				{
					throw new MakeGenericTypeFailedException(innerException);
				}
			};
		}
		return true;
	}

	public override void PreBuildUp(ref BuilderContext context)
	{
		SunEyeVision.Framework.Container.Policy.Converter<Type, Type> map = ((InternalRegistration)context.Registration).Map;
		if (map != null)
		{
			context.Type = map(context.Type);
		}
		if (!((InternalRegistration)context.Registration).BuildRequired && ((UnityContainer)context.Container).RegistrationExists(context.Type, context.Name))
		{
			context.Existing = context.Resolve(context.Type, context.Name);
			context.BuildComplete = true;
		}
	}
}
