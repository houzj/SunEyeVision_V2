using VM.Framework.Container.Extension;
using VM.Framework.Container.Policy;

namespace VM.Framework.Container;

public class ForceCompillation : UnityContainerExtension
{
	protected override void Initialize()
	{
		UnityContainer unityContainer = (UnityContainer)Container;
		unityContainer._buildStrategy = unityContainer.CompilingFactory;
		unityContainer.Defaults.Set(typeof(ResolveDelegateFactory), unityContainer._buildStrategy);
	}
}
