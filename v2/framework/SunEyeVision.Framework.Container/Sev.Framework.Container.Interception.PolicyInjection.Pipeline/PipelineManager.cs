using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Interception.Interceptors;
using SunEyeVision.Framework.Container.Interception.Utilities;

namespace SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

public class PipelineManager
{
	private readonly Dictionary<HandlerPipelineKey, HandlerPipeline> _pipelines = new Dictionary<HandlerPipelineKey, HandlerPipeline>();

	private static readonly HandlerPipeline EmptyPipeline = new HandlerPipeline();

	private static readonly ConcurrentDictionary<HandlerPipelineKey, MethodInfo> BaseMethodDefinitions = new ConcurrentDictionary<HandlerPipelineKey, MethodInfo>();

	public HandlerPipeline GetPipeline(MethodBase method)
	{
		HandlerPipelineKey key = HandlerPipelineKey.ForMethod(method);
		HandlerPipeline result = EmptyPipeline;
		if (_pipelines.ContainsKey(key))
		{
			result = _pipelines[key];
		}
		return result;
	}

	public void SetPipeline(MethodBase method, HandlerPipeline pipeline)
	{
		HandlerPipelineKey key = HandlerPipelineKey.ForMethod(method);
		_pipelines[key] = pipeline;
	}

	public bool InitializePipeline(MethodImplementationInfo method, IEnumerable<ICallHandler> handlers)
	{
		Guard.ArgumentNotNull(method, "method");
		HandlerPipeline handlerPipeline = CreatePipeline(method.ImplementationMethodInfo, handlers);
		if (method.InterfaceMethodInfo != null)
		{
			_pipelines[HandlerPipelineKey.ForMethod(method.InterfaceMethodInfo)] = handlerPipeline;
		}
		return handlerPipeline.Count > 0;
	}

	private HandlerPipeline CreatePipeline(MethodInfo method, IEnumerable<ICallHandler> handlers)
	{
		HandlerPipelineKey key = HandlerPipelineKey.ForMethod(method);
		if (_pipelines.ContainsKey(key))
		{
			return _pipelines[key];
		}
		MethodInfo orAdd = BaseMethodDefinitions.GetOrAdd(key, (HandlerPipelineKey k) => method.GetBaseDefinition());
		if (orAdd == method)
		{
			_pipelines[key] = new HandlerPipeline(handlers);
			return _pipelines[key];
		}
		HandlerPipeline handlerPipeline = CreatePipeline(orAdd, handlers);
		_pipelines[key] = handlerPipeline;
		return handlerPipeline;
	}
}
