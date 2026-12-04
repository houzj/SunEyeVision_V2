using VM.Framework.Container.Builder;
using VM.Framework.Container.Resolution;

namespace VM.Framework.Container.Policy;

public delegate ResolveDelegate<BuilderContext> ResolveDelegateFactory(ref BuilderContext context);
