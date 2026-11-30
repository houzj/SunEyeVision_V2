using VM.Framework.Container.Builder;
using VM.Framework.Container.Resolution;

namespace VM.Framework.Container.Policy;

public interface IResolveDelegateFactory
{
	ResolveDelegate<BuilderContext> GetResolver(ref BuilderContext context);
}
