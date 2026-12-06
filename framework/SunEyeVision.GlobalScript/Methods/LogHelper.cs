using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using SunEyeVision.BaseLog;
using SunEyeVision.BaseLog.Config;

namespace SunEyeVision.GlobalScript.Methods;

public class LogHelper
{
	public static ILog objLog;

	static LogHelper()
	{
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			location = location.Substring(0, location.LastIndexOf('\\') + 1);
			XmlConfigurator.ConfigureAndWatch(new FileInfo(location + "Apps.BaseLog.config"));
			objLog = LogManager.GetLogger("UserGlobalScriptLog");
		}
		catch (Exception ex)
		{
			Debugger.Log(0, "", "GS:LogHelper error:" + ex.ToString());
		}
	}
}
