using System;
using System.Threading;

namespace WindowsRecipes.TaskbarSingleInstance;

public sealed class ThreadPoolInvoker : IArgumentsHandlerInvoker
{
	public void Invoke(Action<string[]> handlerToInvoke, string[] args)
	{
		ThreadPool.QueueUserWorkItem((object obj) =>
		{
			handlerToInvoke((string[])obj);
		}, args);
	}
}
