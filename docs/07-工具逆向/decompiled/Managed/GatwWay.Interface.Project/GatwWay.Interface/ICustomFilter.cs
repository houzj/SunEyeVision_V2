using System;
using GateWay.Base.Xml;

namespace GatwWay.Interface;

public interface ICustomFilter : IFilter, IName, IValueType
{
	bool IsDisplay { get; set; }

	event EventHandler ValueChanged;
}
