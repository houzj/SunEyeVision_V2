using SunEyeVision.Framework.Container.Extension;
using SunEyeVision.Framework.Container.Policy;

namespace SunEyeVision.Framework.Container;

public class ForceCompillation : UnityContainerExtension
{
	protected override void Initialize()
	{
		UnityContainer unityContainer = (UnityContainer)Container;
		unityContainer._buildStrategy = unityContainer.CompilingFactory;
		unityContainer.Defaults.Set(typeof(ResolveDelegateFactory), unityContainer._buildStrategy);
	}
}
