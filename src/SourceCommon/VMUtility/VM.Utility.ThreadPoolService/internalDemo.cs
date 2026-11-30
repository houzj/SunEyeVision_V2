using System;

namespace SunEyeVision.SourceCommon.VMUtility.ThreadPoolService;

public class internalDemo
{
	public static void GetDefaultFunc(object[] states)
	{
		IWorkItemsGroup defaultThreadPool = ThreadService.GetDefaultThreadPool();
		foreach (object state in states)
		{
			defaultThreadPool.QueueWorkItem((WorkItemCallback)DoSomeWork, state);
		}
		defaultThreadPool.WaitForIdle();
	}

	private static object DoSomeWork(object state)
	{
		return null;
	}

	public static void GetNewInstanceFunc(object[] states)
	{
		SmartThreadPool smartThreadPool = ThreadService.CreateNewPool(25, 1);
		foreach (object state in states)
		{
			smartThreadPool.QueueWorkItem((WorkItemCallback)DoSomeWork, state);
		}
		smartThreadPool.WaitForIdle();
		smartThreadPool.Shutdown();
	}

	public static void TestPriority(string[] states)
	{
		SmartThreadPool smartThreadPool = ThreadService.CreateNewPool(25, 1, isSuspend: true);
		int num = 0;
		foreach (string state in states)
		{
			smartThreadPool.QueueWorkItem((WorkItemCallback)DoSomeWork, (object)state, (num > 1) ? WorkItemPriority.Highest : WorkItemPriority.Lowest);
			num++;
		}
		smartThreadPool.Start();
		smartThreadPool.WaitForIdle();
		smartThreadPool.Shutdown();
	}

	public static void TestFunc()
	{
		SmartThreadPool smartThreadPool = ThreadService.CreateNewPool();
		IWorkItemResult<int> workItemResult = smartThreadPool.QueueWorkItem((Func<int, int>)f, 1, WorkItemPriority.Normal);
		IWorkItemResult<int> workItemResult2 = smartThreadPool.QueueWorkItem((Func<int, int>)f, 2, WorkItemPriority.Normal);
		IWorkItemResult<int>[] array = new IWorkItemResult<int>[2] { workItemResult, workItemResult2 };
		IWaitableResult[] waitableResults = array;
		int num = SmartThreadPool.WaitAny(waitableResults);
		if (num != 258)
		{
			int result = array[num].Result;
		}
		smartThreadPool.Shutdown();
	}

	private static int f(int x)
	{
		return x + 1;
	}

	public void DoWork(object[] states)
	{
		SmartThreadPool smartThreadPool = ThreadService.CreateNewPool();
		IWorkItemsGroup workItemsGroup = smartThreadPool.CreateWorkItemsGroup(3);
		IWorkItemsGroup workItemsGroup2 = smartThreadPool.CreateWorkItemsGroup(15);
		object[] array = new object[0];
		object[] array2 = new object[0];
		object[] array3 = array;
		foreach (object state in array3)
		{
			workItemsGroup.QueueWorkItem((WorkItemCallback)DoSomeWork, state, WorkItemPriority.Lowest);
		}
		object[] array4 = array2;
		foreach (object state2 in array4)
		{
			workItemsGroup2.QueueWorkItem((WorkItemCallback)DoSomeWork, state2, WorkItemPriority.Highest);
		}
		smartThreadPool.Shutdown();
	}
}
