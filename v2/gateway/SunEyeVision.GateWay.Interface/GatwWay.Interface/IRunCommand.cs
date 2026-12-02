namespace SunEyeVision.GateWay.Interface;

public interface IRunCommand
{
	bool RunOnce();

	bool RunContinuous();

	bool StopRun();
}
