using System;
using System.Dynamic;

namespace SunEyeVision.SourceCommon.GateWay.Data;

public class VMGetMemberBinder : GetMemberBinder
{
	public VMGetMemberBinder(string name, bool ignoreCase)
		: base(name, ignoreCase)
	{
	}

	public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
	{
		throw new NotImplementedException();
	}
}
