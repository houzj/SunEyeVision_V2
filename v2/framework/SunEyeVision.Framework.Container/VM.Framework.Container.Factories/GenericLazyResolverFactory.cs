using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Resolution;
using SunEyeVision.Framework.Container.Strategies;

namespace SunEyeVision.Framework.Container.Factories;

internal class GenericLazyResolverFactory
{
	private static readonly MethodInfo BuildResolveLazyMethod = typeof(GenericLazyResolverFactory).GetTypeInfo().GetDeclaredMethod("BuildResolveLazy");

	public static ResolveDelegate<BuilderContext> GetResolver(ref BuilderContext context)
	{
		Type type = context.Type.GetTypeInfo().GenericTypeArguments[0];
		return (ResolveDelegate<BuilderContext>)BuildResolveLazyMethod.MakeGenericMethod(type).CreateDelegate(typeof(ResolveDelegate<BuilderContext>));
	}

	private static object BuildResolveLazy<T>(ref BuilderContext context)
	{
		IUnityContainer container = context.Container;
		string name = context.Name;
		context.Existing = new Lazy<T>(() => container.Resolve<T>(name, new ResolverOverride[0]));
		if (BuilderStrategy.GetPolicy<LifetimeManager>(ref context) is PerResolveLifetimeManager)
		{
			InternalPerResolveLifetimeManager policy = new InternalPerResolveLifetimeManager(context.Existing);
			context.Set(typeof(LifetimeManager), policy);
		}
		return context.Existing;
	}
}
