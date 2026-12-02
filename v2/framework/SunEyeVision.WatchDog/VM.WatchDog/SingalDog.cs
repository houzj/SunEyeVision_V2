using SunEyeVision.Log;

namespace SunEyeVision.WatchDog;

public class SingalDog : IDog
{
	public int food { get; set; }

	public bool Consume()
	{
		if (food > 0)
		{
			food = 0;
			LogHelper.Info("----yytest-----,狗已经吃完");
			return false;
		}
		return true;
	}

	public int ConsumeStatus(int standNum)
	{
		if (food >= standNum)
		{
			food = 0;
			return 2;
		}
		if (food == 0)
		{
			return 0;
		}
		food = 0;
		return 1;
	}
}
