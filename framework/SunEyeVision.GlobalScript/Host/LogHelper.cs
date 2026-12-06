using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using SunEyeVision.BaseLog;
using SunEyeVision.BaseLog.Config;

namespace SunEyeVision.GlobalScript;

public class LogHelper
{
	private static Thread refreshParamthread;

	private static int dataNumForReceiveStore;

	private static int dataNumForSendStore;

	private static int maxStoreLen;

	private static object[] forReceiveStore;

	private static object[] forSendStore;

	private static int _currentId;

	private static readonly ILog objLog;

	static LogHelper()
	{
		refreshParamthread = null;
		dataNumForReceiveStore = 0;
		dataNumForSendStore = 0;
		maxStoreLen = 10000;
		forReceiveStore = new object[maxStoreLen];
		forSendStore = new object[maxStoreLen];
		objLog = null;
		try
		{
			string location = Assembly.GetExecutingAssembly().Location;
			location = location.Substring(0, location.LastIndexOf('\\') + 1);
			string text = location + "Apps.BaseLog.config";
			Debugger.Log(0, null, "GS:" + text);
			GlobalContext.Properties["LogName"] = AppDomain.CurrentDomain.BaseDirectory + "\\log\\GlobalScript\\GlobalScript";
			GlobalContext.Properties["UserLogName"] = AppDomain.CurrentDomain.BaseDirectory + "\\log\\GlobalScript\\UserGlobalScript";
			XmlConfigurator.ConfigureAndWatch(new FileInfo(text));
			objLog = LogManager.GetLogger("GlobalScriptLog");
			_currentId = Process.GetCurrentProcess().Id;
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
		catch (Exception ex)
		{
			Debugger.Log(0, "", "GS:LogHelper error:" + ex.ToString());
		}
	}

	public static void Debug(object message)
	{
		DateTime now = DateTime.Now;
		string text = string.Format("ProcessID-{0}-,{1}.{2} [{3}] [{4}] ", _currentId, now.ToString("yyyy-MM-dd HH:mm:ss"), now.Millisecond.ToString("000"), Thread.CurrentThread.ManagedThreadId, GetMethodName());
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
		DateTime now = DateTime.Now;
		string text = string.Format("ProcessID-{0}-,{1}.{2} [{3}] [{4}] ", _currentId, now.ToString("yyyy-MM-dd HH:mm:ss"), now.Millisecond.ToString("000"), Thread.CurrentThread.ManagedThreadId, GetMethodName());
		string item = text + message;
		Tuple<string, string> tuple = new Tuple<string, string>("Error", item);
		if (dataNumForReceiveStore < maxStoreLen)
		{
			lock (refreshParamthread)
			{
				forReceiveStore[dataNumForReceiveStore] = tuple;
				dataNumForReceiveStore++;
			}
		}
	}

	public static void Info(object message)
	{
		DateTime now = DateTime.Now;
		string text = string.Format("ProcessID-{0}-,{1}.{2} [{3}] [{4}] ", _currentId, now.ToString("yyyy-MM-dd HH:mm:ss"), now.Millisecond.ToString("000"), Thread.CurrentThread.ManagedThreadId, GetMethodName());
		string item = text + message;
		Tuple<string, string> tuple = new Tuple<string, string>("Info", item);
		if (dataNumForReceiveStore < maxStoreLen)
		{
			lock (refreshParamthread)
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
}
