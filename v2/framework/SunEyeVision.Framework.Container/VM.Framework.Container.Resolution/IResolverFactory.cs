namespace SunEyeVision.Framework.Container.Resolution;

public interface IResolverFactory<in TMemberInfo>
{
	ResolveDelegate<TContext> GetResolver<TContext>(TMemberInfo info) where TContext : IResolveContext;
}
