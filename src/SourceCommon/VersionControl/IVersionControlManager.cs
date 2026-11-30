namespace SunEyeVision.SourceCommon.VersionControl;

public interface IVersionControlManager
{
	bool IsLogin { get; }

	UIVersionControlManagerCS.DongleSeriesEnum GetSeries();

	int Login();

	int Logout();
}
