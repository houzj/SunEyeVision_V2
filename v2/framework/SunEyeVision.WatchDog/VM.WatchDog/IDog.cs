namespace SunEyeVision.WatchDog;

public interface IDog
{
	int food { get; set; }

	bool Consume();

	int ConsumeStatus(int standNum);
}
