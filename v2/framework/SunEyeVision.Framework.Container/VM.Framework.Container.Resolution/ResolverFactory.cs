using System;

namespace SunEyeVision.Framework.Container.Resolution;

public delegate ResolveDelegate<TContext> ResolverFactory<TContext>(Type type) where TContext : IResolveContext;
