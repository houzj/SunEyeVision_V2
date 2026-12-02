using System;
using System.Windows;
using System.Windows.Threading;

namespace SunEyeVision.Utility.TaskbarSingleInstance.Wpf;

public class ApplicationDispatcherInvoker : IArgumentsHandlerInvoker
{
	public void Invoke(Action<string[]> handlerToInvoke, string[] args)
	{
		if (Application.Current != null)
		{
			DispatcherOperationCallback method = (object argsAsObj) =>
			{
				handlerToInvoke((string[])argsAsObj);
				return (object)null;
			};
			Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Normal, method, args);
		}
	}
}
