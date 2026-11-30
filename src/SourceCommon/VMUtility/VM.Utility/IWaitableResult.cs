namespace SunEyeVision.SourceCommon.VMUtility;

public interface IWaitableResult
{
	IWorkItemResult GetWorkItemResult();

	IWorkItemResult<TResult> GetWorkItemResultT<TResult>();
}
