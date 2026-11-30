using System.Reflection;
using VM.Framework.Container.Extension;
using VM.Framework.Container.Factories;

namespace VM.Framework.Container;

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
