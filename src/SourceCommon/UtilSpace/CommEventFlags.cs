using System;

namespace SunEyeVision.SourceCommon.UtilSpace.CommDataType;

[Flags]
public enum CommEventFlags
{
	NONE = 0,
	RXCHAR = 1,
	RXFLAG = 2,
	TXEMPTY = 4,
	CTS = 8,
	DSR = 0x10,
	RLSD = 0x20,
	BREAK = 0x40,
	ERR = 0x80,
	RING = 0x100,
	PERR = 0x200,
	RX80FULL = 0x400,
	EVENT1 = 0x800,
	EVENT2 = 0x1000,
	POWER = 0x2000,
	ALLCE = RXCHAR | RXFLAG | TXEMPTY | CTS | DSR | RLSD | BREAK | ERR | RING | PERR | RX80FULL | EVENT1 | EVENT2 | POWER,
	ALLPC = 0x1FF
}
