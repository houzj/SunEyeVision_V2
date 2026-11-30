using System;

namespace SunEyeVision.SourceCommon.VMUtility.Internal;

public class WorkItemFactory
{
	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback)
	{
		return CreateWorkItem(workItemsGroup, wigStartInfo, callback, null);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback, WorkItemPriority workItemPriority)
	{
		return CreateWorkItem(workItemsGroup, wigStartInfo, callback, null, workItemPriority);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemInfo workItemInfo, WorkItemCallback callback)
	{
		return CreateWorkItem(workItemsGroup, wigStartInfo, workItemInfo, callback, null);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback, object state)
	{
		ValidateCallback(callback);
		WorkItemInfo workItemInfo = new WorkItemInfo();
		workItemInfo.UseCallerCallContext = wigStartInfo.UseCallerCallContext;
		workItemInfo.UseCallerHttpContext = wigStartInfo.UseCallerHttpContext;
		workItemInfo.PostExecuteWorkItemCallback = wigStartInfo.PostExecuteWorkItemCallback;
		workItemInfo.CallToPostExecute = wigStartInfo.CallToPostExecute;
		workItemInfo.DisposeOfStateObjects = wigStartInfo.DisposeOfStateObjects;
		workItemInfo.WorkItemPriority = wigStartInfo.WorkItemPriority;
		return new WorkItem(workItemsGroup, workItemInfo, callback, state);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback, object state, WorkItemPriority workItemPriority)
	{
		ValidateCallback(callback);
		WorkItemInfo workItemInfo = new WorkItemInfo();
		workItemInfo.UseCallerCallContext = wigStartInfo.UseCallerCallContext;
		workItemInfo.UseCallerHttpContext = wigStartInfo.UseCallerHttpContext;
		workItemInfo.PostExecuteWorkItemCallback = wigStartInfo.PostExecuteWorkItemCallback;
		workItemInfo.CallToPostExecute = wigStartInfo.CallToPostExecute;
		workItemInfo.DisposeOfStateObjects = wigStartInfo.DisposeOfStateObjects;
		workItemInfo.WorkItemPriority = workItemPriority;
		return new WorkItem(workItemsGroup, workItemInfo, callback, state);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemInfo workItemInfo, WorkItemCallback callback, object state)
	{
		ValidateCallback(callback);
		ValidateCallback(workItemInfo.PostExecuteWorkItemCallback);
		return new WorkItem(workItemsGroup, new WorkItemInfo(workItemInfo), callback, state);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback, object state, PostExecuteWorkItemCallback postExecuteWorkItemCallback)
	{
		ValidateCallback(callback);
		ValidateCallback(postExecuteWorkItemCallback);
		WorkItemInfo workItemInfo = new WorkItemInfo();
		workItemInfo.UseCallerCallContext = wigStartInfo.UseCallerCallContext;
		workItemInfo.UseCallerHttpContext = wigStartInfo.UseCallerHttpContext;
		workItemInfo.PostExecuteWorkItemCallback = postExecuteWorkItemCallback;
		workItemInfo.CallToPostExecute = wigStartInfo.CallToPostExecute;
		workItemInfo.DisposeOfStateObjects = wigStartInfo.DisposeOfStateObjects;
		workItemInfo.WorkItemPriority = wigStartInfo.WorkItemPriority;
		return new WorkItem(workItemsGroup, workItemInfo, callback, state);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback, object state, PostExecuteWorkItemCallback postExecuteWorkItemCallback, WorkItemPriority workItemPriority)
	{
		ValidateCallback(callback);
		ValidateCallback(postExecuteWorkItemCallback);
		WorkItemInfo workItemInfo = new WorkItemInfo();
		workItemInfo.UseCallerCallContext = wigStartInfo.UseCallerCallContext;
		workItemInfo.UseCallerHttpContext = wigStartInfo.UseCallerHttpContext;
		workItemInfo.PostExecuteWorkItemCallback = postExecuteWorkItemCallback;
		workItemInfo.CallToPostExecute = wigStartInfo.CallToPostExecute;
		workItemInfo.DisposeOfStateObjects = wigStartInfo.DisposeOfStateObjects;
		workItemInfo.WorkItemPriority = workItemPriority;
		return new WorkItem(workItemsGroup, workItemInfo, callback, state);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback, object state, PostExecuteWorkItemCallback postExecuteWorkItemCallback, CallToPostExecute callToPostExecute)
	{
		ValidateCallback(callback);
		ValidateCallback(postExecuteWorkItemCallback);
		WorkItemInfo workItemInfo = new WorkItemInfo();
		workItemInfo.UseCallerCallContext = wigStartInfo.UseCallerCallContext;
		workItemInfo.UseCallerHttpContext = wigStartInfo.UseCallerHttpContext;
		workItemInfo.PostExecuteWorkItemCallback = postExecuteWorkItemCallback;
		workItemInfo.CallToPostExecute = callToPostExecute;
		workItemInfo.DisposeOfStateObjects = wigStartInfo.DisposeOfStateObjects;
		workItemInfo.WorkItemPriority = wigStartInfo.WorkItemPriority;
		return new WorkItem(workItemsGroup, workItemInfo, callback, state);
	}

	public static WorkItem CreateWorkItem(IWorkItemsGroup workItemsGroup, WIGStartInfo wigStartInfo, WorkItemCallback callback, object state, PostExecuteWorkItemCallback postExecuteWorkItemCallback, CallToPostExecute callToPostExecute, WorkItemPriority workItemPriority)
	{
		ValidateCallback(callback);
		ValidateCallback(postExecuteWorkItemCallback);
		WorkItemInfo workItemInfo = new WorkItemInfo();
		workItemInfo.UseCallerCallContext = wigStartInfo.UseCallerCallContext;
		workItemInfo.UseCallerHttpContext = wigStartInfo.UseCallerHttpContext;
		workItemInfo.PostExecuteWorkItemCallback = postExecuteWorkItemCallback;
		workItemInfo.CallToPostExecute = callToPostExecute;
		workItemInfo.WorkItemPriority = workItemPriority;
		workItemInfo.DisposeOfStateObjects = wigStartInfo.DisposeOfStateObjects;
		return new WorkItem(workItemsGroup, workItemInfo, callback, state);
	}

	private static void ValidateCallback(Delegate callback)
	{
		if ((object)callback != null && callback.GetInvocationList().Length > 1)
		{
			throw new NotSupportedException("SmartThreadPool doesn't support delegates chains");
		}
	}
}
