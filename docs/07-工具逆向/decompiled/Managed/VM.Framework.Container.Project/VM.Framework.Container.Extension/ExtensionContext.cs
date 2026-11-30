using System;
using VM.Framework.Container.Builder;
using VM.Framework.Container.Events;
using VM.Framework.Container.Lifetime;
using VM.Framework.Container.Policy;
using VM.Framework.Container.Processors;
using VM.Framework.Container.Storage;
using VM.Framework.Container.Strategies;

namespace VM.Framework.Container.Extension;

public abstract class ExtensionContext
{
	public abstract IUnityContainer Container { get; }

	public abstract ILifetimeContainer Lifetime { get; }

	public abstract IStagedStrategyChain<BuilderStrategy, UnityBuildStage> Strategies { get; }

	public abstract IStagedStrategyChain<MemberProcessor, BuilderStage> BuildPlanStrategies { get; }

	public abstract IPolicyList Policies { get; }

	public abstract event EventHandler<RegisterEventArgs> Registering;

	public abstract event EventHandler<RegisterInstanceEventArgs> RegisteringInstance;

	public abstract event EventHandler<ChildContainerCreatedEventArgs> ChildContainerCreated;
}
