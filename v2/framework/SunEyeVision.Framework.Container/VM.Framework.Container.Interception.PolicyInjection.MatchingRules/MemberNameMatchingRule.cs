using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class MemberNameMatchingRule : IMatchingRule
{
	private readonly List<Glob> _patterns;

	public MemberNameMatchingRule(string nameToMatch)
		: this(nameToMatch, ignoreCase: false)
	{
	}

	public MemberNameMatchingRule(string nameToMatch, bool ignoreCase)
	{
		_patterns = new List<Glob>();
		_patterns.Add(new Glob(nameToMatch, !ignoreCase));
	}

	public MemberNameMatchingRule(IEnumerable<string> namesToMatch)
		: this(namesToMatch, ignoreCase: false)
	{
	}

	public MemberNameMatchingRule(IEnumerable<string> namesToMatch, bool ignoreCase)
	{
		Guard.ArgumentNotNull(namesToMatch, "namesToMatch");
		_patterns = new List<Glob>();
		foreach (string item in namesToMatch)
		{
			_patterns.Add(new Glob(item, !ignoreCase));
		}
	}

	public MemberNameMatchingRule(IEnumerable<MatchingInfo> matches)
	{
		Guard.ArgumentNotNull(matches, "matches");
		_patterns = new List<Glob>();
		foreach (MatchingInfo match in matches)
		{
			_patterns.Add(new Glob(match.Match, !match.IgnoreCase));
		}
	}

	public bool Matches(MethodBase member)
	{
		return _patterns.Exists((Glob pattern) => pattern.IsMatch(member.Name));
	}
}
