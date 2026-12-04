using System;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Interception.Interceptors.TypeInterceptors;
using VM.Framework.Container.Resolution;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public class ResolvedTypeInterceptionPolicy : ITypeInterceptionPolicy
{
	private readonly Type _type;

	private readonly string _name;

	private ITypeInterceptor _policy;

	public Type ProxyType { get; set; }

	public ResolvedTypeInterceptionPolicy(NamedTypeBuildKey buildKey)
	{
		_type = buildKey.Type;
		_name = buildKey.Name;
	}

	public ResolvedTypeInterceptionPolicy(Type type, string name)
	{
		_type = type;
		_name = name;
	}

	public ITypeInterceptor GetInterceptor(IUnityContainer container)
	{
		if (_policy == null)
		{
			_policy = (ITypeInterceptor)container.Resolve(_type, _name, (ResolverOverride[])null);
		}
		return _policy;
	}
}
