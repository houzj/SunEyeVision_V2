namespace SunEyeVision.Framework.Container.Lifetime;

public class PerResolveLifetimeManager : LifetimeManager, IInstanceLifetimeManager, IFactoryLifetimeManager, ITypeLifetimeManager
{
	protected object value = LifetimeManager.NoValue;

	public override object GetValue(ILifetimeContainer container = null)
	{
		return value;
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new PerResolveLifetimeManager();
	}

	public override string ToString()
	{
		return "Lifetime:PerResolve";
	}
}
