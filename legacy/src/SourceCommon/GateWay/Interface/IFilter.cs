using System.Collections;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface IFilter : IName, IValueType
{
	IName Owner { get; set; }

	IList Value { get; set; }
}
