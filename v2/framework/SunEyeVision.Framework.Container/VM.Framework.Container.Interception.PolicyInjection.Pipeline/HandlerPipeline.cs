using System.Collections.Generic;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

public class HandlerPipeline
{
	private readonly List<ICallHandler> _handlers;

	public int Count => _handlers.Count;

	public HandlerPipeline()
	{
		_handlers = new List<ICallHandler>();
	}

	public HandlerPipeline(IEnumerable<ICallHandler> handlers)
	{
		_handlers = new List<ICallHandler>(handlers);
	}

	public IMethodReturn Invoke(IMethodInvocation input, InvokeHandlerDelegate target)
	{
		if (_handlers.Count == 0)
		{
			return target(input, null);
		}
		int handlerIndex = 0;
		return _handlers[0].Invoke(input, () =>
		{
			int num = handlerIndex + 1;
			handlerIndex = num;
			return (handlerIndex < _handlers.Count) ? new InvokeHandlerDelegate(_handlers[handlerIndex].Invoke) : target;
		});
	}
}
