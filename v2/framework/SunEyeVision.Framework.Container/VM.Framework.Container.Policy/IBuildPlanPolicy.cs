using System;
using SunEyeVision.Framework.Container.Builder;

namespace SunEyeVision.Framework.Container.Policy;

[Obsolete("IBuildPlanPolicy has been deprecated, please use ResolveDelegateFactory instead", true)]
public interface IBuildPlanPolicy
{
	void BuildUp(ref BuilderContext context);
}
