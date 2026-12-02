using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public interface IMatchingRule
{
	bool Matches(MethodBase member);
}
