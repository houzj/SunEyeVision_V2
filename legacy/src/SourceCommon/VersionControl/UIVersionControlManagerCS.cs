using System;
using System.Threading;

namespace SunEyeVision.SourceCommon.VersionControl;

public class UIVersionControlManagerCS
{
	public enum DongleSeriesEnum
	{
		Reserved = -1,
		Default = 0,
		EDU = 1,
		STD = 2,
		RUN = 3,
		PRO = 50,
		MAX = 100
	}

	public static DongleSeriesEnum curDongleSeries = DongleSeriesEnum.Default;

	public static DongleSeriesEnum ProLevel = DongleSeriesEnum.PRO;

	public static DongleSeriesEnum MaxLevel = DongleSeriesEnum.MAX;

	private static Timer timer = new Timer(TimerStep, null, 0, 2000);

	private static bool isFresh = false;

	private static bool SavedSeries;

	public static IVersionControlManager VersionControlManager { get; set; }

	private static void TimerStep(object state)
	{
		if (isFresh)
		{
			isFresh = false;
		}
	}

	private static void Init()
	{
		if (VersionControlManager == null)
		{
			VersionControlManager = new DefaultVersionControlManager();
		}
		try
		{
			VersionControlManager.Login();
		}
		catch (Exception)
		{
		}
	}

	public static bool IsDongleLowerThanConfig(DongleSeriesEnum value)
	{
		if (isFresh)
		{
			return SavedSeries;
		}
		if (VersionControlManager == null)
		{
			Init();
		}
		else if (!VersionControlManager.IsLogin)
		{
			try
			{
				VersionControlManager.Login();
			}
			catch
			{
			}
		}
		try
		{
			SavedSeries = VersionControlManager.GetSeries() < value;
			isFresh = true;
			return SavedSeries;
		}
		catch
		{
			return true;
		}
	}
}
