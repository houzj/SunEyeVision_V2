using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Policy;

public delegate ResolveDelegate<BuilderContext> ResolveDelegateFactory(ref BuilderContext context);
