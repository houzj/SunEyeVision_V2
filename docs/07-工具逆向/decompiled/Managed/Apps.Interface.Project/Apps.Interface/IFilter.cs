using System.Collections;
using Hik.Xml;

namespace Apps.Interface;

public interface IFilter : IName, IValueType
{
	IName Owner { get; set; }

	IList Value { get; set; }
}
