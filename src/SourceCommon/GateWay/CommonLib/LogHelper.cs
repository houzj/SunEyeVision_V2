using System.IO;
using System.Reflection;
using SunEyeVision.SourceCommon.BaseLog;
using SunEyeVision.SourceCommon.BaseLog.Config;

namespace SunEyeVision.SourceCommon.GateWay.CommonLib;

public class LogHelper
{
	private static ILog _objLog;

	public static ILog objLog
	{
		get
		{
			if (_objLog == null)
			{
				XmlConfigurator.ConfigureAndWatch(new FileInfo(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\Apps.BaseLog.config"));
				_objLog = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
			}
			return _objLog;
		}
	}
}
