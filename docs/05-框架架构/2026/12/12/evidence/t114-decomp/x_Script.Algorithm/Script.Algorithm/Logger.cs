using System;
using System.Diagnostics;

namespace Script.Algorithm;

public class Logger
{
	public static void Init()
	{
		try
		{
			ScriptSDK.Shell_Init_Logger();
		}
		catch (Exception ex)
		{
			Debugger.Log(0, null, "Shell_Init_Logger is error:" + ex.ToString());
		}
	}

	public static void Debug(int moduleid, string info)
	{
		ScriptSDK.Shell_Logger(moduleid, 0, info);
	}

	public static void Info(int moduleid, string info)
	{
		ScriptSDK.Shell_Logger(moduleid, 1, info);
	}

	public static void Warn(int moduleid, string info)
	{
		ScriptSDK.Shell_Logger(moduleid, 2, info);
	}

	public static void Error(int moduleid, string info)
	{
		ScriptSDK.Shell_Logger(moduleid, 3, info);
	}

	public static void Trace(int moduleid, string info)
	{
		ScriptSDK.Shell_Logger(moduleid, 4, info);
	}
}
