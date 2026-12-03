namespace SunEyeVision.Framework.Container.Lifetime;

public class SingletonLifetimeManager : ContainerControlledLifetimeManager
{
	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new SingletonLifetimeManager
		{
			Scope = Scope
		};
	}

	public override string ToString()
	{
		return "Lifetime:Singleton";
	}
}
