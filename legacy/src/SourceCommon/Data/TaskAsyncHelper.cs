using System;
using System.Threading.Tasks;

namespace SunEyeVision.SourceCommon.Data.Common;

public static class TaskAsyncHelper
{
	public static async void RunAsync(Action function, Action callback = null)
	{
		Func<Task> taskFunc = () => Task.Run(() =>
		{
			function();
		});
		await taskFunc();
		callback?.Invoke();
	}

	public static async void RunAsync<TResult>(Func<TResult> function, Action<TResult> callback)
	{
		Func<Task<TResult>> taskFunc = () => Task.Run(() => function());
		TResult rlt = await taskFunc();
		callback?.Invoke(rlt);
	}
}
