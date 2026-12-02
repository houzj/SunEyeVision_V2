using System.Collections.Generic;

namespace SunEyeVision.WatchDog;

public interface IWorkBase : IDispose
{
	int SleepTime { get; set; }

	IMonitorBase DogMonitor { get; set; }

	List<IRecorder> DogRecorders { get; set; }

	IDog Dog { get; set; }

	bool IndependentWork { get; set; }

	void Work();
}
