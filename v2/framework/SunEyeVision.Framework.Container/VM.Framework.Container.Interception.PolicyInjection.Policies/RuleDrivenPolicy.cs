using System.Collections.Generic;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Utilities;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;

public class RuleDrivenPolicy : InjectionPolicy
{
	private readonly MatchingRuleSet _ruleSet;

	private readonly IEnumerable<string> _callHandlerNames;

	public RuleDrivenPolicy(IMatchingRule[] matchingRules, string[] callHandlerNames)
		: this("Unnamed policy", matchingRules, callHandlerNames)
	{
	}

	public RuleDrivenPolicy(string name, IMatchingRule[] matchingRules, string[] callHandlerNames)
		: base(name)
	{
		_ruleSet = new MatchingRuleSet();
		_ruleSet.AddRange(matchingRules);
		_callHandlerNames = callHandlerNames;
	}

	protected override bool DoesMatch(MethodImplementationInfo member)
	{
		Guard.ArgumentNotNull(member, "member");
		bool num = member.InterfaceMethodInfo != null && _ruleSet.Matches(member.InterfaceMethodInfo);
		bool flag = _ruleSet.Matches(member.ImplementationMethodInfo);
		return num | flag;
	}

	protected override IEnumerable<ICallHandler> DoGetHandlersFor(MethodImplementationInfo member, IUnityContainer container)
	{
		if (!Matches(member))
		{
			yield break;
		}
		foreach (string callHandlerName in _callHandlerNames)
		{
			yield return container.Resolve<ICallHandler>(callHandlerName, new ResolverOverride[0]);
		}
	}
}
