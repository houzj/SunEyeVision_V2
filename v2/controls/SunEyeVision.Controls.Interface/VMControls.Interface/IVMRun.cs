namespace SunEyeVision.Controls.Interface;

public interface IVMRun
{
	bool RunEnable { get; }

	bool IsRunning { get; }

	bool ContinuousRunEnable { get; set; }

	void Run();
}
