using System;
using VM.Framework.Container.Builder;

namespace VM.Framework.Container.Policy;

[Obsolete("IBuildPlanPolicy has been deprecated, please use ResolveDelegateFactory instead", true)]
public interface IBuildPlanPolicy
{
	void BuildUp(ref BuilderContext context);
}
