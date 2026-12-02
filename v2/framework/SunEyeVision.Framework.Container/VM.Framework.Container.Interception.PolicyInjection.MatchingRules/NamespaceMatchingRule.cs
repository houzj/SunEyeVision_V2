using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class NamespaceMatchingRule : IMatchingRule
{
	private class NamespaceMatchingInfo : MatchingInfo
	{
		private bool wildCard;

		private const string WildCardString = ".*";

		private string NamespaceName
		{
			get
			{
				return Match;
			}
			set
			{
				Match = value;
			}
		}

		public NamespaceMatchingInfo(string match, bool ignoreCase)
			: base(match, ignoreCase)
		{
			if (NamespaceName.EndsWith(".*", StringComparison.Ordinal))
			{
				NamespaceName = NamespaceName.Substring(0, NamespaceName.Length - ".*".Length);
				wildCard = true;
			}
		}

		public bool Matches(Type t)
		{
			if (t == null)
			{
				return string.IsNullOrEmpty(NamespaceName);
			}
			StringComparison comparisonType = (IgnoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
			bool flag = string.Compare(t.Namespace, NamespaceName, comparisonType) == 0;
			if (wildCard)
			{
				if (!flag)
				{
					return t.Namespace.StartsWith(NamespaceName + ".", comparisonType);
				}
				return true;
			}
			return flag;
		}
	}

	private readonly List<NamespaceMatchingInfo> _matches;

	public NamespaceMatchingRule(string namespaceName)
		: this(namespaceName, ignoreCase: false)
	{
	}

	public NamespaceMatchingRule(string namespaceName, bool ignoreCase)
		: this(new MatchingInfo[1]
		{
			new MatchingInfo(namespaceName, ignoreCase)
		})
	{
	}

	public NamespaceMatchingRule(IEnumerable<MatchingInfo> matches)
	{
		Guard.ArgumentNotNull(matches, "matches");
		_matches = new List<NamespaceMatchingInfo>();
		foreach (MatchingInfo match in matches)
		{
			_matches.Add(new NamespaceMatchingInfo(match.Match, match.IgnoreCase));
		}
	}

	public bool Matches(MethodBase member)
	{
		return _matches.Exists((NamespaceMatchingInfo match) => match.Matches(member.DeclaringType));
	}
}
