using System;
using System.Collections.Generic;
using System.Reflection;
using SunEyeVision.Framework.Container.Builder;

namespace SunEyeVision.Framework.Container.Policy;

[Obsolete("IPropertySelectorPolicy has been deprecated, please use IPropertySelectorPolicy instead", true)]
public interface IPropertySelectorPolicy : ISelect<PropertyInfo>
{
	IEnumerable<object> SelectProperties(ref BuilderContext context);
}
