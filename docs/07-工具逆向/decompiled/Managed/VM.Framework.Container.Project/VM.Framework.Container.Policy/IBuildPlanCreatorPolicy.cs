using System;
using VM.Framework.Container.Builder;

namespace VM.Framework.Container.Policy;

[Obsolete("This interface has been replaced with VM.Framework.Container.Policy.ResolveDelegateFactory delegate", true)]
public interface IBuildPlanCreatorPolicy
{
	IBuildPlanPolicy CreatePlan(ref BuilderContext context, Type type, string name);
}
