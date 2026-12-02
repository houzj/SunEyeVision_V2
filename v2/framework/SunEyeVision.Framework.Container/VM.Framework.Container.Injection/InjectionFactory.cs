using System;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Injection;

[Obsolete("InjectionFactory has been deprecated and will be removed in next release. Please use IUnityContainer.RegisterFactory(...) method instead.", false)]
public class InjectionFactory : InjectionMember
{
	internal sealed class InternalPerResolveLifetimeManager : PerResolveLifetimeManager
	{
		public InternalPerResolveLifetimeManager(object obj)
		{
			value = obj;
			InUse = true;
		}
	}

	private readonly Func<IUnityContainer, Type, string, object> _factoryFunc;

	public InjectionFactory(Func<IUnityContainer, object> factoryFunc)
	{
		if (factoryFunc == null)
		{
			throw new ArgumentNullException("factoryFunc");
		}
		_factoryFunc = (IUnityContainer c, Type t, string s) => factoryFunc(c);
	}

	public InjectionFactory(Func<IUnityContainer, Type, string, object> factoryFunc)
	{
		_factoryFunc = factoryFunc ?? throw new ArgumentNullException("factoryFunc");
	}

	public override void AddPolicies<TContext, TPolicySet>(Type registeredType, Type mappedToType, string name, ref TPolicySet policies)
	{
		if (null != mappedToType && mappedToType != registeredType)
		{
			throw new InvalidOperationException("Registration where both MappedToType and InjectionFactory are set is not supported");
		}
		Type typeFromHandle = typeof(LifetimeManager);
		if (policies.Get(typeFromHandle) is PerResolveLifetimeManager)
		{
			Type typeFromHandle2 = typeof(ResolveDelegate<TContext>);
			ResolveDelegate<TContext> policy = CreatePerResolveLegacyPolicy();
			policies.Set(typeFromHandle2, policy);
		}
		else
		{
			Type typeFromHandle3 = typeof(ResolveDelegate<TContext>);
			ResolveDelegate<TContext> policy2 = CreateLegacyPolicy();
			policies.Set(typeFromHandle3, policy2);
		}
		ResolveDelegate<TContext> CreateLegacyPolicy()
		{
			return delegate(ref TContext c)
			{
				return _factoryFunc(c.Container, c.Type, c.Name);
			};
		}
		ResolveDelegate<TContext> CreatePerResolveLegacyPolicy()
		{
			return delegate(ref TContext context)
			{
				object obj = _factoryFunc(context.Container, context.Type, context.Name);
				InternalPerResolveLifetimeManager policy3 = new InternalPerResolveLifetimeManager(obj);
				Type type = context.Type;
				string name2 = context.Name;
				Type typeFromHandle4 = typeof(LifetimeManager);
				context.Set(type, name2, typeFromHandle4, policy3);
				return obj;
			};
		}
	}

	protected override string ToString(bool debug = false)
	{
		throw new NotImplementedException();
	}
}
