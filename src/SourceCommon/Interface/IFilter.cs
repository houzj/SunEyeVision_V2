using System.Collections;
using SunEyeVision.SourceCommon.Xml;

namespace SunEyeVision.SourceCommon.Interface;

public interface IFilter : IName, IValueType
{
	IName Owner { get; set; }

	IList Value { get; set; }
}
