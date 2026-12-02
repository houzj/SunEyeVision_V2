namespace SunEyeVision.WatchDog;

public interface IProduceWork
{
	IWorkBase CreateWorkerBase(MonitorOperator mointorOper, RecordOperator[] recordOpers, int seconds);
}
