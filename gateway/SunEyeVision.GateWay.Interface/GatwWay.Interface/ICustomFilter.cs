using System;
using SunEyeVision.GateWay.Base.Xml;

namespace SunEyeVision.GateWay.Interface;

public interface ICustomFilter : IFilter, IName, IValueType
{
	bool IsDisplay { get; set; }

	event EventHandler ValueChanged;
}
