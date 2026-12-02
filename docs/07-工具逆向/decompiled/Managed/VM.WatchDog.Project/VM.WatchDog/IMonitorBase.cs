namespace VM.WatchDog;

public interface IMonitorBase : IDispose
{
	IDog Dog { get; set; }

	bool MonitorMethod();

	void ProduceFood();
}
