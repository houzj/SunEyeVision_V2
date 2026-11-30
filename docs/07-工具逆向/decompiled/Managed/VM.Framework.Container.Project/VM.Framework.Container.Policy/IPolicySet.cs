using System;

namespace VM.Framework.Container.Policy;

public interface IPolicySet
{
	object Get(Type policyInterface);

	void Set(Type policyInterface, object policy);

	void Clear(Type policyInterface);
}
