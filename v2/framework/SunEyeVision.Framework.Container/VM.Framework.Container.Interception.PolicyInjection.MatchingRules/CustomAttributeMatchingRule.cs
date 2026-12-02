using System;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Properties;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.MatchingRules;

public class CustomAttributeMatchingRule : IMatchingRule
{
	private readonly Type _attributeType;

	private readonly bool _inherited;

	public CustomAttributeMatchingRule(Type attributeType, bool inherited)
	{
		Guard.ArgumentNotNull(attributeType, "attributeType");
		if (!attributeType.IsSubclassOf(typeof(Attribute)))
		{
			throw new ArgumentException(Resources.ExceptionAttributeNoSubclassOfAttribute, "attributeType");
		}
		_attributeType = attributeType;
		_inherited = inherited;
	}

	public bool Matches(MethodBase member)
	{
		Guard.ArgumentNotNull(member, "member");
		object[] customAttributes = member.GetCustomAttributes(_attributeType, _inherited);
		if (customAttributes != null)
		{
			return customAttributes.Length != 0;
		}
		return false;
	}
}
