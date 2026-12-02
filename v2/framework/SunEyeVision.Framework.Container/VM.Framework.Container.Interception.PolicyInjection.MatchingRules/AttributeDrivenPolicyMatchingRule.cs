using System.Reflection;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Policies;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class AttributeDrivenPolicyMatchingRule : IMatchingRule
{
	public bool Matches(MethodBase member)
	{
		return ReflectionHelper.GetAllAttributes<HandlerAttribute>(member, inherits: true).Length != 0;
	}
}
