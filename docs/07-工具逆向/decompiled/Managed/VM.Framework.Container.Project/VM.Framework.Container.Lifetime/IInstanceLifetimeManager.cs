namespace VM.Framework.Container.Lifetime;

public interface IInstanceLifetimeManager
{
	LifetimeManager CreateLifetimePolicy();
}
