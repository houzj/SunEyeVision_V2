using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using SunEyeVision.BaseLog;
using SunEyeVision.BaseLog.Appender;
using SunEyeVision.BaseLog.Config;
using SunEyeVision.BaseLog.Repository.Hierarchy;

namespace SunEyeVision.Log;

public class LogHelper
{
	public static readonly ILog objLog;

	public static readonly ILog pageCreateLog;

	public static readonly ILog resultLog;

	public static readonly ILog frontedLog;

	public static readonly ILog moduleLog;

	private static Thread refreshParamthread;

	private static int dataNumForReceiveStore;

	private static int dataNumForSendStore;

	private static int maxStoreLen;

	private static object[] forReceiveStore;

	private static object[] forSendStore;

	private static int _currentId;

	private static DateTime dt;

	private static Stopwatch sw;

	private static readonly string configFilePath;

	static LogHelper()
	{
		objLog = LogManager.GetLogger("DefaultUI");
		pageCreateLog = LogManager.GetLogger("DefaultPageManager");
		resultLog = LogManager.GetLogger("ResultError");
		frontedLog = LogManager.GetLogger("FrontendUI");
		moduleLog = LogManager.GetLogger("ModuleUI");
		refreshParamthread = null;
		dataNumForReceiveStore = 0;
		dataNumForSendStore = 0;
		maxStoreLen = 10000;
		forReceiveStore = new object[maxStoreLen];
		forSendStore = new object[maxStoreLen];
		_currentId = Process.GetCurrentProcess().Id;
		dt = default;
		sw = new Stopwatch();
		configFilePath = GetLogConfigPath();
		dt = DateTime.Now;
		sw.Start();
		XmlConfigurator.ConfigureAndWatch(new FileInfo(configFilePath));
		objLog = LogManager.GetLogger("DefaultUI");
		pageCreateLog = LogManager.GetLogger("DefaultPageManager");
		resultLog = LogManager.GetLogger("ResultError");
		frontedLog = LogManager.GetLogger("FrontendUI");
		moduleLog = LogManager.GetLogger("ModuleUI");
		refreshParamthread = new Thread(() =>
		{
			while (true)
			{
				if (dataNumForReceiveStore > 0)
				{
					object[] array = forSendStore;
					lock (refreshParamthread)
					{
						forSendStore = forReceiveStore;
						dataNumForSendStore = dataNumForReceiveStore;
						dataNumForReceiveStore = 0;
						forReceiveStore = array;
					}
					for (int i = 0; i < dataNumForSendStore; i++)
					{
						Tuple<string, string> tuple = forSendStore[i] as Tuple<string, string>;
						switch (tuple.Item1)
						{
						case "Info":
							objLog.Info(tuple.Item2);
							break;
						case "Debug":
							objLog.Debug(tuple.Item2);
							break;
						case "Error":
							objLog.Error(tuple.Item2);
							break;
						}
						forSendStore[i] = null;
					}
					dataNumForSendStore = 0;
					dt = DateTime.Now;
					sw.Restart();
				}
				Thread.Sleep(1000);
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal
		};
		refreshParamthread.Start();
	}

	private static string GetLogConfigPath()
	{
		string path = Path.Combine(Path.Combine(AppContext.BaseDirectory, "Config"), "SunEyeVision.BaseLog.config");
		if (!File.Exists(path))
		{
			throw new FileNotFoundException($"日志配置文件不存在: {path}", path);
		}
		return path;
	}

	public static void Debug(object message)
	{
		DateTime dateTime = dt + sw.Elapsed;
		string text = string.Format("ProcessID-{0}-,{1}.{2} [{3}] [{4}] ", _currentId, dateTime.ToString("yyyy-MM-dd HH:mm:ss"), dateTime.Millisecond.ToString("000"), Thread.CurrentThread.ManagedThreadId, GetMethodName());
		string item = text + message;
		Tuple<string, string> tuple = new Tuple<string, string>("Debug", item);
		if (dataNumForReceiveStore < maxStoreLen)
		{
			lock (refreshParamthread)
			{
				forReceiveStore[dataNumForReceiveStore] = tuple;
				dataNumForReceiveStore++;
			}
		}
	}

	public static void Error(object message)
	{
		DateTime dateTime = dt + sw.Elapsed;
		string text = string.Format("ProcessID-{0}-,{1}.{2} [{3}] [{4}] ", _currentId, dateTime.ToString("yyyy-MM-dd HH:mm:ss"), dateTime.Millisecond.ToString("000"), Thread.CurrentThread.ManagedThreadId, GetMethodName());
		string item = text + message;
		Tuple<string, string> tuple = new Tuple<string, string>("Error", item);
		lock (refreshParamthread)
		{
			if (dataNumForReceiveStore < maxStoreLen)
			{
				forReceiveStore[dataNumForReceiveStore] = tuple;
				dataNumForReceiveStore++;
			}
		}
	}

	public static void Info(object message)
	{
		DateTime dateTime = dt + sw.Elapsed;
		string text = string.Format("ProcessID-{0}-,{1}.{2} [{3}] [{4}] ", _currentId, dateTime.ToString("yyyy-MM-dd HH:mm:ss"), dateTime.Millisecond.ToString("000"), Thread.CurrentThread.ManagedThreadId, GetMethodName());
		string item = text + message;
		Tuple<string, string> tuple = new Tuple<string, string>("Info", item);
		lock (refreshParamthread)
		{
			if (dataNumForReceiveStore < maxStoreLen)
			{
				forReceiveStore[dataNumForReceiveStore] = tuple;
				dataNumForReceiveStore++;
			}
		}
	}

	private static string GetMethodName()
	{
		StackTrace stackTrace = new StackTrace();
		StringBuilder stringBuilder = new StringBuilder();
		string text = stackTrace.GetFrame(2)?.GetMethod()?.DeclaringType?.Name;
		string text2 = stackTrace.GetFrame(2)?.GetMethod()?.Name?.ToString();
		if (text != null)
		{
			stringBuilder.Append(text);
		}
		if (text2 != null)
		{
			stringBuilder.Append("::");
			stringBuilder.Append(text2);
		}
		return stringBuilder.ToString();
	}

	public static string GetLogPath(string name)
	{
		return (((Logger)(LogManager.GetLogger(name)?.Logger)).Appenders[0] as FileAppender)?.File;
	}
}
