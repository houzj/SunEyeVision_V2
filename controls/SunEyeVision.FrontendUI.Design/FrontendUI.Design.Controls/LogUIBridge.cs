using System;
using System.Collections.ObjectModel;
using SunEyeVision.Localization;
using SunEyeVision.Log;
using SunEyeVision.Controls.Interface;

namespace SunEyeVision.FrontendUI.Design.Controls;

public class LogUIBridge : ILogManager
{
	private const int MAXLOGITEM = 100;

	private static LogUIBridge _logBridgeInstance = new LogUIBridge();

	private LogBindingModel model;

	private LogUIBridge()
	{
		model = new LogBindingModel();
	}

	public static LogUIBridge GetInstance()
	{
		return _logBridgeInstance;
	}

	public int LogCreate(string logtype, string logevent, bool ifLang = true)
	{
		return logCreate(logtype, logevent, ifLang);
	}

	public ObservableCollection<LogContect> GetShowLogList()
	{
		return model.LogInfoShow;
	}

	public int logCreate(string logtype, string logevent, bool ifLang = true)
	{
		if (ifLang)
		{
			logevent = AppLocalizationService.GetLang(logevent);
		}
		switch (logtype)
		{
		case "信息":
			LogHelper.pageCreateLog.Info(logevent);
			break;
		case "错误":
			LogHelper.pageCreateLog.Error(logevent);
			break;
		case "警告":
			LogHelper.pageCreateLog.Warn(logevent);
			break;
		default:
			LogHelper.pageCreateLog.Debug(logevent);
			break;
		}
		LogContect logContect = new LogContect();
		DateTime dateTime = default;
		logContect.LogInfoTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
		logContect.LogType = logtype;
		logContect.LogEvent = logevent;
		model.LogInfoShow.Add(logContect);
		if (model.LogInfoShow.Count > 100)
		{
			int num = model.LogInfoShow.Count - 100;
			for (int i = 0; i < num; i++)
			{
				model.LogInfoShow.RemoveAt(0);
			}
		}
		return 0;
	}
}
