namespace SunEyeVision.Utility;

public interface IWaitableResult
{
	IWorkItemResult GetWorkItemResult();

	IWorkItemResult<TResult> GetWorkItemResultT<TResult>();
}
