using System;

namespace WindowsRecipes.TaskbarSingleInstance;

public interface IArgumentsHandlerInvoker
{
	void Invoke(Action<string[]> handlerToInvoke, string[] args);
}
