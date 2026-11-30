using System;
using System.Threading.Tasks;

namespace SunEyeVision.SourceCommon.GateWay.CommonLib;

public static class TaskAsyncHelper
{
	public static async void RunAsync(Action function, Action callback = null)
	{
		await ((Func<Task>)(() => Task.Run(() =>
		{
			try
			{
				function();
			}
			catch (Exception)
			{
			}
		})))();
		callback?.Invoke();
	}

	public static async void RunAsync<TResult>(Func<TResult> function, Action<TResult> callback)
	{
		TResult obj = await ((Func<Task<TResult>>)(() => Task.Run(() => function())))();
		callback?.Invoke(obj);
	}
}
