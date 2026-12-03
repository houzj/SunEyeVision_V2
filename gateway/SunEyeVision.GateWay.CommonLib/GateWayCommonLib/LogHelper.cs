using System.IO;
using System.Reflection;
using SunEyeVision.BaseLog;
using SunEyeVision.BaseLog.Config;

namespace SunEyeVision.GateWay.CommonLib;

public class LogHelper
{
	private static ILog _objLog;

	public static ILog objLog
	{
		get
		{
			if (_objLog == null)
			{
				XmlConfigurator.ConfigureAndWatch(new FileInfo(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\SunEyeVision.BaseLog.config"));
				_objLog = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
			}
			return _objLog;
		}
	}
}
