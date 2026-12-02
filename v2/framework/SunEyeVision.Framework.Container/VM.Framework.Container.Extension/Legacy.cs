using System.Linq;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Processors;
using SunEyeVision.Framework.Container.Storage;

namespace SunEyeVision.Framework.Container.Extension;

public class Legacy : UnityContainerExtension
{
	protected override void Initialize()
	{
		ConstructorProcessor constructorProcessor = (ConstructorProcessor)((StagedStrategyChain<MemberProcessor, BuilderStage>)Context.BuildPlanStrategies).First((MemberProcessor s) => s is ConstructorProcessor);
		constructorProcessor.SelectMethod = constructorProcessor.LegacySelector;
	}
}
