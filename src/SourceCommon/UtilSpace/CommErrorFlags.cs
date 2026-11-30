using System;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

[Flags]
public enum CommErrorFlags
{
	RXOVER = 1,
	OVERRUN = 2,
	RXPARITY = 4,
	FRAME = 8,
	BREAK = 0x10,
	TXFULL = 0x100,
	IOE = 0x400,
	MODE = 0x8000
}
