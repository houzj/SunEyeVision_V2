using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class MatchingRuleSet : List<IMatchingRule>, IMatchingRule
{
	public bool Matches(MethodBase member)
	{
		if (Count == 0)
		{
			return false;
		}
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.Matches(member))
				{
					return false;
				}
			}
		}
		return true;
	}
}
