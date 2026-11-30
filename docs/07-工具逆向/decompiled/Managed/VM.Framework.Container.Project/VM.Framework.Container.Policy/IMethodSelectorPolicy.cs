using System;
using System.Collections.Generic;
using VM.Framework.Container.Builder;

namespace VM.Framework.Container.Policy;

[Obsolete("IMethodSelectorPolicy has been deprecated, please use ISelectMembers<MethodInfo> instead", true)]
public interface IMethodSelectorPolicy
{
	IEnumerable<object> SelectMethods(ref BuilderContext context);
}
