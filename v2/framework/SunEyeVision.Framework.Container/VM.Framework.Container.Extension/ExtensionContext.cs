using System;
using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Events;
using SunEyeVision.Framework.Container.Lifetime;
using SunEyeVision.Framework.Container.Policy;
using SunEyeVision.Framework.Container.Processors;
using SunEyeVision.Framework.Container.Storage;
using SunEyeVision.Framework.Container.Strategies;

namespace SunEyeVision.Framework.Container.Extension;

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
