namespace VM.Framework.Container.Resolution;

public interface IResolve
{
	object Resolve<TContext>(ref TContext context) where TContext : IResolveContext;
}
