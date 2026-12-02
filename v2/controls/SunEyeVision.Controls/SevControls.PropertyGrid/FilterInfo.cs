using System;

namespace SunEyeVision.Controls.PropertyGrid;

internal struct FilterInfo
{
	public string InputString;

	public Predicate<object> Predicate;
}
