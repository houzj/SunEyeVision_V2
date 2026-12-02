using System;
using System.Collections.Generic;
using SunEyeVision.Framework.Container.Builder;

namespace SunEyeVision.Framework.Container.Policy;

[Obsolete("IMethodSelectorPolicy has been deprecated, please use ISelectMembers<MethodInfo> instead", true)]
public interface IMethodSelectorPolicy
{
	IEnumerable<object> SelectMethods(ref BuilderContext context);
}
