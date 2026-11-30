using System;

namespace HikVision.Controls.PropertyGrid;

internal struct FilterInfo
{
	public string InputString;

	public Predicate<object> Predicate;
}
