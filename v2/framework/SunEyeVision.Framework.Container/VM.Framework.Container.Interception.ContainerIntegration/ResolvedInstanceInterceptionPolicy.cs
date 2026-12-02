using System;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class ResolvedInstanceInterceptionPolicy : IInstanceInterceptionPolicy
{
	private readonly Type _type;

	private readonly string _name;

	public ResolvedInstanceInterceptionPolicy(NamedTypeBuildKey buildKey)
	{
		_type = buildKey.Type;
		_name = buildKey.Name;
	}

	public ResolvedInstanceInterceptionPolicy(Type type, string name)
	{
		_type = type;
		_name = name;
	}

	public IInstanceInterceptor GetInterceptor(ref BuilderContext context)
	{
		return (IInstanceInterceptor)context.Resolve(_type, _name);
	}
}
