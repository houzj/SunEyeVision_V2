using System;
using System.Dynamic;

namespace SunEyeVision.SourceCommon.GateWay.Data;

public class VmSetMemberBinder : SetMemberBinder
{
	public VmSetMemberBinder(string name, bool ignoreCase)
		: base(name, ignoreCase)
	{
	}

	public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, DynamicMetaObject errorSuggestion)
	{
		throw new NotImplementedException();
	}
}
