using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security;
using System.Security.Permissions;
using SunEyeVision.Framework.Container.Interception.PolicyInjection.Pipeline;

namespace SunEyeVision.Framework.Container.Interception.Interceptors.InstanceInterceptors;

[SecurityCritical]
[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.Infrastructure)]
internal class TransparentProxyInputParameterCollection : ParameterCollection
{
	public TransparentProxyInputParameterCollection(IMethodCallMessage callMessage, object[] arguments)
		: base(arguments, callMessage.MethodBase.GetParameters(), (ParameterInfo info) => !info.IsOut)
	{
	}
}
