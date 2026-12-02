using System;
using System.Linq;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Factories;

public class EnumerableResolver
{
	private delegate ResolveDelegate<BuilderContext> EnumerableFactoryDelegate();

	internal static MethodInfo EnumerableMethod = typeof(EnumerableResolver).GetTypeInfo().GetDeclaredMethod("Resolver");

	internal static MethodInfo EnumerableFactory = typeof(EnumerableResolver).GetTypeInfo().GetDeclaredMethod("ResolverFactory");

	public static ResolveDelegateFactory Factory = delegate(ref BuilderContext context)
	{
		Type type = context.Type.GenericTypeArguments.First();
		return type.IsGenericType ? ((EnumerableFactoryDelegate)EnumerableFactory.MakeGenericMethod(type).CreateDelegate(typeof(EnumerableFactoryDelegate)))() : ((ResolveDelegate<BuilderContext>)EnumerableMethod.MakeGenericMethod(type).CreateDelegate(typeof(ResolveDelegate<BuilderContext>)));
	};

	private static object Resolver<TElement>(ref BuilderContext context)
	{
		return ((UnityContainer)context.Container).ResolveEnumerable<TElement>(context.Resolve, context.Name);
	}

	private static ResolveDelegate<BuilderContext> ResolverFactory<TElement>()
	{
		Type type = typeof(TElement).GetGenericTypeDefinition();
		return delegate(ref BuilderContext c)
		{
			return ((UnityContainer)c.Container).ResolveEnumerable<TElement>(c.Resolve, type, c.Name);
		};
	}

	internal static object DiagnosticResolver<TElement>(ref BuilderContext context)
	{
		return ((UnityContainer)context.Container).ResolveEnumerable<TElement>(context.Resolve, context.Name).ToArray();
	}

	internal static ResolveDelegate<BuilderContext> DiagnosticResolverFactory<TElement>()
	{
		Type type = typeof(TElement).GetGenericTypeDefinition();
		return delegate(ref BuilderContext c)
		{
			return ((UnityContainer)c.Container).ResolveEnumerable<TElement>(c.Resolve, type, c.Name).ToArray();
		};
	}
}
