using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;

public abstract class InjectionPolicy
{
	private readonly string _name;

	private readonly IMatchingRule _doesNotHaveNoPoliciesAttributeRule;

	public string Name => _name;

	protected InjectionPolicy()
		: this("Unnamed policy")
	{
	}

	protected InjectionPolicy(string name)
	{
		_name = name;
		_doesNotHaveNoPoliciesAttributeRule = new ApplyNoPoliciesMatchingRule();
	}

	public bool Matches(MethodImplementationInfo member)
	{
		if (DoesNotHaveNoPoliciesAttributeRule(member))
		{
			return DoesMatch(member);
		}
		return false;
	}

	private bool DoesNotHaveNoPoliciesAttributeRule(MethodImplementationInfo method)
	{
		return (byte)(1u & ((!(method.InterfaceMethodInfo != null) || _doesNotHaveNoPoliciesAttributeRule.Matches(method.InterfaceMethodInfo)) ? 1u : 0u) & (_doesNotHaveNoPoliciesAttributeRule.Matches(method.ImplementationMethodInfo) ? 1u : 0u)) != 0;
	}

	public virtual IEnumerable<ICallHandler> GetHandlersFor(MethodImplementationInfo member, IUnityContainer container)
	{
		if (!DoesNotHaveNoPoliciesAttributeRule(member))
		{
			yield break;
		}
		List<ICallHandler> list = new List<ICallHandler>(DoGetHandlersFor(member, container));
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (ICallHandler item in list)
		{
			yield return item;
		}
	}

	protected static IEnumerable<MethodBase> GetMethodSet(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		List<MethodBase> list = new List<MethodBase>(new MethodBase[1] { member });
		if (member.DeclaringType != null && !member.DeclaringType.IsInterface)
		{
			Type[] interfaces = member.DeclaringType.GetInterfaces();
			foreach (Type interfaceType in interfaces)
			{
				InterfaceMapping interfaceMap = member.DeclaringType.GetInterfaceMap(interfaceType);
				for (int j = 0; j < interfaceMap.TargetMethods.Length; j++)
				{
					if (interfaceMap.TargetMethods[j] == member)
					{
						list.Add(interfaceMap.InterfaceMethods[j]);
					}
				}
			}
		}
		return list;
	}

	protected abstract bool DoesMatch(MethodImplementationInfo member);

	protected abstract IEnumerable<ICallHandler> DoGetHandlersFor(MethodImplementationInfo member, IUnityContainer container);
}
