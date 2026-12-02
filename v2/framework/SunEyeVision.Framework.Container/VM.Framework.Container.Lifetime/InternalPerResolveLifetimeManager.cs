namespace SunEyeVision.Framework.Container.Lifetime;

internal class InternalPerResolveLifetimeManager : PerResolveLifetimeManager
{
	public InternalPerResolveLifetimeManager(object value)
	{
		base.value = value;
		InUse = true;
	}
}
