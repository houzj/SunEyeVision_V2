using System.Collections.Generic;
using System.Linq;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;

public class PolicySet : List<InjectionPolicy>
{
	public PolicySet(params InjectionPolicy[] policies)
	{
		AddRange(policies);
	}

	public IEnumerable<InjectionPolicy> GetPoliciesFor(MethodImplementationInfo member)
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			InjectionPolicy current = enumerator.Current;
			if (current.Matches(member))
			{
				yield return current;
			}
		}
	}

	public IEnumerable<InjectionPolicy> GetPoliciesNotFor(MethodImplementationInfo member)
	{
		return this.Where((InjectionPolicy policy) => !policy.Matches(member));
	}

	public IEnumerable<ICallHandler> GetHandlersFor(MethodImplementationInfo member, IUnityContainer container)
	{
		return new List<ICallHandler>(CalculateHandlersFor(this, member, container));
	}

	internal static IEnumerable<ICallHandler> CalculateHandlersFor(IEnumerable<InjectionPolicy> policies, MethodImplementationInfo member, IUnityContainer container)
	{
		List<ICallHandler> list = new List<ICallHandler>();
		List<ICallHandler> list2 = new List<ICallHandler>();
		foreach (InjectionPolicy policy in policies)
		{
			foreach (ICallHandler item in policy.GetHandlersFor(member, container))
			{
				if (item.Order != 0)
				{
					bool flag = false;
					for (int num = list.Count - 1; num >= 0; num--)
					{
						if (list[num].Order <= item.Order)
						{
							list.Insert(num + 1, item);
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list.Insert(0, item);
					}
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		list.AddRange(list2);
		return list;
	}
}
