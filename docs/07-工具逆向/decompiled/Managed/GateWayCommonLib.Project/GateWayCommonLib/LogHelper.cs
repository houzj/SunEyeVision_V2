using System.IO;
using System.Reflection;
using Apps.BaseLog;
using Apps.BaseLog.Config;

namespace GateWayCommonLib;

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
