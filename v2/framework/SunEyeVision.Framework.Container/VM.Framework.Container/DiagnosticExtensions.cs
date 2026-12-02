using System;
using System.Diagnostics;

namespace SunEyeVision.Framework.Container;

public static class DiagnosticExtensions
{
	[Conditional("DEBUG")]
	public static void EnableDebugDiagnostic(this UnityContainer container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		container.AddExtension(new Diagnostic());
	}

	public static UnityContainer EnableDiagnostic(this UnityContainer container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		container.AddExtension(new Diagnostic());
		return container;
	}
}
