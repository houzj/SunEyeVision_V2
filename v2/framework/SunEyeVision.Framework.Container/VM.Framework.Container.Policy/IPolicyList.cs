using System;

namespace SunEyeVision.Framework.Container.Policy;

public interface IPolicyList
{
	object Get(Type type, Type policyInterface);

	object Get(Type type, string name, Type policyInterface);

	void Set(Type type, Type policyInterface, object policy);

	void Set(Type type, string name, Type policyInterface, object policy);

	void Clear(Type type, string name, Type policyInterface);
}
