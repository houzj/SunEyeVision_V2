namespace SunEyeVision.SourceCommon.VMUtility;

public delegate void PostExecuteWorkItemCallback(IWorkItemResult wir);
public delegate void PostExecuteWorkItemCallback<TResult>(IWorkItemResult<TResult> wir);
