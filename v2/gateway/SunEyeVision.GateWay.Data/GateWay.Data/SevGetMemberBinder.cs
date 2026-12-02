using System;
using System.Dynamic;

namespace SunEyeVision.GateWay.Data;

public class SevGetMemberBinder : GetMemberBinder
{
	public SevGetMemberBinder(string name, bool ignoreCase)
		: base(name, ignoreCase)
	{
	}

	public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
	{
		throw new NotImplementedException();
	}
}
