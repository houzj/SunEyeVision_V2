using System.Collections.Generic;
using System.Threading;

namespace SunEyeVision.WatchDog;

public class DogWorkBase : IWorkBase, IDispose
{
	private bool _isAlive = true;

	public int SleepTime { get; set; } = 8000;

	public bool IndependentWork { get; set; } = false;

	public IMonitorBase DogMonitor { get; set; }

	public List<IRecorder> DogRecorders { get; set; }

	public IDog Dog { get; set; } = new SingalDog();

	public void Work()
	{
		while (_isAlive)
		{
			SpinWait.SpinUntil(() => false, SleepTime);
			if (DogMonitor.MonitorMethod())
			{
				DogRecorders.ForEach((IRecorder x) =>
				{
					x.RecordText();
				});
			}
		}
	}

	public void Dispose()
	{
		_isAlive = false;
		DogMonitor.Dispose();
	}
}
