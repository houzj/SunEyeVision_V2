namespace SunEyeVision.SourceCommon.VMUtility.SingleInstance;

public class RemoteOperate
{
	private static bool? isRemoteMode = null;

	public static bool IsRemoteMode
	{
		get
		{
			if (!isRemoteMode.HasValue)
			{
				string config = ConfigurationHelper.GetConfig("ServerSetting");
				isRemoteMode = ((config != null) ? new bool?(!config.Contains("127.0.0.1")) : ((bool?)null));
			}
			return isRemoteMode ?? false;
		}
	}
}
