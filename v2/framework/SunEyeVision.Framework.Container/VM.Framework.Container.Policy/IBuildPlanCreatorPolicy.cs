using System;
using SunEyeVision.Framework.Container.Builder;

namespace SunEyeVision.Framework.Container.Policy;

[Obsolete("This interface has been replaced with SunEyeVision.Framework.Container.Policy.ResolveDelegateFactory delegate", true)]
public interface IBuildPlanCreatorPolicy
{
	IBuildPlanPolicy CreatePlan(ref BuilderContext context, Type type, string name);
}
