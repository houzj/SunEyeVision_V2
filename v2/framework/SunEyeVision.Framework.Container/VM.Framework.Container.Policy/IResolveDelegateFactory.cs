using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Resolution;

namespace SunEyeVision.Framework.Container.Policy;

public interface IResolveDelegateFactory
{
	ResolveDelegate<BuilderContext> GetResolver(ref BuilderContext context);
}
