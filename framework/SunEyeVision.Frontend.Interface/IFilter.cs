using System.Collections;

namespace SunEyeVision.Frontend.Interface;

public interface IFilter : IName, IValueType
{
	IName Owner { get; set; }

	IList Value { get; set; }
}
