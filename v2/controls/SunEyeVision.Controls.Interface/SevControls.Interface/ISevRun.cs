namespace SunEyeVision.Controls.Interface;

public interface ISevRun
{
	bool RunEnable { get; }

	bool IsRunning { get; }

	bool ContinuousRunEnable { get; set; }

	void Run();
}
