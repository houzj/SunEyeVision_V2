namespace SunEyeVision.SourceCommon.Utility;

public interface IWaitableResult
{
	IWorkItemResult GetWorkItemResult();

	IWorkItemResult<TResult> GetWorkItemResultT<TResult>();
}
