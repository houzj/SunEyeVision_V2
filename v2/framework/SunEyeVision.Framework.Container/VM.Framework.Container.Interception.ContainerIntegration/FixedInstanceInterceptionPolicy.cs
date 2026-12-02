using SunEyeVision.Framework.Container.Builder;
using SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public class FixedInstanceInterceptionPolicy : IInstanceInterceptionPolicy
{
	private readonly IInstanceInterceptor _interceptor;

	public FixedInstanceInterceptionPolicy(IInstanceInterceptor interceptor)
	{
		_interceptor = interceptor;
	}

	public IInstanceInterceptor GetInterceptor(ref BuilderContext context)
	{
		return _interceptor;
	}
}
