using VM.Framework.Container.Builder;
using VM.Framework.Container.Interception.Interceptors.InstanceInterceptors;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public interface IInstanceInterceptionPolicy
{
	IInstanceInterceptor GetInterceptor(ref BuilderContext context);
}
