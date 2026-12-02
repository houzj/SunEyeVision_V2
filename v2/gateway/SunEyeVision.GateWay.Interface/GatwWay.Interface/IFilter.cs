using System.Collections;
using SunEyeVision.GateWay.Base.Xml;

namespace SunEyeVision.GateWay.Interface;

public interface IFilter : IName, IValueType
{
	IName Owner { get; set; }

	IList Value { get; set; }
}
