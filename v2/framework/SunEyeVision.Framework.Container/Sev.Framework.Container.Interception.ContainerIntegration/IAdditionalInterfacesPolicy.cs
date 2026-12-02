using System;
using System.Collections.Generic;

namespace SunEyeVision.Framework.Container.Interception.ContainerIntegration;

public interface IAdditionalInterfacesPolicy
{
	IEnumerable<Type> AdditionalInterfaces { get; }
}
