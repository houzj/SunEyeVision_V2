using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class TagAttributeMatchingRule : IMatchingRule
{
	private readonly string _tagToMatch;

	private readonly bool _ignoreCase;

	public TagAttributeMatchingRule(string tagToMatch)
		: this(tagToMatch, ignoreCase: false)
	{
	}

	public TagAttributeMatchingRule(string tagToMatch, bool ignoreCase)
	{
		_tagToMatch = tagToMatch;
		_ignoreCase = ignoreCase;
	}

	public bool Matches(MethodBase member)
	{
		TagAttribute[] allAttributes = ReflectionHelper.GetAllAttributes<TagAttribute>(member, inherits: true);
		for (int i = 0; i < allAttributes.Length; i++)
		{
			if (string.Compare(allAttributes[i].Tag, _tagToMatch, _ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) == 0)
			{
				return true;
			}
		}
		return false;
	}
}
