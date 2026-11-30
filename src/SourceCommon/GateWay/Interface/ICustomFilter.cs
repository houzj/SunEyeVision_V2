using System;
using SunEyeVision.SourceCommon.GateWay.BaseXml;

namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface ICustomFilter : IFilter, IName, IValueType
{
	bool IsDisplay { get; set; }

	event EventHandler ValueChanged;
}
