using System;
using System.Collections.Concurrent;
using System.Reflection.Emit;

namespace SunEyeVision.Framework.Container.Interception.Interceptors;

public static class InterceptorClassGenerator
{
	private static readonly ConcurrentDictionary<AssemblyBuilder, ModuleBuilder> ModuleByAssembly = new ConcurrentDictionary<AssemblyBuilder, ModuleBuilder>();

	public static ModuleBuilder CreateModuleBuilder(AssemblyBuilder assemblyBuilder)
	{
		return ModuleByAssembly.GetOrAdd(assemblyBuilder, (AssemblyBuilder assembly) =>
		{
			string name = Guid.NewGuid().ToString("N");
			return assembly.DefineDynamicModule(name);
		});
	}
}
