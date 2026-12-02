using System.Collections;
using SunEyeVision.Xml;

namespace SunEyeVision.AppInterface;

public interface IFilter : IName, IValueType
{
	IName Owner { get; set; }

	IList Value { get; set; }
}
