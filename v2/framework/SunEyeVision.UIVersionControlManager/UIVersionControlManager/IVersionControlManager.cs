namespace SunEyeVision.UIVersionControlManager;

public interface IVersionControlManager
{
	bool IsLogin { get; }

	UIVersionControlManagerCS.DongleSeriesEnum GetSeries();

	int Login();

	int Logout();
}
