namespace SunEyeVision.WatchDog;

public interface IMonitorBase : IDispose
{
	IDog Dog { get; set; }

	bool MonitorMethod();

	void ProduceFood();
}
