namespace SunEyeVision.SourceCommon.Utility;

public interface ISTPPerformanceCountersReader
{
	long InUseThreads { get; }

	long ActiveThreads { get; }

	long WorkItemsQueued { get; }

	long WorkItemsProcessed { get; }
}
