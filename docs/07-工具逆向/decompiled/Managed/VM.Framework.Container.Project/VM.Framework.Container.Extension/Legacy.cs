using System.Linq;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Processors;
using VM.Framework.Container.Storage;

namespace VM.Framework.Container.Extension;

public class Legacy : UnityContainerExtension
{
	protected override void Initialize()
	{
		ConstructorProcessor constructorProcessor = (ConstructorProcessor)((StagedStrategyChain<MemberProcessor, BuilderStage>)Context.BuildPlanStrategies).First((MemberProcessor s) => s is ConstructorProcessor);
		constructorProcessor.SelectMethod = constructorProcessor.LegacySelector;
	}
}
