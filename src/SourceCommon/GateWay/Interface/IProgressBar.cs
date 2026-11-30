namespace SunEyeVision.SourceCommon.GateWay.Interface;

public interface IProgressBar
{
	int ProgressValue { get; set; }

	bool IsShow { get; set; }

	bool IsShowProgressBar { get; set; }

	string ProgressMessage { get; set; }
}
