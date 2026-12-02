using SunEyeVision.Framework.Container.Extension;
using SunEyeVision.Framework.Container.Policy;

namespace SunEyeVision.Framework.Container;

public class ForceActivation : UnityContainerExtension
{
	protected override void Initialize()
	{
		UnityContainer unityContainer = (UnityContainer)Container;
		unityContainer._buildStrategy = unityContainer.ResolvingFactory;
		unityContainer.Defaults.Set(typeof(ResolveDelegateFactory), unityContainer._buildStrategy);
	}
}
