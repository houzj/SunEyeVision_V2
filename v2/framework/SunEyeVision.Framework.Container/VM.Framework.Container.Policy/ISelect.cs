using System;
using System.Collections.Generic;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Policy;

public interface ISelect<TMemberInfo> where TMemberInfo : MemberInfo
{
	IEnumerable<object> Select(Type type, IPolicySet registration);
}
