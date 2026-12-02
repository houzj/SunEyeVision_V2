namespace SunEyeVision.AppInterface;

public interface IRunCommand
{
	bool RunOnce();

	bool RunContinuous();

	bool StopRun();
}
