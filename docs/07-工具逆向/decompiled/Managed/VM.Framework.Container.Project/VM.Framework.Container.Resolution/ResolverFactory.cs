using System;

namespace VM.Framework.Container.Resolution;

public delegate ResolveDelegate<TContext> ResolverFactory<TContext>(Type type) where TContext : IResolveContext;
