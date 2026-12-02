namespace SunEyeVision.Framework.Container.Lifetime;

public class TransientLifetimeManager : LifetimeManager, IFactoryLifetimeManager, ITypeLifetimeManager
{
	public static readonly TransientLifetimeManager Instance = new TransientLifetimeManager();

	public override bool InUse
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new TransientLifetimeManager();
	}

	public override string ToString()
	{
		return "Lifetime:Transient";
	}
}
