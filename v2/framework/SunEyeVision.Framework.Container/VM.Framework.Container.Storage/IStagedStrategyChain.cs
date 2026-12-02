using System;

namespace SunEyeVision.Framework.Container.Storage;

public interface IStagedStrategyChain<in TStrategyType, in TStageEnum>
{
	event EventHandler<EventArgs> Invalidated;

	void Add(TStrategyType strategy, TStageEnum stage);
}
