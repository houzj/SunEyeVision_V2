using System.Reflection;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

internal class ApplyNoPoliciesMatchingRule : IMatchingRule
{
	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		return !((member.GetCustomAttributes(typeof(ApplyNoPoliciesAttribute), inherit: false).Length != 0) | (member.DeclaringType.GetCustomAttributes(typeof(ApplyNoPoliciesAttribute), inherit: false).Length != 0));
	}
}
