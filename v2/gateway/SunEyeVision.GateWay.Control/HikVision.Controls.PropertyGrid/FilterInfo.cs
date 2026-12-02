using System;

namespace SunEyeVision.Wpf.Controls.PropertyGrid;

internal struct FilterInfo
{
	public string InputString;

	public Predicate<object> Predicate;
}
