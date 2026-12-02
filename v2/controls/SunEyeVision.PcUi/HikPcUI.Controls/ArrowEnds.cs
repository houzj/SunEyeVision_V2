using System;

namespace SunEyeVision.PcUi.Controls;

[Flags]
public enum ArrowEnds
{
	None = 0,
	Start = 1,
	End = 2,
	Both = Start | End
}
