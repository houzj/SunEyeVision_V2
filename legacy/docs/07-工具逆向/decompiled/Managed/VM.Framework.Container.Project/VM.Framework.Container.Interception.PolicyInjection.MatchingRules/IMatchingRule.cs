using System.Reflection;

namespace VM.Framework.Container.Interception.PolicyInjection.MatchingRules;

public interface IMatchingRule
{
	bool Matches(MethodBase member);
}
