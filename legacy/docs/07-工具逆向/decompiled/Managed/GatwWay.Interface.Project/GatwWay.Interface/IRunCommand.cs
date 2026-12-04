namespace GatwWay.Interface;

public interface IRunCommand
{
	bool RunOnce();

	bool RunContinuous();

	bool StopRun();
}
