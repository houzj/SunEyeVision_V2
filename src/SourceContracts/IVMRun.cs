namespace SunEyeVision.SourceContracts;

public interface IVMRun
{
	bool RunEnable { get; }

	bool IsRunning { get; }

	bool ContinuousRunEnable { get; set; }

	void Run();
}
