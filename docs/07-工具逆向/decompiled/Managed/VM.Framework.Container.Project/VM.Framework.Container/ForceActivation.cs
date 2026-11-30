using VM.Framework.Container.Extension;
using VM.Framework.Container.Policy;

namespace VM.Framework.Container;

public class ForceActivation : UnityContainerExtension
{
	protected override void Initialize()
	{
		UnityContainer unityContainer = (UnityContainer)Container;
		unityContainer._buildStrategy = unityContainer.ResolvingFactory;
		unityContainer.Defaults.Set(typeof(ResolveDelegateFactory), unityContainer._buildStrategy);
	}
}
