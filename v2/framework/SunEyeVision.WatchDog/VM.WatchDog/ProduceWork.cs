using System.Collections.Generic;

namespace SunEyeVision.WatchDog;

public class ProduceWork : IProduceWork
{
	public IWorkBase CreateWorkerBase(MonitorOperator mointorOper, RecordOperator[] recordOpers, int seconds)
	{
		IWorkBase workBase = new DogWorkBase();
		workBase.SleepTime = seconds;
		workBase.DogMonitor = GetCurrentHandler(mointorOper);
		workBase.DogMonitor.Dog = workBase.Dog;
		workBase.DogMonitor.ProduceFood();
		workBase.DogRecorders = new List<IRecorder>();
		BuildeRecords(workBase.DogRecorders, recordOpers);
		return workBase;
	}

	private IMonitorBase GetCurrentHandler(MonitorOperator monitorOper)
	{
		if (monitorOper == MonitorOperator.UIStuckMonitor)
		{
			return new UIStuckMonitor();
		}
		return new UIStuckMonitor();
	}

	private void BuildeRecords(List<IRecorder> records, RecordOperator[] recordOpers)
	{
		for (int i = 0; i < recordOpers.Length; i++)
		{
			if (recordOpers[i] == RecordOperator.RecordGDI)
			{
				records.Add(new GDIRecorder());
			}
		}
	}
}
