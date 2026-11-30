namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface IRunCommand
{
	bool RunOnce();

	bool RunContinuous();

	bool StopRun();
}
