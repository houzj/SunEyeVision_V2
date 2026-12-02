using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class TypeMatchingRule : IMatchingRule
{
	private readonly List<MatchingInfo> _matches;

	private readonly bool _matchesTypelessMembers;

	public TypeMatchingRule(Type type)
		: this(SafeGetTypeName(type), ignoreCase: false)
	{
	}

	public TypeMatchingRule(string typeName)
		: this(typeName, ignoreCase: false)
	{
	}

	public TypeMatchingRule(string typeName, bool ignoreCase)
		: this(new MatchingInfo[1]
		{
			new MatchingInfo(typeName, ignoreCase)
		})
	{
	}

	public TypeMatchingRule(IEnumerable<MatchingInfo> matches)
	{
		_matches = new List<MatchingInfo>(matches);
		_matchesTypelessMembers = _matches.Exists((MatchingInfo match) => string.IsNullOrEmpty(match.Match));
	}

	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		if (member.DeclaringType == null)
		{
			return _matchesTypelessMembers;
		}
		return Matches(member.DeclaringType);
	}

	public bool Matches(Type t)
	{
		Guard.ArgumentNotNull(t, "t");
		foreach (MatchingInfo match in _matches)
		{
			if (string.Compare(t.FullName, match.Match, Comparison(match.IgnoreCase)) == 0)
			{
				return true;
			}
			if (string.Compare(t.Name, match.Match, Comparison(match.IgnoreCase)) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private static StringComparison Comparison(bool ignoreCase)
	{
		if (!ignoreCase)
		{
			return StringComparison.Ordinal;
		}
		return StringComparison.OrdinalIgnoreCase;
	}

	private static string SafeGetTypeName(Type type)
	{
		Guard.ArgumentNotNull(type, "type");
		return type.Name;
	}
}
