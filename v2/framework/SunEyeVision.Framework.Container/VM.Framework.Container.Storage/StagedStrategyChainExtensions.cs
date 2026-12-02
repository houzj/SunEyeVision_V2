namespace SunEyeVision.Framework.Container.Storage;

public static class StagedStrategyChainExtensions
{
	public static void AddNew<TStrategy, TStageEnum>(this IStagedStrategyChain<TStrategy, TStageEnum> chain, TStageEnum stage) where TStrategy : new()
	{
		chain.Add(new TStrategy(), stage);
	}
}
