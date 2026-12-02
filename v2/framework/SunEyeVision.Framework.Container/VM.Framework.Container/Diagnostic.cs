using System.Reflection;
using SunEyeVision.Framework.Container.Extension;
using SunEyeVision.Framework.Container.Factories;

namespace SunEyeVision.Framework.Container;

public class Diagnostic : UnityContainerExtension
{
	protected override void Initialize()
	{
		((UnityContainer)Container).SetDefaultPolicies = UnityContainer.SetDiagnosticPolicies;
		((UnityContainer)Container).SetDefaultPolicies((UnityContainer)Container);
		EnumerableResolver.EnumerableMethod = typeof(EnumerableResolver).GetTypeInfo().GetDeclaredMethod("DiagnosticResolver");
		EnumerableResolver.EnumerableFactory = typeof(EnumerableResolver).GetTypeInfo().GetDeclaredMethod("DiagnosticResolverFactory");
	}
}
