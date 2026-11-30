using System;
using System.Collections.Generic;

namespace VM.Framework.Container.Interception.ContainerIntegration;

public interface IAdditionalInterfacesPolicy
{
	IEnumerable<Type> AdditionalInterfaces { get; }
}
