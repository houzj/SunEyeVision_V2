namespace SunEyeVision.Framework.Container.Lifetime;

internal class ContainerLifetimeManager : LifetimeManager, IInstanceLifetimeManager
{
	public override bool InUse
	{
		get
		{
			return false;
		}
		set
		{
			base.InUse = false;
		}
	}

	public override object GetValue(ILifetimeContainer container = null)
	{
		return container.Container;
	}

	protected override LifetimeManager OnCreateLifetimeManager()
	{
		return new ContainerLifetimeManager();
	}
}
