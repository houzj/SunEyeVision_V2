using System;
using System.Dynamic;

namespace SunEyeVision.GateWay.Data;

public class SevSetMemberBinder : SetMemberBinder
{
	public SevSetMemberBinder(string name, bool ignoreCase)
		: base(name, ignoreCase)
	{
	}

	public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
	{
		throw new NotImplementedException();
	}
}
