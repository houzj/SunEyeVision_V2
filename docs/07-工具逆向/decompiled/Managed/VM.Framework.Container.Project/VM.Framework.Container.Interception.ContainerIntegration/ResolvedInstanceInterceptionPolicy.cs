using System;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Interception.Interceptors.InstanceInterceptors;

namespace VM.Framework.Container.Interception.ContainerIntegration;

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
