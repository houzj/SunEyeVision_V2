using System.Reflection;
using Apps.BaseLog;

namespace Script.Algorithm;

public class LogHelper
{
	public static bool IsCom = true;

	public static ILog objLog = null;

	public static void InitLog(string fileName, bool iscom = false)
	{
		if (!iscom)
		{
			GlobalContext.Properties["LogName"] = fileName;
			objLog = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
		}
		else
		{
			Logger.Init();
		}
		IsCom = iscom;
	}

	public static void Debug(string info, int moduleID = 0)
	{
		if (IsCom)
		{
			Logger.Debug(moduleID, info);
		}
		else if (objLog != null)
		{
			objLog.Debug(info);
		}
	}

	public static void Info(string info, int moduleID = 0)
	{
		if (IsCom)
		{
			Logger.Info(moduleID, info);
		}
		else if (objLog != null)
		{
			objLog.Info(info);
		}
	}

	public static void Warn(string info, int moduleID = 0)
	{
		if (IsCom)
		{
			Logger.Warn(moduleID, info);
		}
		else if (objLog != null)
		{
			objLog.Warn(info);
		}
	}

	public static void Error(string info, int moduleID = 0)
	{
		if (IsCom)
		{
			Logger.Error(moduleID, info);
		}
		else if (objLog != null)
		{
			objLog.Error(info);
		}
	}

	public static void Trace(string info, int moduleID = 0)
	{
		if (IsCom)
		{
			Logger.Trace(moduleID, info);
		}
	}
}
