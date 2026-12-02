using System;

namespace SunEyeVision.Wpf.Controls;

[Flags]
public enum AllowedSpecialValues
{
	None = 0,
	NaN = 1,
	PositiveInfinity = 2,
	NegativeInfinity = 4,
	AnyInfinity = PositiveInfinity | NegativeInfinity,
	Any = AnyInfinity | NaN
}
