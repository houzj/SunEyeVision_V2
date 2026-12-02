using System;
using System.Linq;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Injection;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Registration;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Strategies;

public class ArrayResolveStrategy : BuilderStrategy
{
	private delegate object ResolveArrayDelegate(ref BuilderContext context, Type type);

	private readonly MethodInfo _resolveMethod;

	private readonly MethodInfo _resolveGenericMethod;

	public ArrayResolveStrategy(MethodInfo method, MethodInfo generic)
	{
		_resolveMethod = method;
		_resolveGenericMethod = generic;
	}

	public override bool RequiredToBuildType(IUnityContainer container, Type type, InternalRegistration registration, params InjectionMember[] injectionMembers)
	{
		if (registration is ContainerRegistration containerRegistration && (type != containerRegistration.Type || (injectionMembers != null && injectionMembers.Any((InjectionMember i) => i is InjectionFactory))))
		{
			return false;
		}
		if (null != type && type.IsArray)
		{
			return type.GetArrayRank() == 1;
		}
		return false;
	}

	public override void PreBuildUp(ref BuilderContext context)
	{
		ResolveDelegate<BuilderContext> resolveDelegate = context.Registration.Get<ResolveDelegate<BuilderContext>>();
		if (resolveDelegate == null)
		{
			Type elementType = context.RegistrationType.GetElementType();
			Type type = ((UnityContainer)context.Container).GetFinalType(elementType);
			if (type != elementType)
			{
				ResolveArrayDelegate method = (ResolveArrayDelegate)_resolveGenericMethod.MakeGenericMethod(elementType).CreateDelegate(typeof(ResolveArrayDelegate));
				resolveDelegate = delegate(ref BuilderContext c)
				{
					return method(ref c, type);
				};
			}
			else
			{
				resolveDelegate = (ResolveDelegate<BuilderContext>)_resolveMethod.MakeGenericMethod(elementType).CreateDelegate(typeof(ResolveDelegate<BuilderContext>));
			}
			context.Registration.Set(typeof(ResolveDelegate<BuilderContext>), resolveDelegate);
		}
		context.Existing = resolveDelegate(ref context);
		context.BuildComplete = true;
	}
}
