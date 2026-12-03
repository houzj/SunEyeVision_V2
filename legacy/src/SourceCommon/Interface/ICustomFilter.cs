using System;
using SunEyeVision.SourceCommon.Xml;

namespace SunEyeVision.SourceCommon.Interface;

public interface ICustomFilter : IFilter, IName, IValueType
{
	bool IsDisplay { get; set; }

	event EventHandler ValueChanged;
}
