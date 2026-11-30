namespace SunEyeVision.SourceCommon.VMUtility.Internal;

internal interface IInternalWorkItemResult
{
	event WorkItemStateCallback OnWorkItemStarted;

	event WorkItemStateCallback OnWorkItemCompleted;
}
