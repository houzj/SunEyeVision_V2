using System.Collections.Generic;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;

public class AttributeDrivenPolicy : InjectionPolicy
{
	private readonly AttributeDrivenPolicyMatchingRule _attributeMatchRule;

	public AttributeDrivenPolicy()
		: base("Attribute Driven Policy")
	{
		_attributeMatchRule = new AttributeDrivenPolicyMatchingRule();
	}

	protected override bool DoesMatch(MethodImplementationInfo member)
	{
		Guard.ArgumentNotNull(member, "member");
		bool num = member.InterfaceMethodInfo != null && _attributeMatchRule.Matches(member.InterfaceMethodInfo);
		bool flag = _attributeMatchRule.Matches(member.ImplementationMethodInfo);
		return num | flag;
	}

	protected override IEnumerable<ICallHandler> DoGetHandlersFor(MethodImplementationInfo member, IUnityContainer container)
	{
		HandlerAttribute[] allAttributes;
		if (member.InterfaceMethodInfo != null)
		{
			allAttributes = ReflectionHelper.GetAllAttributes<HandlerAttribute>(member.InterfaceMethodInfo, inherits: true);
			foreach (HandlerAttribute handlerAttribute in allAttributes)
			{
				yield return handlerAttribute.CreateHandler(container);
			}
		}
		allAttributes = ReflectionHelper.GetAllAttributes<HandlerAttribute>(member.ImplementationMethodInfo, inherits: true);
		foreach (HandlerAttribute handlerAttribute2 in allAttributes)
		{
			yield return handlerAttribute2.CreateHandler(container);
		}
	}
}
