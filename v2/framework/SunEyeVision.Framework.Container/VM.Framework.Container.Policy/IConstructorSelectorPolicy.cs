using System;
using System.Reflection;

namespace SunEyeVision.Framework.Container.Policy;

[Obsolete("IConstructorSelectorPolicy has been deprecated, please use ISelect<ConstructorInfo> instead", true)]
public interface IConstructorSelectorPolicy : ISelect<ConstructorInfo>
{
}
