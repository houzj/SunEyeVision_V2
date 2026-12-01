namespace SunEyeVision.SourceCommon.Utility;

public delegate void PostExecuteWorkItemCallback(IWorkItemResult wir);
public delegate void PostExecuteWorkItemCallback<TResult>(IWorkItemResult<TResult> wir);
