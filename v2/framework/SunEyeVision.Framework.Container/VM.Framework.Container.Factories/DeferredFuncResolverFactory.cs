using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Factories;

internal class DeferredFuncResolverFactory
{
	private static readonly MethodInfo DeferredResolveMethodInfo = typeof(DeferredFuncResolverFactory).GetTypeInfo().GetDeclaredMethod("DeferredResolve");

	public static ResolveDelegate<BuilderContext> DeferredResolveDelegateFactory(ref BuilderContext context)
	{
		Type type = context.Type.GetTypeInfo().GenericTypeArguments[0];
		return (ResolveDelegate<BuilderContext>)DeferredResolveMethodInfo.MakeGenericMethod(type).CreateDelegate(typeof(ResolveDelegate<BuilderContext>));
	}

	private static Func<T> DeferredResolve<T>(ref BuilderContext context)
	{
		string nameToBuild = context.Name;
		IUnityContainer container = context.Container;
		return () => container.Resolve<T>(nameToBuild, new ResolverOverride[0]);
	}
}
