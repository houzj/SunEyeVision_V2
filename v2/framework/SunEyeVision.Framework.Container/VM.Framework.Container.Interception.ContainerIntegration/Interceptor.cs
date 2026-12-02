using System;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;
using SunEyeVision.Framework.Container.Interception.Interceptors.TypeInterceptors;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class Interceptor : InterceptionMember
{
	private readonly IInterceptor _interceptor;

	private readonly Type _type;

	private readonly string _name;

	public override bool BuildRequired => _type == typeof(VirtualMethodInterceptor);

	private bool IsInstanceInterceptor
	{
		get
		{
			if (_interceptor != null)
			{
				return _interceptor is IInstanceInterceptor;
			}
			return typeof(IInstanceInterceptor).IsAssignableFrom(_type);
		}
	}

	public Interceptor(IInterceptor interceptor)
	{
		_interceptor = interceptor ?? throw new ArgumentNullException("interceptor");
	}

	public Interceptor(Type interceptorType, string name)
	{
		Guard.TypeIsAssignable(typeof(IInterceptor), interceptorType ?? throw new ArgumentNullException("interceptorType"), "interceptorType");
		_type = interceptorType;
		_name = name;
	}

	public Interceptor(Type interceptorType)
		: this(interceptorType, null)
	{
	}

	public override void AddPolicies<TContext, TPolicySet>(Type registeredType, Type mappedToType, string name, ref TPolicySet policies)
	{
		if (IsInstanceInterceptor)
		{
			IInstanceInterceptionPolicy policy = CreateInstanceInterceptionPolicy();
			Type typeFromHandle = typeof(IInstanceInterceptionPolicy);
			policies.Set(typeFromHandle, policy);
			Type typeFromHandle2 = typeof(ITypeInterceptionPolicy);
			policies.Clear(typeFromHandle2);
		}
		else
		{
			ITypeInterceptionPolicy policy2 = CreateTypeInterceptionPolicy();
			Type typeFromHandle3 = typeof(ITypeInterceptionPolicy);
			policies.Set(typeFromHandle3, policy2);
			Type typeFromHandle4 = typeof(IInstanceInterceptionPolicy);
			policies.Clear(typeFromHandle4);
		}
	}

	private IInstanceInterceptionPolicy CreateInstanceInterceptionPolicy()
	{
		if (_interceptor != null)
		{
			return new FixedInstanceInterceptionPolicy((IInstanceInterceptor)_interceptor);
		}
		return new ResolvedInstanceInterceptionPolicy(_type, _name);
	}

	private ITypeInterceptionPolicy CreateTypeInterceptionPolicy()
	{
		if (_interceptor != null)
		{
			return new FixedTypeInterceptionPolicy((ITypeInterceptor)_interceptor);
		}
		return new ResolvedTypeInterceptionPolicy(_type, _name);
	}
}
public class Interceptor<TInterceptor> : Interceptor where TInterceptor : IInterceptor
{
	public Interceptor()
		: base(typeof(TInterceptor))
	{
	}

	public Interceptor(string name)
		: base(typeof(TInterceptor), name)
	{
	}
}
