using System;
using SunEyeVision.Xml;

namespace SunEyeVision.AppInterface;

public interface ICustomFilter : IFilter, IName, IValueType
{
	bool IsDisplay { get; set; }

	event EventHandler ValueChanged;
}
