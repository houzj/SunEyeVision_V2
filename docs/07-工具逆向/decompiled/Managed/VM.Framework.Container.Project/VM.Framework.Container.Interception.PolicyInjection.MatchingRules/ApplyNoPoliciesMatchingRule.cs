using System.Reflection;
using VM.Framework.Container.Interception.PolicyInjection.Policies;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.PolicyInjection.MatchingRules;

internal class ApplyNoPoliciesMatchingRule : IMatchingRule
{
	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		return !((member.GetCustomAttributes(typeof(ApplyNoPoliciesAttribute), inherit: false).Length != 0) | (member.DeclaringType.GetCustomAttributes(typeof(ApplyNoPoliciesAttribute), inherit: false).Length != 0));
	}
}
