namespace VM.Framework.Container.Lifetime;

public interface ITypeLifetimeManager
{
	LifetimeManager CreateLifetimePolicy();
}
