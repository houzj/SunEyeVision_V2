using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class PropertyMatchingRule : IMatchingRule
{
	private readonly List<Glob> _patterns = new List<Glob>();

	public PropertyMatchingRule(string propertyName)
		: this(propertyName, PropertyMatchingOption.GetOrSet, ignoreCase: false)
	{
	}

	public PropertyMatchingRule(string propertyName, PropertyMatchingOption option)
		: this(propertyName, option, ignoreCase: false)
	{
	}

	public PropertyMatchingRule(string propertyName, PropertyMatchingOption option, bool ignoreCase)
		: this(new PropertyMatchingInfo[1]
		{
			new PropertyMatchingInfo(propertyName, option, ignoreCase)
		})
	{
	}

	public PropertyMatchingRule(IEnumerable<PropertyMatchingInfo> matches)
	{
		Guard.ArgumentNotNull(matches, "matches");
		foreach (PropertyMatchingInfo match in matches)
		{
			if (match.Option != PropertyMatchingOption.Set)
			{
				_patterns.Add(new Glob("get_" + match.Match, !match.IgnoreCase));
			}
			if (match.Option != PropertyMatchingOption.Get)
			{
				_patterns.Add(new Glob("set_" + match.Match, !match.IgnoreCase));
			}
		}
	}

	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		if (member.IsSpecialName)
		{
			return _patterns.Exists((Glob pattern) => pattern.IsMatch(member.Name));
		}
		return false;
	}
}
