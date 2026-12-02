using System;

namespace SunEyeVision.Utility.TaskbarSingleInstance;

public interface IArgumentsHandlerInvoker
{
	void Invoke(Action<string[]> handlerToInvoke, string[] args);
}
