using System.Reflection;
using VM.Framework.Container.Interception.PolicyInjection.Policies;
using VM.Framework.Container.Interception.Utilities;

namespace VM.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class AttributeDrivenPolicyMatchingRule : IMatchingRule
{
	public bool Matches(MethodBase member)
	{
		return ReflectionHelper.GetAllAttributes<HandlerAttribute>(member, inherits: true).Length != 0;
	}
}
