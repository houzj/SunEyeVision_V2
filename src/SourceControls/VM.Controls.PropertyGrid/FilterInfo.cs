using System;

namespace SunEyeVision.SourceCommon.Controls.PropertyGrid;

internal struct FilterInfo
{
	public string InputString;

	public Predicate<object> Predicate;
}
