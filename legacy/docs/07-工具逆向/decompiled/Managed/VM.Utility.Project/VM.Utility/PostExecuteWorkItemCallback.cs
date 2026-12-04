namespace VM.Utility;

public delegate void PostExecuteWorkItemCallback(IWorkItemResult wir);
public delegate void PostExecuteWorkItemCallback<TResult>(IWorkItemResult<TResult> wir);
