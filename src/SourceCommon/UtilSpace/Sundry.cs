using System;

namespace SunEyeVision.SourceCommon.UtilSpace;

public class Sundry
{
	public static int GetTickCount(int oldTick)
	{
		int num = 0;
		int tickCount = Environment.TickCount;
		if (tickCount >= oldTick)
		{
			return tickCount - oldTick;
		}
		return int.MaxValue - oldTick + tickCount;
	}
}
