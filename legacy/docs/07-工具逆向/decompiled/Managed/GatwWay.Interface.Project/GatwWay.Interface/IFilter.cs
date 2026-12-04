using System.Collections;
using GateWay.Base.Xml;

namespace GatwWay.Interface;

public interface IFilter : IName, IValueType
{
	IName Owner { get; set; }

	IList Value { get; set; }
}
