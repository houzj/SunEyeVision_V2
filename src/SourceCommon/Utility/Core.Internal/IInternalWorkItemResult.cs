namespace SunEyeVision.SourceCommon.Utility.Internal;

internal interface IInternalWorkItemResult
{
	event WorkItemStateCallback OnWorkItemStarted;

	event WorkItemStateCallback OnWorkItemCompleted;
}
