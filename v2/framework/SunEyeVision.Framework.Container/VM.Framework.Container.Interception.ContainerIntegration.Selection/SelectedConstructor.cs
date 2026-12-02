using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Injection;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration.Selection;

public class SelectedConstructor : MethodBase<ConstructorInfo>
{
	public ConstructorInfo Constructor => Selection;

	public SelectedConstructor(ConstructorInfo constructor)
		: base(constructor, new object[0])
	{
	}

	public SelectedConstructor(ConstructorInfo info, object[] parameters)
		: base(info, parameters)
	{
	}

	public override IEnumerable<ConstructorInfo> DeclaredMembers(Type type)
	{
		return type.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
	}
}
